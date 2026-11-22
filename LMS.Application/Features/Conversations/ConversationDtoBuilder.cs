using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Conversations
{
    internal static class ConversationDtoBuilder
    {
        public static async Task<ConversationDto?> BuildSingleAsync(
            ILmsDbContext context,
            IChatConnectionRegistry connections,
            Guid currentUserId,
            Guid conversationId,
            TimeZoneInfo? zone,
            CancellationToken cancellationToken)
        {
            var conversations = await BuildAsync(
                context, connections, currentUserId, new[] { conversationId }, zone, cancellationToken);

            return conversations.TryGetValue(conversationId, out var conversation)
                ? conversation
                : null;
        }

        public static async Task<Dictionary<Guid, ConversationDto>> BuildAsync(
            ILmsDbContext context,
            IChatConnectionRegistry connections,
            Guid currentUserId,
            IReadOnlyCollection<Guid> conversationIds,
            TimeZoneInfo? zone,
            CancellationToken cancellationToken)
        {
            var ids = conversationIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return new Dictionary<Guid, ConversationDto>();
            }

            var summaries = await context.Conversations.AsNoTracking()
                .Where(conversation => ids.Contains(conversation.Id))
                .Select(conversation => new ConversationSummary
                {
                    Id = conversation.Id,
                    Type = conversation.Type,
                    CreatedAt = conversation.CreatedAt,
                    LastSeq = conversation.Messages.Max(message => (long?)message.Seq) ?? 0
                })
                .ToListAsync(cancellationToken);

            var participants = await context.ConversationParticipants.AsNoTracking()
                .Where(participant => ids.Contains(participant.ConversationId))
                .Select(participant => new ParticipantSummary
                {
                    ConversationId = participant.ConversationId,
                    UserId = participant.UserId,
                    FullName = participant.User.FullName,
                    ProfilePictureUrl = participant.User.ProfilePictureUrl
                })
                .ToListAsync(cancellationToken);

            var userIds = participants.Select(participant => participant.UserId).Distinct().ToList();

            var instructorProfiles = userIds.Count == 0
                ? new List<InstructorProfileSummary>()
                : await context.Instructors.AsNoTracking()
                    .Where(instructor => userIds.Contains(instructor.UserId))
                    .Select(instructor => new InstructorProfileSummary
                    {
                        UserId = instructor.UserId,
                        InstructorId = instructor.Id
                    })
                    .ToListAsync(cancellationToken);

            var learnerProfiles = userIds.Count == 0
                ? new List<LearnerProfileSummary>()
                : await context.Learners.AsNoTracking()
                    .Where(learner => userIds.Contains(learner.UserId))
                    .Select(learner => new LearnerProfileSummary
                    {
                        UserId = learner.UserId,
                        LearnerId = learner.Id
                    })
                    .ToListAsync(cancellationToken);

            var instructorIds = instructorProfiles
                .GroupBy(profile => profile.UserId)
                .ToDictionary(group => group.Key, group => (Guid?)group.First().InstructorId);

            var learnerIds = learnerProfiles
                .GroupBy(profile => profile.UserId)
                .ToDictionary(group => group.Key, group => (Guid?)group.First().LearnerId);

            var lastSeqs = summaries
                .Where(summary => summary.LastSeq > 0)
                .Select(summary => summary.LastSeq)
                .Distinct()
                .ToList();

            var lastMessages = lastSeqs.Count == 0
                ? new Dictionary<Guid, ConversationMessage>()
                : (await context.ConversationMessages.AsNoTracking()
                    .Where(message => lastSeqs.Contains(message.Seq))
                    .ToListAsync(cancellationToken))
                  .GroupBy(message => message.ConversationId)
                  .ToDictionary(
                      group => group.Key,
                      group => group.OrderByDescending(message => message.Seq).First());

            var unreadCounts = await (
                from message in context.ConversationMessages.AsNoTracking()
                join participant in context.ConversationParticipants.AsNoTracking()
                    on message.ConversationId equals participant.ConversationId
                where ids.Contains(message.ConversationId)
                      && participant.UserId == currentUserId
                      && message.SenderUserId != currentUserId
                      && message.Seq > participant.LastReadSeq
                group message by message.ConversationId
                into grouped
                select new { ConversationId = grouped.Key, Count = grouped.Count() })
                .ToDictionaryAsync(item => item.ConversationId, item => item.Count, cancellationToken);

            var participantsByConversation = participants
                .GroupBy(participant => participant.ConversationId)
                .ToDictionary(group => group.Key, group => group.ToList());

            var result = new Dictionary<Guid, ConversationDto>();

            foreach (var summary in summaries)
            {
                var conversationParticipants = participantsByConversation.TryGetValue(summary.Id, out var rows)
                    ? rows
                    : new List<ParticipantSummary>();

                var mappedParticipants = conversationParticipants
                    .Select(row =>
                    {
                        var isInstructor = instructorIds.TryGetValue(row.UserId, out var instructorId);
                        learnerIds.TryGetValue(row.UserId, out var learnerId);

                        return new ConversationParticipantDto
                        {
                            UserId = row.UserId,
                            InstructorId = instructorId,
                            LearnerId = learnerId,
                            FullName = row.FullName,
                            ProfilePictureUrl = row.ProfilePictureUrl,
                            IsInstructor = isInstructor,
                            IsOnline = connections.IsOnline(row.UserId)
                        };
                    })
                    .OrderByDescending(participant => participant.IsInstructor)
                    .ThenBy(participant => participant.FullName, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                lastMessages.TryGetValue(summary.Id, out var lastMessage);

                result[summary.Id] = new ConversationDto
                {
                    Id = summary.Id,
                    Type = summary.Type,
                    Participants = mappedParticipants,
                    LastMessage = lastMessage is null ? null : MapMessage(lastMessage, zone),
                    UnreadCount = unreadCounts.TryGetValue(summary.Id, out var unread) ? unread : 0,
                    CreatedAt = DateTimeHelper.Format(summary.CreatedAt, zone),
                    LastActivityAt = lastMessage is null
                        ? DateTimeHelper.Format(summary.CreatedAt, zone)
                        : DateTimeHelper.Format(lastMessage.CreatedAt, zone)
                };
            }

            return result;
        }

        public static ConversationMessageDto MapMessage(ConversationMessage message, TimeZoneInfo? zone)
        {
            return new ConversationMessageDto
            {
                Id = message.Id,
                ConversationId = message.ConversationId,
                Seq = message.Seq,
                SenderUserId = message.SenderUserId,
                Body = message.Body,
                MediaKind = message.MediaKind,
                AttachmentUrl = message.AttachmentUrl,
                AttachmentName = message.AttachmentName,
                SentAt = DateTimeHelper.Format(message.CreatedAt, zone)
            };
        }

        private sealed class ConversationSummary
        {
            public Guid Id { get; set; }
            public ConversationType Type { get; set; }
            public DateTime CreatedAt { get; set; }
            public long LastSeq { get; set; }
        }

        private sealed class ParticipantSummary
        {
            public Guid ConversationId { get; set; }
            public Guid UserId { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string? ProfilePictureUrl { get; set; }
        }

        private sealed class InstructorProfileSummary
        {
            public Guid UserId { get; set; }
            public Guid InstructorId { get; set; }
        }

        private sealed class LearnerProfileSummary
        {
            public Guid UserId { get; set; }
            public Guid LearnerId { get; set; }
        }
    }
}
