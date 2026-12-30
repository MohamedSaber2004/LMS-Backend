using LMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Common.Interfaces
{
    public interface ILmsDbContext : IAsyncDisposable
    {
        DbSet<Country> Countries { get; }
        DbSet<ApplicationUser> ApplicationUsers { get; }
        DbSet<UserRefreshToken> UserRefreshTokens { get; }
        DbSet<AdminPermissionGrant> AdminPermissionGrants { get; }
        DbSet<Learner> Learners { get; }
        DbSet<Instructor> Instructors { get; }
        DbSet<InstructorApplication> InstructorApplications { get; }
        DbSet<InstructorCertificate> InstructorCertificates { get; }
        DbSet<InstructorAvailabilitySlot> InstructorAvailabilitySlots { get; }
        DbSet<AvailabilityInstance> AvailabilityInstances { get; }
        DbSet<Session> Sessions { get; }
        DbSet<SessionBooking> SessionBookings { get; }
        DbSet<SessionAttendance> SessionAttendances { get; }
        DbSet<RescheduleRequest> RescheduleRequests { get; }
        DbSet<OnboardingQuestion> OnboardingQuestions { get; }
        DbSet<OnboardingOption> OnboardingOptions { get; }
        DbSet<OnboardingAnswer> OnboardingAnswers { get; }
        DbSet<HelpCategory> HelpCategories { get; }
        DbSet<HelpArticle> HelpArticles { get; }
        DbSet<Course> Courses { get; }
        DbSet<CourseCategory> CourseCategories { get; }
        DbSet<CourseExpert> CourseExperts { get; }
        DbSet<CourseExpertCertificate> CourseExpertCertificates { get; }
        DbSet<Lesson> Lessons { get; }
        DbSet<QuizQuestion> QuizQuestions { get; }
        DbSet<QuizOption> QuizOptions { get; }
        DbSet<CourseEnrollment> CourseEnrollments { get; }
        DbSet<LessonProgress> LessonProgress { get; }
        DbSet<QuizAttempt> QuizAttempts { get; }
        DbSet<QuizAttemptAnswer> QuizAttemptAnswers { get; }
        DbSet<LiveRoom> LiveRooms { get; }
        DbSet<LiveRoomParticipant> LiveRoomParticipants { get; }
        DbSet<LiveRoomChatMessage> LiveRoomChatMessages { get; }
        DbSet<LearnerPackage> LearnerPackages { get; }
        DbSet<PackageTier> PackageTiers { get; }
        DbSet<PackageTierInstructor> PackageTierInstructors { get; }
        DbSet<PackageHourAdjustment> PackageHourAdjustments { get; }
        DbSet<PackageCreditTransaction> PackageCreditTransactions { get; }
        DbSet<RefundRequest> RefundRequests { get; }
        DbSet<TeacherWallet> TeacherWallets { get; }
        DbSet<TeacherWalletTransaction> TeacherWalletTransactions { get; }
        DbSet<PayoutMethod> PayoutMethods { get; }
        DbSet<WithdrawalRequest> WithdrawalRequests { get; }
        DbSet<SessionReview> SessionReviews { get; }
        DbSet<LearnerReview> LearnerReviews { get; }
        DbSet<AiAgent> AiAgents { get; }
        DbSet<AiAgentConversation> AiAgentConversations { get; }
        DbSet<AiAgentMessage> AiAgentMessages { get; }
        DbSet<Conversation> Conversations { get; }
        DbSet<ConversationParticipant> ConversationParticipants { get; }
        DbSet<ConversationMessage> ConversationMessages { get; }
        DbSet<TrialPeriod> TrialPeriods { get; }
        DbSet<SubscriptionPlan> SubscriptionPlans { get; }
        DbSet<LearnerSubscription> LearnerSubscriptions { get; }
        DbSet<InstructorBanPolicy> InstructorBanPolicies { get; }
        DbSet<InstructorIncident> InstructorIncidents { get; }
        DbSet<LearnerDevice> LearnerDevices { get; }
        DbSet<LearnerDevicePolicy> LearnerDevicePolicies { get; }
        DbSet<Policy> Policies { get; }
        DbSet<GeneralPolicy> GeneralPolicies { get; }
        DbSet<AboutUs> AboutUs { get; }
        DbSet<Article> Articles { get; }
        DbSet<ArticleCategory> ArticleCategories { get; }
        DbSet<LandingPageHero> LandingPageHeroes { get; }
        DbSet<LandingPageStatistic> LandingPageStatistics { get; }
        DbSet<LandingPageFeature> LandingPageFeatures { get; }
        DbSet<LandingPageHowItWorksStep> LandingPageHowItWorksSteps { get; }
        DbSet<LandingPageTestimonial> LandingPageTestimonials { get; }
        DbSet<LandingPageFooter> LandingPageFooters { get; }
        DbSet<LandingPageSectionOrder> LandingPageSectionOrders { get; }
        DbSet<AppVersionSetting> AppVersionSettings { get; }
        DbSet<WishlistItem> WishlistItems { get; }
        DbSet<SupportTicket> SupportTickets { get; }
        DbSet<SupportCategory> SupportCategories { get; }
        DbSet<SupportTicketMessage> SupportTicketMessages { get; }
        DbSet<SupportTicketAttachment> SupportTicketAttachments { get; }
        DbSet<Banner> Banners { get; }
        DbSet<Coupon> Coupons { get; }
        DbSet<CouponUsage> CouponUsages { get; }
        DbSet<Invoice> Invoices { get; }
        DbSet<InvoiceItem> InvoiceItems { get; }
        DbSet<Notification> Notifications { get; }
        DbSet<NotificationRecipient> NotificationRecipients { get; }
        DbSet<UserFcmToken> UserFcmTokens { get; }
        DbSet<IdentityRole<Guid>> Roles { get; }
        DbSet<IdentityUserRole<Guid>> UserRoles { get; }

        DbSet<TEntity> Set<TEntity>() where TEntity : class;

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
