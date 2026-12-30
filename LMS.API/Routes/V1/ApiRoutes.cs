namespace LMS.API.Routes.V1
{
    public static class ApiRoutes
    {
        public static class Conversations
        {
            public const string Base = BaseRoutes.Base + "/conversations";

            public const string GetAll = "";
            public const string GetById = "{id:guid}";
            public const string Messages = "{id:guid}/messages";
            public const string Read = "{id:guid}/read";
            public const string UnreadCount = "unread-count";
        }

        public static class Attachments
        {
            public const string Base = BaseRoutes.Base + "/attachments";

            public const string Upload = "upload";
            public const string UploadMultiple = "upload-multiple";
            public const string Download = "download";
            public const string Update = "update";

            public const string InitiateChunkedUpload = "chunked/initiate";
            public const string UploadChunk = "chunked/{uploadId:guid}/{index:int}";
            public const string CompleteChunkedUpload = "chunked/{uploadId:guid}/complete";
            public const string AbortChunkedUpload = "chunked/{uploadId:guid}";
        }

        public static class Authentication
        {
            public const string Base = BaseRoutes.Base + "/authentication";

            public const string Login = "login";
            public const string SignInWithGoogle = "/signin-google";
            public const string Register = "register";
            public const string ForgotPassword = "forgot-password";
            public const string ResendOtp = "resend-otp";
            public const string VerifyOtp = "verify-otp";
            public const string ResetPassword = "reset-password";
            public const string ChangePassword = "change-password";
            public const string RefreshToken = "refresh-token";
            public const string Logout = "logout";
            public const string DeleteAccount = "delete-account";
            public const string UpdateUserInformation = "update-user-information";
            public const string UpdateLanguage = "language";
            public const string GetUserProfile = "profile";
        }

        public static class InstructorApplications
        {
            public const string Base = BaseRoutes.Base + "/instructor-applications";

            public const string GetAll = "";
            public const string GetById = "{id:guid}";
            public const string Approve = "approve";
            public const string Reject = "reject";
            public const string SetPricing = "{id:guid}/pricing";
            public const string MyStatus = "my-status";
            public const string Resubmit = "resubmit";
        }

        public static class Onboarding
        {
            public const string Base = BaseRoutes.Base + "/onboarding";

            public const string Questions = "questions";
            public const string Answers = "answers";
            public const string MyAnswers = "my-answers";
            public const string Instructors = "instructors";

            public const string AdminQuestions = "admin/questions";
            public const string AdminQuestionById = "admin/questions/{id:guid}";
            public const string AdminQuestionOptions = "admin/questions/{id:guid}/options";
            public const string AdminOptionById = "admin/options/{id:guid}";

            public const string AdminAnswers = "admin/answers";
            public const string AdminAnswersByLearnerId = "admin/answers/learners/{learnerId:guid}";
            public const string AdminAnswersByUserId = "admin/answers/users/{userId:guid}";
            public const string AdminInstructorAnswers = "admin/instructor-answers";
        }

        public static class InstructorAvailability
        {
            public const string Base = BaseRoutes.Base + "/instructor-availability";

            public const string GetAllPagginated = "pagginated";
            public const string Slots = "instructors/{instructorId:guid}/weekly-slots";
            public const string SlotById = "weekly-slots/{id:guid}";
            public const string SlotByInstructorAndId = "instructors/{instructorId:guid}/weekly-slots/{id:guid}";

            public const string ByInstructorId = "instructors/{instructorId:guid}";
            public const string CalendarByInstructor = "instructors/{instructorId:guid}/calendar";
            public const string CalendarDayByInstructor = "instructors/{instructorId:guid}/calendar/day";
            public const string CalendarWindow = "calendar/window";
            public const string CalendarWindowByInstructor = "instructors/{instructorId:guid}/calendar/window";
            public const string VacationModeByInstructor = "instructors/{instructorId:guid}/vacation-mode";

            public const string My = "my";
            public const string MySlots = "my/weekly-slots";
            public const string MySlotById = "my/weekly-slots/{id:guid}";
            public const string MyCalendar = "my/calendar";
            public const string MyCalendarDay = "my/calendar/day";
            public const string MyCalendarWindow = "my/calendar/window";
        }

        public static class Sessions
        {
            public const string Base = BaseRoutes.Base + "/sessions";

            public const string GetAllPagginated = "";
            public const string MyBookingsPagginated = "my-bookings";
            public const string BookableSlots = "bookable-slots";
            public const string GetById = "{id:guid}";
            public const string Cancel = "{id:guid}/cancel";
            public const string Reschedule = "{id:guid}/reschedule";
            public const string Participants = "{id:guid}/participants";
            public const string Group = "group";
            public const string JoinGroup = "group/{id:guid}/join";
        }

        public static class RescheduleRequests
        {
            public const string Base = BaseRoutes.Base + "/reschedule-requests";

            public const string Approve = "{id:guid}/approve";
            public const string Decline = "{id:guid}/decline";
        }

        public static class Learner
        {
            public const string Base = BaseRoutes.Base + "/learner";

            public static class Teachers
            {
                public const string Base = Learner.Base + "/teachers";
                public const string GetAll = "";
                public const string GetById = "{id:guid}";
                public const string Reviews = "{id:guid}/reviews";
                public const string Schedule = "{id:guid}/schedule";
                public const string ScheduleSegments = "{id:guid}/schedule/segments";
            }

            public static class Packages
            {
                public const string Base = Learner.Base + "/packages";
                public const string AvailablePlans = "available-plans";
                public const string Subscribe = "subscribe";
                public const string MyBalances = "my-balances";
                public const string Wallet = "wallet";
                public const string EnableAutoRenew = "{packageId:guid}/auto-renew/enable";
                public const string DisableAutoRenew = "{packageId:guid}/auto-renew/disable";
                public const string Transactions = "transactions";
            }

            public static class RefundRequests
            {
                public const string Base = Learner.Base + "/refund-requests";
                public const string Create = "";
                public const string GetMy = "";
            }

            public static class Sessions
            {
                public const string Base = Learner.Base + "/sessions";
                public const string Rate = "{id:guid}/rate";
                public const string BookingQuote = "booking-quote";
            }

            public static class Subscriptions
            {
                public const string Base = Learner.Base + "/subscriptions";
                public const string Plans = "plans";
                public const string Subscribe = "subscribe";
                public const string My = "my";
                public const string ValidateCoupon = "validate-coupon";
            }

            public static class Wishlist
            {
                public const string Base = Learner.Base + "/wishlist";
                public const string ByInstructor = "{instructorId:guid}";
            }

            public static class RescheduleRequests
            {
                public const string Base = Learner.Base + "/reschedule-requests";
                public const string GetAll = "";
                public const string Withdraw = "{id:guid}/withdraw";
            }

            public static class Profile
            {
                public const string Base = Learner.Base + "/profile";
                public const string Reviews = "reviews";
                public const string Instructors = "instructors";
                public const string InstructorById = "instructors/{id:guid}";
            }

            public static class Home
            {
                public const string Base = Learner.Base + "/home";
                public const string GetAll = "";
                public const string Budget = "budget";
            }
        }

        public static class Admin
        {
            public const string Base = BaseRoutes.Base + "/admin";

            public static class Teachers
            {
                public const string Base = Admin.Base + "/teachers";
                public const string GetAll = "";
                public const string GetById = "{id:guid}";
                public const string ToggleStatus = "{id:guid}/toggle-status";
                public const string Ban = "{id:guid}/ban";
                public const string Unban = "{id:guid}/unban";
                public const string Wallet = "{id:guid}/wallet";
                public const string Reviews = "{id:guid}/reviews";
                public const string DeleteReview = "{id:guid}/reviews/{reviewId:guid}";
            }

            public static class Sessions
            {
                public const string Base = Admin.Base + "/sessions";
                public const string GetAll = "";
                public const string GetById = "{id:guid}";
                public const string Cancel = "{id:guid}/cancel";
                public const string Attendance = "{id:guid}/attendance";
            }

            public static class Packages
            {
                public const string Base = Admin.Base + "/packages";
                public const string GetAll = "student-subscriptions";
                public const string StudentSubscriptions = "student-subscriptions";
                public const string AssignSessions = "assign-sessions";
                public const string Tiers = "tiers";
                public const string TierById = "tiers/{id:guid}";
                public const string TierInstructors = "tiers/{id:guid}/instructors";
                public const string TierInstructorById = "tiers/{id:guid}/instructors/{instructorId:guid}";
            }

            public static class Finances
            {
                public const string Base = Admin.Base + "/finances";
                public const string Overview = "overview";
                public const string PayoutMethods = "payout-methods";
                public const string TogglePayoutMethod = "payout-methods/{id:guid}/toggle";
                public const string Withdrawals = "withdrawals";
                public const string WithdrawalUnderReview = "withdrawals/{id:guid}/under-review";
                public const string WithdrawalComplete = "withdrawals/{id:guid}/complete";
                public const string WithdrawalReject = "withdrawals/{id:guid}/reject";
                public const string WithdrawalFail = "withdrawals/{id:guid}/fail";
            }

            public static class RefundRequests
            {
                public const string Base = Admin.Base + "/refund-requests";
                public const string GetAll = "";
                public const string GetById = "{id:guid}";
                public const string Approve = "{id:guid}/approve";
                public const string Reject = "{id:guid}/reject";
            }

            public static class Invoices
            {
                public const string Base = Admin.Base + "/invoices";
                public const string GetAll = "";
                public const string GetById = "{id:guid}";
                public const string Create = "";
                public const string Update = "{id:guid}";
                public const string Delete = "{id:guid}";
                public const string Pdf = "{id:guid}/pdf";
            }

            public static class Permissions
            {
                public const string Base = Admin.Base;
                public const string Catalog = "permissions";
                public const string MyPermissions = "permissions/me";
                public const string ForUser = "users/{id:guid}/permissions";
            }

            public static class TrialPeriods
            {
                public const string Base = Admin.Base + "/trial-periods";
                public const string GetAll = "";
                public const string Add = "";
                public const string UpdateById = "{id:guid}";
                public const string DeleteById = "{id:guid}";
            }

            public static class SubscriptionPlans
            {
                public const string Base = Admin.Base + "/subscription-plans";
                public const string GetAll = "";
                public const string Add = "";
                public const string UpdateById = "{id:guid}";
                public const string DeleteById = "{id:guid}";
            }

            public static class Coupons
            {
                public const string Base = Admin.Base + "/coupons";
                public const string GetAll = "";
                public const string GetById = "{id:guid}";
                public const string Add = "";
                public const string UpdateById = "{id:guid}";
                public const string DeleteById = "{id:guid}";
            }

            public static class Settings
            {
                public const string InstructorBan = Admin.Base + "/settings/instructor-ban";
                public const string LearnerDevicePolicy = Admin.Base + "/settings/learner-device-policy";
            }

            public static class LearnerDevices
            {
                public const string Base = Admin.Base + "/learners/{learnerId:guid}/devices";
                public const string GetAll = "";
                public const string GetById = "{deviceId:guid}";
                public const string DeleteById = "{deviceId:guid}";
                public const string ResetAll = "";
            }

            public static class Devices
            {
                public const string Base = Admin.Base + "/devices";
                public const string GetAll = "";
                public const string GetById = "{id:guid}";
            }

            public static class Notifications
            {
                public const string Base = Admin.Base + "/notifications";
                public const string GetAll = "";
                public const string GetById = "{id:guid}";
                public const string Send = "";
            }
        }

        public static class Teacher
        {
            public const string Base = BaseRoutes.Base + "/teacher";
            public const string BanPolicy = Teacher.Base + "/ban-policy";

            public static class Students
            {
                public const string Base = Teacher.Base + "/students";
                public const string GetAll = "";
                public const string OnboardingAnswers = "{learnerId:guid}/onboarding-answers";
                public const string Profile = "{learnerId:guid}/profile";
            }

            public static class Wishlist
            {
                public const string Base = Teacher.Base + "/wishlist";
            }

            public static class RescheduleRequests
            {
                public const string Base = Teacher.Base + "/reschedule-requests";
                public const string GetAll = "";
                public const string Withdraw = "{id:guid}/withdraw";
            }

            public static class Availability
            {
                public const string Base = Teacher.Base + "/availability";
                public const string GetWeeklySlots = "";
                public const string Slots = "weekly-slots";
                public const string SlotById = "weekly-slots/{id:guid}";
                public const string VacationMode = "vacation-mode";
                public const string Calendar = "calendar";
                public const string CalendarDay = "calendar/day";
                public const string CalendarWindow = "calendar/window";
            }

            public static class Wallet
            {
                public const string Base = Teacher.Base + "/wallet";
                public const string Summary = "";
                public const string Transactions = "transactions";
                public const string Withdraw = "withdraw";
                public const string PayoutMethods = "payout-methods";
                public const string WithdrawalPreview = "withdrawals/preview";
                public const string Withdrawals = "withdrawals";
            }

            public static class Sessions
            {
                public const string Base = Teacher.Base + "/sessions";
                public const string CreateGroup = "group";
                public const string RateLearner = "{id:guid}/rate";
            }

            public static class Profile
            {
                public const string Base = Teacher.Base + "/profile";
            }

            public static class Onboarding
            {
                public const string Base = Teacher.Base + "/onboarding";
                public const string Questions = "";
                public const string Answers = "answers";
                public const string MyAnswers = "my-answers";
                public const string Status = "status";
            }

            public static class Dashboard
            {
                public const string Base = Teacher.Base + "/dashboard";
                public const string Overview = "";
            }
        }

        public static class HelpCenter
        {
            public const string Base = BaseRoutes.Base + "/help-center";

            public const string Categories = "categories";
            public const string Articles = "articles";
            public const string ArticleById = "articles/{id:guid}";

            public const string AdminCategories = "admin/categories";
            public const string AdminCategoryById = "admin/categories/{id:guid}";
            public const string AdminArticles = "admin/articles";
            public const string AdminArticleById = "admin/articles/{id:guid}";
        }

        public static class Policies
        {
            public const string Base = BaseRoutes.Base + "/policies";

            public const string Terms = "terms";
            public const string Privacy = "privacy";
            public const string Refund = "refund";
            public const string AdminTerms = "admin/terms";
            public const string AdminPrivacy = "admin/privacy";
            public const string AdminRefund = "admin/refund";
        }

        public static class AboutUs
        {
            public const string Base = BaseRoutes.Base + "/about-us";

            public const string Summary = "summary";
            public const string Details = "";
            public const string Admin = "admin";
        }

        public static class Articles
        {
            public const string Base = BaseRoutes.Base + "/articles";

            public const string GetAll = "";
            public const string GetById = "{id:guid}";
            public const string AdminBase = "admin";
            public const string AdminGetById = "admin/{id:guid}";
            public const string Categories = "categories";
            public const string AdminCategories = "admin/categories";
            public const string AdminCategoryById = "admin/categories/{id:guid}";
        }

        public static class AppVersions
        {
            public const string Base = BaseRoutes.Base + "/app-versions";

            public const string Admin = "admin";
        }

        public static class Courses
        {
            public const string Base = BaseRoutes.Base + "/courses";

            public const string Pagginated = "pagginated";
            public const string Categories = "categories";
            public const string CourseById = "{id:guid}";
            public const string Enroll = "{id:guid}/enroll";
            public const string MyCourses = "my";
            public const string LessonContent = "lessons/{id:guid}/content";
            public const string LessonProgress = "lessons/{id:guid}/progress";
            public const string LessonQuiz = "lessons/{id:guid}/quiz";
            public const string LessonQuizResult = "lessons/{id:guid}/quiz/result";

            public const string AdminCourses = "admin/courses";
            public const string AdminCategories = "admin/categories";
            public const string AdminCategoryById = "admin/categories/{id:guid}";
            public const string AdminCourseById = "admin/courses/{id:guid}";
            public const string AdminLessons = "admin/lessons";
            public const string AdminLessonById = "admin/lessons/{id:guid}";
            public const string AdminQuizQuestions = "admin/quiz-questions";
            public const string AdminQuizQuestionById = "admin/quiz-questions/{id:guid}";
            public const string AdminCourseExperts = "admin/courses/{id:guid}/experts";
            public const string AdminCourseExpertById = "admin/courses/experts/{id:guid}";
        }

        public static class Countries
        {            public const string Base = BaseRoutes.Base + "/countries";
            public const string GetAllPagginated = "pagginated";
            public const string GetById = "{id:guid}";
            public const string Update = "update";
        }

        public static class Users
        {
            public const string Base = BaseRoutes.Base + "/users";

            public const string GetAllPagginated = "pagginated";
            public const string GetById = "{id:guid}";
            public const string Update = "update";
            public const string ChangePassword = "{id:guid}/change-password";
        }

        public static class LiveClasses
        {
            public const string Base = BaseRoutes.Base + "/live-classes";

            public const string Config = "config";
            public const string Start = "{sessionId:guid}/start";
            public const string Join = "{sessionId:guid}/join";
            public const string Leave = "{sessionId:guid}/leave";
            public const string End = "{sessionId:guid}/end";
            public const string GetSession = "{sessionId:guid}";
            public const string Token = "{sessionId:guid}/token";
            public const string Chat = "{sessionId:guid}/chat";
        }

        public static class SupportTickets
        {
            public const string Base = BaseRoutes.Base + "/support/tickets";
            public const string LearnerBase = BaseRoutes.Base + "/learner/support/tickets";
            public const string TeacherBase = BaseRoutes.Base + "/teacher/support/tickets";
            public const string AdminBase = BaseRoutes.Base + "/admin/support/tickets";

            public const string Create = "";
            public const string GetMy = "";
            public const string GetAll = "";
            public const string GetById = "{id:guid}";
            public const string Messages = "{id:guid}/messages";
            public const string Rate = "{id:guid}/rate";
            public const string Status = "{id:guid}/status";
            public const string Priority = "{id:guid}/priority";
            public const string Assign = "{id:guid}/assign";
            public const string Kpi = "kpi";
        }

        public static class SupportCategories
        {
            public const string Base = BaseRoutes.Base + "/support/categories";
            public const string AdminBase = BaseRoutes.Base + "/admin/support/categories";

            public const string GetAll = "";
            public const string Create = "";
            public const string Update = "{id:guid}";
            public const string Delete = "{id:guid}";
        }

        public static class Banners
        {
            public const string Base = BaseRoutes.Base + "/banners";
            public const string AdminBase = BaseRoutes.Base + "/admin/banners";

            public const string GetAll = "";
            public const string GetById = "{id:guid}";
            public const string Create = "";
            public const string Update = "{id:guid}";
            public const string Delete = "{id:guid}";
            public const string ToggleStatus = "{id:guid}/toggle-status";
        }

        public static class Notifications
        {
            public const string Base = BaseRoutes.Base + "/notifications";
            public const string GetMy = "";
            public const string MarkAsRead = "{id:guid}/read";
            public const string MarkAllAsRead = "read-all";
            public const string DeviceToken = "device-token";
        }
    }
}
