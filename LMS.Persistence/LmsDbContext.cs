using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Domain.Common;
using LMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence
{
    public class LmsDbContext: IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid,
        IdentityUserClaim<Guid>, IdentityUserRole<Guid>, IdentityUserLogin<Guid>,
        IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>, ILmsDbContext
    {
        private readonly ICurrentUserService _currentUserService;


        public DbSet<Country> Countries { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<AdminPermissionGrant> AdminPermissionGrants { get; set; }
        public DbSet<Learner> Learners { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<InstructorApplication> InstructorApplications { get; set; }
        public DbSet<InstructorCertificate> InstructorCertificates { get; set; }
        public DbSet<InstructorAvailabilitySlot> InstructorAvailabilitySlots { get; set; }
        public DbSet<AvailabilityInstance> AvailabilityInstances { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<SessionBooking> SessionBookings { get; set; }
        public DbSet<SessionAttendance> SessionAttendances { get; set; }
        public DbSet<RescheduleRequest> RescheduleRequests { get; set; }
        public DbSet<OnboardingQuestion> OnboardingQuestions { get; set; }
        public DbSet<OnboardingOption> OnboardingOptions { get; set; }
        public DbSet<OnboardingAnswer> OnboardingAnswers { get; set; }
        public DbSet<HelpCategory> HelpCategories { get; set; }
        public DbSet<HelpArticle> HelpArticles { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseCategory> CourseCategories { get; set; }
        public DbSet<CourseExpert> CourseExperts { get; set; }
        public DbSet<CourseExpertCertificate> CourseExpertCertificates { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<QuizQuestion> QuizQuestions { get; set; }
        public DbSet<QuizOption> QuizOptions { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }
        public DbSet<LessonProgress> LessonProgress { get; set; }
        public DbSet<QuizAttempt> QuizAttempts { get; set; }
        public DbSet<QuizAttemptAnswer> QuizAttemptAnswers { get; set; }
        public DbSet<LiveRoom> LiveRooms { get; set; }
        public DbSet<LiveRoomParticipant> LiveRoomParticipants { get; set; }
        public DbSet<LiveRoomChatMessage> LiveRoomChatMessages { get; set; }
        public DbSet<LearnerPackage> LearnerPackages { get; set; }
        public DbSet<PackageTier> PackageTiers { get; set; }
        public DbSet<PackageTierInstructor> PackageTierInstructors { get; set; }
        public DbSet<PackageHourAdjustment> PackageHourAdjustments { get; set; }
        public DbSet<PackageCreditTransaction> PackageCreditTransactions { get; set; }
        public DbSet<RefundRequest> RefundRequests { get; set; }
        public DbSet<TeacherWallet> TeacherWallets { get; set; }
        public DbSet<TeacherWalletTransaction> TeacherWalletTransactions { get; set; }
        public DbSet<PayoutMethod> PayoutMethods { get; set; }
        public DbSet<WithdrawalRequest> WithdrawalRequests { get; set; }
        public DbSet<SessionReview> SessionReviews { get; set; }
        public DbSet<LearnerReview> LearnerReviews { get; set; }
        public DbSet<AiAgent> AiAgents { get; set; }
        public DbSet<AiAgentConversation> AiAgentConversations { get; set; }
        public DbSet<AiAgentMessage> AiAgentMessages { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ConversationParticipant> ConversationParticipants { get; set; }
        public DbSet<ConversationMessage> ConversationMessages { get; set; }
        public DbSet<TrialPeriod> TrialPeriods { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<LearnerSubscription> LearnerSubscriptions { get; set; }
        public DbSet<InstructorBanPolicy> InstructorBanPolicies { get; set; }
        public DbSet<InstructorIncident> InstructorIncidents { get; set; }
        public DbSet<LearnerDevice> LearnerDevices { get; set; }
        public DbSet<LearnerDevicePolicy> LearnerDevicePolicies { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<GeneralPolicy> GeneralPolicies { get; set; }
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<ArticleCategory> ArticleCategories { get; set; }
        public DbSet<LandingPageHero> LandingPageHeroes { get; set; }
        public DbSet<LandingPageStatistic> LandingPageStatistics { get; set; }
        public DbSet<LandingPageFeature> LandingPageFeatures { get; set; }
        public DbSet<LandingPageHowItWorksStep> LandingPageHowItWorksSteps { get; set; }
        public DbSet<LandingPageTestimonial> LandingPageTestimonials { get; set; }
        public DbSet<LandingPageFooter> LandingPageFooters { get; set; }
        public DbSet<LandingPageSectionOrder> LandingPageSectionOrders { get; set; }
        public DbSet<AppVersionSetting> AppVersionSettings { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<SupportCategory> SupportCategories { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<SupportTicketMessage> SupportTicketMessages { get; set; }
        public DbSet<SupportTicketAttachment> SupportTicketAttachments { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<CouponUsage> CouponUsages { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationRecipient> NotificationRecipients { get; set; }
        public DbSet<UserFcmToken> UserFcmTokens { get; set; }

        public LmsDbContext(
            ICurrentUserService currentUserService,
            DbContextOptions<LmsDbContext> options) : base(options)
        {
            _currentUserService = currentUserService;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(LmsDbContext).Assembly,
                type => type.Namespace is not null && type.Namespace.EndsWith("Configurations"));

            var dateTimeConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
                v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v.ToUniversalTime(), DateTimeKind.Utc),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            var nullableDateTimeConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime?, DateTime?>(
                v => v.HasValue ? (v.Value.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v.Value.ToUniversalTime(), DateTimeKind.Utc)) : v,
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime))
                    {
                        property.SetValueConverter(dateTimeConverter);
                    }
                    else if (property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(nullableDateTimeConverter);
                    }
                }
            }
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService?.UserId.ToString() ?? "System";

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Modified
                    && entry.Property(entity => entity.Version).OriginalValue is null)
                {
                    entry.State = EntityState.Added;
                }

                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.MarkAsCreated(userId);
                        break;
                    case EntityState.Modified:
                        entry.Entity.MarkAsUpdated(userId);
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.MarkAsDeleted(userId);
                        break;
                }
            }

            foreach (var entry in ChangeTracker.Entries().Where(e => e.Entity is ApplicationUser && e.State != EntityState.Detached))
            {
                var user = (ApplicationUser)entry.Entity;
                switch (entry.State)
                {
                    case EntityState.Added:
                        user.CreatedAt = DateTime.UtcNow;
                        user.CreatedBy = userId;
                        break;
                    case EntityState.Modified:
                        user.UpdatedAt = DateTime.UtcNow;
                        user.UpdatedBy = userId;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        user.MarkAsDeleted();
                        user.DeletedBy = userId;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
