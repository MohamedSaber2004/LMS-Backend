namespace LMS.Application.Localization
{
    public static class LocalizationKeys
    {
        public static class ExceptionMessages
        {
            public const string Validation = "ExceptionMessages.Validation";
            public const string InvalidModelState = "ExceptionMessages.InvalidModelState";
            public const string NotFound = "ExceptionMessages.NotFound";
            public const string BadRequest = "ExceptionMessages.BadRequest";
            public const string Unauthorized = "ExceptionMessages.Unauthorized";
            public const string Forbidden = "ExceptionMessages.Forbidden";
            public const string LearnerProfileMissing = "ExceptionMessages.LearnerProfileMissing";
            public const string Conflict = "ExceptionMessages.Conflict";
            public const string InternalServerError = "ExceptionMessages.InternalServerError";
            public const string UnknownException = "ExceptionMessages.UnknownException";
            public const string TooManyRequests = "ExceptionMessages.TooManyRequests";
            public const string PayloadTooLarge = "ExceptionMessages.PayloadTooLarge";
            public const string UnprocessableEntity = "ExceptionMessages.UnprocessableEntity";
            public const string ServiceUnavailable = "ExceptionMessages.ServiceUnavailable";
            public const string NotAcceptable = "ExceptionMessages.NotAcceptable";
            public const string Gone = "ExceptionMessages.Gone";
            public const string MethodNotAllowed = "ExceptionMessages.MethodNotAllowed";
            public const string UnsupportedMediaType = "ExceptionMessages.UnsupportedMediaType";
            public const string RequestTimeout = "ExceptionMessages.RequestTimeout";
            public const string EmailAuthenticationFailed = "ExceptionMessages.EmailAuthenticationFailed";
            public const string EmailServerRejected = "ExceptionMessages.EmailServerRejected";
            public const string EmailServiceNotConfigured = "ExceptionMessages.EmailServiceNotConfigured";
            public const string NetworkConnectionFailed = "ExceptionMessages.NetworkConnectionFailed";
            public const string GoogleAuthNotConfigured = "ExceptionMessages.GoogleAuthNotConfigured";
            public const string GoogleAuthValidationUnavailable = "ExceptionMessages.GoogleAuthValidationUnavailable";
            public const string TokenExpired = "ExceptionMessages.TokenExpired";
            public const string TokenRevoked = "ExceptionMessages.TokenRevoked";
            public const string TokenMissingClaims = "ExceptionMessages.TokenMissingClaims";
            public const string TokenInvalid = "ExceptionMessages.TokenInvalid";
        }

        public static class Attachments
        {
            public const string FileEmpty = "Attachments.FileEmpty";
            public const string FileNotFound = "Attachments.FileNotFound";
            public const string UploadFailed = "Attachments.UploadFailed";
            public const string StorageUnavailable = "Attachments.StorageUnavailable";
            public const string InvalidFormat = "Attachments.InvalidFormat";
            public const string InvalidImageFormat = "Attachments.InvalidImageFormat";
            public const string InvalidVideoFormat = "Attachments.InvalidVideoFormat";
            public const string InvalidAudioFormat = "Attachments.InvalidAudioFormat";
            public const string InvalidFileFormat = "Attachments.InvalidFileFormat";
            public const string NoMediaProvided = "Attachments.NoMediaProvided";
            public const string ProtectedFile = "Attachments.ProtectedFile";
            public const string FileRequired = "Attachments.FileRequired";
            public const string StoredNameRequired = "Attachments.StoredNameRequired";
            public const string InvalidChunkParameters = "Attachments.InvalidChunkParameters";
            public const string UnsupportedMediaKind = "Attachments.UnsupportedMediaKind";
            public const string InvalidPlace = "Attachments.InvalidPlace";
            public const string FileNameRequired = "Attachments.FileNameRequired";
            public const string FileTooLarge = "Attachments.FileTooLarge";
            public const string ChunkedUploadNotFound = "Attachments.ChunkedUploadNotFound";
            public const string ChunkedUploadForbidden = "Attachments.ChunkedUploadForbidden";
            public const string ChunkIndexOutOfRange = "Attachments.ChunkIndexOutOfRange";
            public const string ChunkSizeMismatch = "Attachments.ChunkSizeMismatch";
            public const string ChunkedUploadIncomplete = "Attachments.ChunkedUploadIncomplete";
            public const string AnonymousUploadRestricted = "Attachments.AnonymousUploadRestricted";
        }

        public static class ActionResults
        {
            public const string Updated = "ActionResults.Updated";
            public const string Downloaded = "ActionResults.Downloaded";
        }

        public static class Authentication
        {
            public const string InvalidCredentials = "Authentication.InvalidCredentials";
            public const string AccountDeactivated = "Authentication.AccountDeactivated";
            public const string AccountLocked = "Authentication.AccountLocked";
            public const string EmailNotConfirmed = "Authentication.EmailNotConfirmed";
            public const string EmailRequired = "Authentication.EmailRequired";
            public const string InvalidEmailFormat = "Authentication.InvalidEmailFormat";
            public const string PasswordRequired = "Authentication.PasswordRequired";
            public const string LoginSuccess = "Authentication.LoginSuccess";
            public const string DeviceLimitReached = "Authentication.DeviceLimitReached";
            public const string DeviceIdRequired = "Authentication.DeviceIdRequired";
            public const string DeviceIdInvalid = "Authentication.DeviceIdInvalid";
            public const string DeviceNotRegistered = "Authentication.DeviceNotRegistered";
            public const string OtpSentSuccess = "Authentication.OtpSentSuccess";
            public const string OtpResentSuccess = "Authentication.OtpResentSuccess";
            public const string OtpRateLimited = "Authentication.OtpRateLimited";
            public const string OtpRequired = "Authentication.OtpRequired";
            public const string InvalidOtpFormat = "Authentication.InvalidOtpFormat";
            public const string OtpInvalidOrExpired = "Authentication.OtpInvalidOrExpired";
            public const string OtpVerifiedSuccess = "Authentication.OtpVerifiedSuccess";
            public const string UserNotFound = "Authentication.UserNotFound";
            public const string PasswordResetEmailSubject = "Authentication.PasswordResetEmailSubject";
            public const string PasswordResetEmailBody = "Authentication.PasswordResetEmailBody";
            public const string ResendOtpEmailSubject = "Authentication.ResendOtpEmailSubject";
            public const string ResendOtpEmailBody = "Authentication.ResendOtpEmailBody";
            public const string DefaultUserName = "Authentication.DefaultUserName";
            public const string OtpEmailGreeting = "Authentication.OtpEmailGreeting";
            public const string OtpEmailExpiryNotice = "Authentication.OtpEmailExpiryNotice";
            public const string OtpEmailFooter = "Authentication.OtpEmailFooter";
            public const string CurrentPasswordRequired = "Authentication.CurrentPasswordRequired";
            public const string CurrentPasswordIncorrect = "Authentication.CurrentPasswordIncorrect";
            public const string NewPasswordRequired = "Authentication.NewPasswordRequired";
            public const string NewPasswordMismatch = "Authentication.NewPasswordMismatch";
            public const string NewPasswordSameAsCurrent = "Authentication.NewPasswordSameAsCurrent";
            public const string PasswordTooShort = "Authentication.PasswordTooShort";
            public const string PasswordRequirementsNotMet = "Authentication.PasswordRequirementsNotMet";
            public const string ChangePasswordSuccess = "Authentication.ChangePasswordSuccess";
            public const string PasswordResetSuccess = "Authentication.PasswordResetSuccess";
            public const string RefreshTokenRequired = "Authentication.RefreshTokenRequired";
            public const string RefreshTokenSuccess = "Authentication.RefreshTokenSuccess";
            public const string LogoutSuccess = "Authentication.LogoutSuccess";
            public const string AccountDeletedSuccess = "Authentication.AccountDeletedSuccess";
            public const string FullNameRequired = "Authentication.FullNameRequired";
            public const string FullNameTooLong = "Authentication.FullNameTooLong";
            public const string ProfilePictureUrlTooLong = "Authentication.ProfilePictureUrlTooLong";
            public const string InvalidLanguage = "Authentication.InvalidLanguage";
            public const string LanguageUpdatedSuccess = "Authentication.LanguageUpdatedSuccess";
            public const string CountryNotFound = "Authentication.CountryNotFound";
            public const string ProfileUpdatedSuccess = "Authentication.ProfileUpdatedSuccess";
            public const string ProfileRetrievedSuccess = "Authentication.ProfileRetrievedSuccess";

            public const string ConfirmPasswordRequired = "Authentication.ConfirmPasswordRequired";
            public const string PasswordsDoNotMatch = "Authentication.PasswordsDoNotMatch";
            public const string PhoneNumberRequired = "Authentication.PhoneNumberRequired";
            public const string InvalidPhoneNumber = "Authentication.InvalidPhoneNumber";
            public const string PhoneNumberAlreadyRegistered = "Authentication.PhoneNumberAlreadyRegistered";
            public const string CountryRequired = "Authentication.CountryRequired";
            public const string InvalidRegistrationRole = "Authentication.InvalidRegistrationRole";
            public const string EmailAlreadyRegistered = "Authentication.EmailAlreadyRegistered";
            public const string RegistrationSuccess = "Authentication.RegistrationSuccess";
            public const string InstructorRegistrationPending = "Authentication.InstructorRegistrationPending";

            public const string SpecializationRequired = "Authentication.SpecializationRequired";
            public const string SpecializationTooLong = "Authentication.SpecializationTooLong";
            public const string BioRequired = "Authentication.BioRequired";
            public const string BioTooLong = "Authentication.BioTooLong";
            public const string YearsOfExperienceRequired = "Authentication.YearsOfExperienceRequired";
            public const string InvalidYearsOfExperience = "Authentication.InvalidYearsOfExperience";
            public const string LinkedInUrlTooLong = "Authentication.LinkedInUrlTooLong";
            public const string InvalidLinkedInUrl = "Authentication.InvalidLinkedInUrl";
            public const string CertificatesRequired = "Authentication.CertificatesRequired";
            public const string InvalidCertificateFile = "Authentication.InvalidCertificateFile";
            public const string CertificateFileNotFound = "Authentication.CertificateFileNotFound";
            public const string EducationRequired = "Authentication.EducationRequired";
            public const string EducationTooLong = "Authentication.EducationTooLong";
            public const string BioTooShort = "Authentication.BioTooShort";
            public const string InvalidIntroVideoFile = "Authentication.InvalidIntroVideoFile";
            public const string IntroVideoFileNotFound = "Authentication.IntroVideoFileNotFound";
            public const string RegistrationCodeEmailSubject = "Authentication.RegistrationCodeEmailSubject";
            public const string RegistrationCodeEmailBody = "Authentication.RegistrationCodeEmailBody";
            public const string InstructorEmailVerifiedPending = "Authentication.InstructorEmailVerifiedPending";

            public const string ApplicationIdRequired = "Authentication.ApplicationIdRequired";
            public const string InstructorApplicationNotFound = "Authentication.InstructorApplicationNotFound";
            public const string InstructorApplicationAlreadyReviewed = "Authentication.InstructorApplicationAlreadyReviewed";
            public const string InstructorApprovedSuccess = "Authentication.InstructorApprovedSuccess";
            public const string InstructorRejectedSuccess = "Authentication.InstructorRejectedSuccess";
            public const string RejectionReasonRequired = "Authentication.RejectionReasonRequired";
            public const string RejectionReasonTooLong = "Authentication.RejectionReasonTooLong";
            public const string ReviewNotesTooLong = "Authentication.ReviewNotesTooLong";
            public const string InvalidApplicationStatus = "Authentication.InvalidApplicationStatus";
            public const string PageNumberInvalid = "Authentication.PageNumberInvalid";
            public const string PageSizeInvalid = "Authentication.PageSizeInvalid";
            public const string InstructorApplicationsRetrieved = "Authentication.InstructorApplicationsRetrieved";
            public const string HourlyRateRequired = "Authentication.HourlyRateRequired";
            public const string HourlyRateTooLarge = "Authentication.HourlyRateTooLarge";
            public const string InstructorApplicationNotResubmittable = "Authentication.InstructorApplicationNotResubmittable";
            public const string InstructorApplicationResubmitted = "Authentication.InstructorApplicationResubmitted";
            public const string MyInstructorApplicationRetrieved = "Authentication.MyInstructorApplicationRetrieved";
            public const string InstructorEmailNotVerified = "Authentication.InstructorEmailNotVerified";
        }

        public static class Onboarding
        {
            public const string QuestionKeyRequired = "Onboarding.QuestionKeyRequired";
            public const string QuestionKeyTooLong = "Onboarding.QuestionKeyTooLong";
            public const string QuestionKeyInvalidFormat = "Onboarding.QuestionKeyInvalidFormat";
            public const string QuestionKeyAlreadyExists = "Onboarding.QuestionKeyAlreadyExists";
            public const string TitleRequired = "Onboarding.TitleRequired";
            public const string TitleTooLong = "Onboarding.TitleTooLong";
            public const string InvalidQuestionType = "Onboarding.InvalidQuestionType";
            public const string InvalidAudience = "Onboarding.InvalidAudience";
            public const string SliderBoundsRequired = "Onboarding.SliderBoundsRequired";
            public const string InvalidSliderBounds = "Onboarding.InvalidSliderBounds";
            public const string OptionsRequired = "Onboarding.OptionsRequired";
            public const string SliderNoOptionsAllowed = "Onboarding.SliderNoOptionsAllowed";
            public const string OptionLabelRequired = "Onboarding.OptionLabelRequired";
            public const string OptionLabelTooLong = "Onboarding.OptionLabelTooLong";
            public const string OptionValueRequired = "Onboarding.OptionValueRequired";
            public const string OptionValueTooLong = "Onboarding.OptionValueTooLong";
            public const string DuplicateOptionValue = "Onboarding.DuplicateOptionValue";
            public const string QuestionNotFound = "Onboarding.QuestionNotFound";
            public const string QuestionNotActive = "Onboarding.QuestionNotActive";
            public const string OptionNotFound = "Onboarding.OptionNotFound";
            public const string AnswersRequired = "Onboarding.AnswersRequired";
            public const string DuplicateAnswerQuestion = "Onboarding.DuplicateAnswerQuestion";
            public const string AnswerOptionNotFromQuestion = "Onboarding.AnswerOptionNotFromQuestion";
            public const string SingleOptionRequired = "Onboarding.SingleOptionRequired";
            public const string AtLeastOneOptionRequired = "Onboarding.AtLeastOneOptionRequired";
            public const string NumericValueRequired = "Onboarding.NumericValueRequired";
            public const string NumericValueOutOfRange = "Onboarding.NumericValueOutOfRange";
            public const string QuestionsRetrieved = "Onboarding.QuestionsRetrieved";
            public const string QuestionCreatedSuccess = "Onboarding.QuestionCreatedSuccess";
            public const string QuestionUpdatedSuccess = "Onboarding.QuestionUpdatedSuccess";
            public const string QuestionDeletedSuccess = "Onboarding.QuestionDeletedSuccess";
            public const string OptionCreatedSuccess = "Onboarding.OptionCreatedSuccess";
            public const string OptionUpdatedSuccess = "Onboarding.OptionUpdatedSuccess";
            public const string OptionDeletedSuccess = "Onboarding.OptionDeletedSuccess";
            public const string AnswersSubmittedSuccess = "Onboarding.AnswersSubmittedSuccess";
            public const string AnswersRetrieved = "Onboarding.AnswersRetrieved";
            public const string LearnerAnswersRetrievedForInstructor = "Onboarding.LearnerAnswersRetrievedForInstructor";
            public const string InstructorOnboardingStatusRetrieved = "Onboarding.InstructorOnboardingStatusRetrieved";
            public const string InstructorAnswersRetrieved = "Onboarding.InstructorAnswersRetrieved";
            public const string InstructorsRetrieved = "Onboarding.InstructorsRetrieved";
            public const string InstructorDetailsRetrieved = "Onboarding.InstructorDetailsRetrieved";
            public const string InstructorReviewsRetrieved = "Onboarding.InstructorReviewsRetrieved";
            public const string PriceRangeInvalid = "Onboarding.PriceRangeInvalid";
            public const string PageNumberInvalid = "Onboarding.PageNumberInvalid";
            public const string PageSizeInvalid = "Onboarding.PageSizeInvalid";
            public const string SpecializationTooLong = "Onboarding.SpecializationTooLong";
            public const string SearchTooLong = "Onboarding.SearchTooLong";
        }

        public static class Availability
        {
            public const string InstructorIdRequired = "Availability.InstructorIdRequired";
            public const string SlotIdRequired = "Availability.SlotIdRequired";
            public const string SlotNotFound = "Availability.SlotNotFound";
            public const string InstructorNotFound = "Availability.InstructorNotFound";
            public const string InstructorNotApproved = "Availability.InstructorNotApproved";
            public const string DayInvalid = "Availability.DayInvalid";
            public const string DayRequiredForTimeFilter = "Availability.DayRequiredForTimeFilter";
            public const string FilterTimeRangeInvalid = "Availability.FilterTimeRangeInvalid";
            public const string FilterTimeOutOfRange = "Availability.FilterTimeOutOfRange";
            public const string EndTimeAfterStartTime = "Availability.EndTimeAfterStartTime";
            public const string OverlappingSlot = "Availability.OverlappingSlot";
            public const string SlotTooShort = "Availability.SlotTooShort";
            public const string SlotCreatedSuccess = "Availability.SlotCreatedSuccess";
            public const string SlotUpdatedSuccess = "Availability.SlotUpdatedSuccess";
            public const string SlotDeletedSuccess = "Availability.SlotDeletedSuccess";
            public const string SlotsRetrieved = "Availability.SlotsRetrieved";
            public const string AvailabilityRetrieved = "Availability.AvailabilityRetrieved";
            public const string PageNumberInvalid = "Availability.PageNumberInvalid";
            public const string PageSizeInvalid = "Availability.PageSizeInvalid";
            public const string SlotHasSessions = "Availability.SlotHasSessions";
            public const string TimezoneUnresolved = "Availability.TimezoneUnresolved";
            public const string DateInPast = "Availability.DateInPast";
            public const string NoWindowsOnDay = "Availability.NoWindowsOnDay";
            public const string DayUpdatedSuccess = "Availability.DayUpdatedSuccess";
            public const string WindowUpdatedSuccess = "Availability.WindowUpdatedSuccess";
            public const string VacationModeUpdatedSuccess = "Availability.VacationModeUpdatedSuccess";
            public const string DateRangeRequired = "Availability.DateRangeRequired";
            public const string DateRangeInvalid = "Availability.DateRangeInvalid";
            public const string DateRangeTooLarge = "Availability.DateRangeTooLarge";
            public const string CalendarRetrieved = "Availability.CalendarRetrieved";
            public const string VacationConflictsChecked = "Availability.VacationConflictsChecked";
        }

        public static class Sessions
        {
            public const string TabInvalid = "Sessions.TabInvalid";
            public const string PageNumberInvalid = "Sessions.PageNumberInvalid";
            public const string PageSizeInvalid = "Sessions.PageSizeInvalid";
            public const string SessionIdRequired = "Sessions.SessionIdRequired";
            public const string InstructorIdRequired = "Sessions.InstructorIdRequired";
            public const string StartTimeRequired = "Sessions.StartTimeRequired";
            public const string StartTimeElapsed = "Sessions.StartTimeElapsed";
            public const string TimeOutsideAvailability = "Sessions.TimeOutsideAvailability";
            public const string RequestedTimeBlocked = "Sessions.RequestedTimeBlocked";
            public const string SlotNotFound = "Sessions.SlotNotFound";
            public const string NoAvailabilityOnDate = "Sessions.NoAvailabilityOnDate";
            public const string DateRangeRequired = "Sessions.DateRangeRequired";
            public const string DateRangeInvalid = "Sessions.DateRangeInvalid";
            public const string DateRangeTooLarge = "Sessions.DateRangeTooLarge";
            public const string InstructorNotBookable = "Sessions.InstructorNotBookable";
            public const string InstructorBusy = "Sessions.InstructorBusy";
            public const string InstructorBreakTooShort = "Sessions.InstructorBreakTooShort";
            public const string LearnerBusy = "Sessions.LearnerBusy";
            public const string LearnerBreakTooShort = "Sessions.LearnerBreakTooShort";
            public const string ReasonTooLong = "Sessions.ReasonTooLong";
            public const string SessionNotFound = "Sessions.SessionNotFound";
            public const string SessionNotCancellable = "Sessions.SessionNotCancellable";
            public const string SessionNotReschedulable = "Sessions.SessionNotReschedulable";
            public const string InstructorLockPassed = "Sessions.InstructorLockPassed";
            public const string LearnerLockPassed = "Sessions.LearnerLockPassed";
            public const string RescheduleIdRequired = "Sessions.RescheduleIdRequired";
            public const string RescheduleNotFound = "Sessions.RescheduleNotFound";
            public const string RescheduleNotPending = "Sessions.RescheduleNotPending";
            public const string RescheduleWindowInvalid = "Sessions.RescheduleWindowInvalid";
            public const string RescheduleAlreadyPending = "Sessions.RescheduleAlreadyPending";
            public const string RescheduleDurationChanged = "Sessions.RescheduleDurationChanged";
            public const string RescheduleConflicted = "Sessions.RescheduleConflicted";
            public const string RescheduleNotAllowedForGroup = "Sessions.RescheduleNotAllowedForGroup";
            public const string RescheduleExpired = "Sessions.RescheduleExpired";
            public const string RescheduleWithdrawnSuccess = "Sessions.RescheduleWithdrawnSuccess";
            public const string RescheduleNotWithdrawable = "Sessions.RescheduleNotWithdrawable";
            public const string RescheduleNotOwner = "Sessions.RescheduleNotOwner";
            public const string RescheduleRequestsRetrieved = "Sessions.RescheduleRequestsRetrieved";
            public const string ParticipantsRetrieved = "Sessions.ParticipantsRetrieved";
            public const string SlotsRetrieved = "Sessions.SlotsRetrieved";
            public const string TeacherScheduleRetrieved = "Sessions.TeacherScheduleRetrieved";
            public const string SessionsRetrieved = "Sessions.SessionsRetrieved";
            public const string SessionRetrieved = "Sessions.SessionRetrieved";
            public const string BookingsRetrieved = "Sessions.BookingsRetrieved";
            public const string BookingCreatedSuccess = "Sessions.BookingCreatedSuccess";
            public const string BookingTrialReadySuccess = "Sessions.BookingTrialReadySuccess";
            public const string SessionCancelledSuccess = "Sessions.SessionCancelledSuccess";
            public const string RescheduleRequestedSuccess = "Sessions.RescheduleRequestedSuccess";
            public const string RescheduleApprovedSuccess = "Sessions.RescheduleApprovedSuccess";
            public const string RescheduleDeclinedSuccess = "Sessions.RescheduleDeclinedSuccess";
            public const string DurationInvalid = "Sessions.DurationInvalid";
            public const string SessionTypeInvalid = "Sessions.SessionTypeInvalid";
            public const string InsufficientPackageHours = "Sessions.InsufficientPackageHours";
            public const string PackageDoesNotCoverInstructorRate = "Sessions.PackageDoesNotCoverInstructorRate";
            public const string FreeTrialLessonTitle = "Sessions.FreeTrialLessonTitle";
            public const string GroupSessionsRetrieved = "Sessions.GroupSessionsRetrieved";
            public const string GroupSeatReservedSuccess = "Sessions.GroupSeatReservedSuccess";
            public const string GroupSlotCreatedSuccess = "Sessions.GroupSlotCreatedSuccess";
            public const string GroupSlotCutoffPassed = "Sessions.GroupSlotCutoffPassed";
            public const string GroupSeatAlreadyHeld = "Sessions.GroupSeatAlreadyHeld";
            public const string GroupSeatsFull = "Sessions.GroupSeatsFull";
            public const string GroupSeatsClosedByType = "Sessions.GroupSeatsClosedByType";
            public const string GroupSeatsClosedByStatus = "Sessions.GroupSeatsClosedByStatus";
            public const string AttendanceSheetRetrieved = "Sessions.AttendanceSheetRetrieved";
        }

        public static class HelpCenter
        {
            public const string CategoryIdRequired = "HelpCenter.CategoryIdRequired";
            public const string CategoryNotFound = "HelpCenter.CategoryNotFound";
            public const string CategoryNameRequired = "HelpCenter.CategoryNameRequired";
            public const string CategoryNameTooLong = "HelpCenter.CategoryNameTooLong";
            public const string CategoryNameAlreadyExists = "HelpCenter.CategoryNameAlreadyExists";
            public const string CategoryInUse = "HelpCenter.CategoryInUse";
            public const string ArticleIdRequired = "HelpCenter.ArticleIdRequired";
            public const string ArticleNotFound = "HelpCenter.ArticleNotFound";
            public const string QuestionRequired = "HelpCenter.QuestionRequired";
            public const string QuestionTooLong = "HelpCenter.QuestionTooLong";
            public const string AnswerRequired = "HelpCenter.AnswerRequired";
            public const string AnswerTooLong = "HelpCenter.AnswerTooLong";
            public const string OrderMustBeNonNegative = "HelpCenter.OrderMustBeNonNegative";
            public const string SearchTooLong = "HelpCenter.SearchTooLong";
            public const string PageNumberInvalid = "HelpCenter.PageNumberInvalid";
            public const string PageSizeInvalid = "HelpCenter.PageSizeInvalid";
            public const string CategoryCreatedSuccess = "HelpCenter.CategoryCreatedSuccess";
            public const string CategoryUpdatedSuccess = "HelpCenter.CategoryUpdatedSuccess";
            public const string CategoryDeletedSuccess = "HelpCenter.CategoryDeletedSuccess";
            public const string CategoriesRetrieved = "HelpCenter.CategoriesRetrieved";
            public const string ArticleCreatedSuccess = "HelpCenter.ArticleCreatedSuccess";
            public const string ArticleUpdatedSuccess = "HelpCenter.ArticleUpdatedSuccess";
            public const string ArticleDeletedSuccess = "HelpCenter.ArticleDeletedSuccess";
            public const string ArticlesRetrieved = "HelpCenter.ArticlesRetrieved";
            public const string ArticleRetrieved = "HelpCenter.ArticleRetrieved";
        }

        public static class Courses
        {
            public const string TitleRequired = "Courses.TitleRequired";
            public const string TitleTooLong = "Courses.TitleTooLong";
            public const string OrderMustBeNonNegative = "Courses.OrderMustBeNonNegative";
            public const string PriceMustBePositive = "Courses.PriceMustBePositive";
            public const string PageNumberInvalid = "Courses.PageNumberInvalid";
            public const string PageSizeInvalid = "Courses.PageSizeInvalid";
            public const string SearchTooLong = "Courses.SearchTooLong";
            public const string CourseIdRequired = "Courses.CourseIdRequired";
            public const string CourseNotFound = "Courses.CourseNotFound";
            public const string DescriptionRequired = "Courses.DescriptionRequired";
            public const string DescriptionTooLong = "Courses.DescriptionTooLong";
            public const string LevelInvalid = "Courses.LevelInvalid";
            public const string CourseCreatedSuccess = "Courses.CourseCreatedSuccess";
            public const string CourseUpdatedSuccess = "Courses.CourseUpdatedSuccess";
            public const string CourseDeletedSuccess = "Courses.CourseDeletedSuccess";
            public const string CoursesRetrieved = "Courses.CoursesRetrieved";
            public const string CourseRetrieved = "Courses.CourseRetrieved";
            public const string ExpertNameTooLong = "Courses.ExpertNameTooLong";
            public const string ExpertContactTooLong = "Courses.ExpertContactTooLong";
            public const string ExpertIdRequired = "Courses.ExpertIdRequired";
            public const string ExpertNotFound = "Courses.ExpertNotFound";
            public const string ExpertNameRequired = "Courses.ExpertNameRequired";
            public const string ExpertYearsInvalid = "Courses.ExpertYearsInvalid";
            public const string ExpertEducationTooLong = "Courses.ExpertEducationTooLong";
            public const string ExpertCertificatesCountTooLarge = "Courses.ExpertCertificatesCountTooLarge";
            public const string CertificateFileNameRequired = "Courses.CertificateFileNameRequired";
            public const string CertificateFileNameTooLong = "Courses.CertificateFileNameTooLong";
            public const string ExpertContactRequired = "Courses.ExpertContactRequired";
            public const string ExpertAddedSuccess = "Courses.ExpertAddedSuccess";
            public const string ExpertUpdatedSuccess = "Courses.ExpertUpdatedSuccess";
            public const string ExpertDeletedSuccess = "Courses.ExpertDeletedSuccess";
            public const string LessonIdRequired = "Courses.LessonIdRequired";
            public const string LessonNotFound = "Courses.LessonNotFound";
            public const string VideoSourceRequired = "Courses.VideoSourceRequired";
            public const string UrlTooLong = "Courses.UrlTooLong";
            public const string FileTooLarge = "Courses.FileTooLarge";
            public const string InvalidVideoFile = "Courses.InvalidVideoFile";
            public const string InvalidStudyBookFile = "Courses.InvalidStudyBookFile";
            public const string InvalidCoverFile = "Courses.InvalidCoverFile";
            public const string LessonLocked = "Courses.LessonLocked";
            public const string LessonCreatedSuccess = "Courses.LessonCreatedSuccess";
            public const string LessonUpdatedSuccess = "Courses.LessonUpdatedSuccess";
            public const string LessonDeletedSuccess = "Courses.LessonDeletedSuccess";
            public const string LessonRetrieved = "Courses.LessonRetrieved";
            public const string QuestionIdRequired = "Courses.QuestionIdRequired";
            public const string QuestionNotFound = "Courses.QuestionNotFound";
            public const string QuestionTextRequired = "Courses.QuestionTextRequired";
            public const string QuestionTooLong = "Courses.QuestionTooLong";
            public const string OptionsRequired = "Courses.OptionsRequired";
            public const string OptionsCountInvalid = "Courses.OptionsCountInvalid";
            public const string OptionTextRequired = "Courses.OptionTextRequired";
            public const string OptionTextTooLong = "Courses.OptionTextTooLong";
            public const string ExactlyOneCorrectOptionRequired = "Courses.ExactlyOneCorrectOptionRequired";
            public const string QuestionCreatedSuccess = "Courses.QuestionCreatedSuccess";
            public const string QuestionUpdatedSuccess = "Courses.QuestionUpdatedSuccess";
            public const string QuestionDeletedSuccess = "Courses.QuestionDeletedSuccess";
            public const string AlreadyEnrolled = "Courses.AlreadyEnrolled";
            public const string EnrolledSuccess = "Courses.EnrolledSuccess";
            public const string MyCoursesRetrieved = "Courses.MyCoursesRetrieved";
            public const string WatchSecondsMustBeNonNegative = "Courses.WatchSecondsMustBeNonNegative";
            public const string ProgressUpdatedSuccess = "Courses.ProgressUpdatedSuccess";
            public const string AnswersRequired = "Courses.AnswersRequired";
            public const string AnswerQuestionInvalid = "Courses.AnswerQuestionInvalid";
            public const string AnswerOptionInvalid = "Courses.AnswerOptionInvalid";
            public const string DuplicateAnswerNotAllowed = "Courses.DuplicateAnswerNotAllowed";
            public const string QuizSubmittedSuccess = "Courses.QuizSubmittedSuccess";
            public const string QuizNotTakenYet = "Courses.QuizNotTakenYet";
            public const string QuizResultRetrievedSuccess = "Courses.QuizResultRetrievedSuccess";
            public const string PreviousLessonQuizzesRequired = "Courses.PreviousLessonQuizzesRequired";
            public const string CategoryMissing = "Courses.CategoryMissing";
            public const string CategoryInactive = "Courses.CategoryInactive";
        }

        public static class CourseCategories
        {
            public const string CategoryIdRequired = "CourseCategories.CategoryIdRequired";
            public const string CategoryNotFound = "CourseCategories.CategoryNotFound";
            public const string NameRequired = "CourseCategories.NameRequired";
            public const string NameTooLong = "CourseCategories.NameTooLong";
            public const string NameAlreadyExists = "CourseCategories.NameAlreadyExists";
            public const string CategoryInUse = "CourseCategories.CategoryInUse";
            public const string OrderMustBeNonNegative = "CourseCategories.OrderMustBeNonNegative";
            public const string CategoryCreatedSuccess = "CourseCategories.CategoryCreatedSuccess";
            public const string CategoryUpdatedSuccess = "CourseCategories.CategoryUpdatedSuccess";
            public const string CategoryDeletedSuccess = "CourseCategories.CategoryDeletedSuccess";
            public const string CategoriesRetrieved = "CourseCategories.CategoriesRetrieved";
        }

        public static class TrialPeriods
        {
            public const string IdRequired = "TrialPeriods.IdRequired";
            public const string NotFound = "TrialPeriods.NotFound";
            public const string NameRequired = "TrialPeriods.NameRequired";
            public const string NameTooLong = "TrialPeriods.NameTooLong";
            public const string StartRequired = "TrialPeriods.StartRequired";
            public const string EndsAfterStart = "TrialPeriods.EndsAfterStart";
            public const string SessionsPerLearnerInvalid = "TrialPeriods.SessionsPerLearnerInvalid";
            public const string OverlappingPeriod = "TrialPeriods.OverlappingPeriod";
            public const string CreatedSuccess = "TrialPeriods.CreatedSuccess";
            public const string UpdatedSuccess = "TrialPeriods.UpdatedSuccess";
            public const string DeletedSuccess = "TrialPeriods.DeletedSuccess";
            public const string Retrieved = "TrialPeriods.Retrieved";
        }

        public static class Countries
        {            public const string CountryEnNameRequired = "Countries.CountryEnNameRequired";
            public const string CountryEnNameTooLong = "Countries.CountryEnNameTooLong";
            public const string CodeRequired = "Countries.CodeRequired";
            public const string CodeTooLong = "Countries.CodeTooLong";
            public const string TimezoneIdTooLong = "Countries.TimezoneIdTooLong";
            public const string TimezoneIdInvalid = "Countries.TimezoneIdInvalid";
            public const string CountryCodeAlreadyExists = "Countries.CountryCodeAlreadyExists";
            public const string CountryNameAlreadyExists = "Countries.CountryNameAlreadyExists";
            public const string CountryIdRequired = "Countries.CountryIdRequired";
            public const string CountryNotFound = "Countries.CountryNotFound";
            public const string CannotDeleteCountryInUse = "Countries.CannotDeleteCountryInUse";
            public const string CountryCreatedSuccess = "Countries.CountryCreatedSuccess";
            public const string CountryUpdatedSuccess = "Countries.CountryUpdatedSuccess";
            public const string CountryDeletedSuccess = "Countries.CountryDeletedSuccess";
            public const string CountryRetrieved = "Countries.CountryRetrieved";
            public const string CountriesRetrieved = "Countries.CountriesRetrieved";
            public const string PageNumberInvalid = "Countries.PageNumberInvalid";
            public const string PageSizeInvalid = "Countries.PageSizeInvalid";
        }

        public static class Users
        {
            public const string UserIdRequired = "Users.UserIdRequired";
            public const string UserNotFound = "Users.UserNotFound";
            public const string InvalidRole = "Users.InvalidRole";
            public const string CannotAssignSuperAdminRole = "Users.CannotAssignSuperAdminRole";
            public const string CannotActOnSuperAdminAccount = "Users.CannotActOnSuperAdminAccount";
            public const string CannotDeleteSelf = "Users.CannotDeleteSelf";
            public const string SearchTooLong = "Users.SearchTooLong";
            public const string NoFieldsToUpdate = "Users.NoFieldsToUpdate";
            public const string UserCreatedSuccess = "Users.UserCreatedSuccess";
            public const string UserUpdatedSuccess = "Users.UserUpdatedSuccess";
            public const string UserDeletedSuccess = "Users.UserDeletedSuccess";
            public const string UserRetrieved = "Users.UserRetrieved";
            public const string UsersRetrieved = "Users.UsersRetrieved";
            public const string PasswordChangedSuccess = "Users.PasswordChangedSuccess";
            public const string PageNumberInvalid = "Users.PageNumberInvalid";
            public const string PageSizeInvalid = "Users.PageSizeInvalid";
        }

        public static class InstructorProfile
        {
            public const string ProfileRetrieved = "InstructorProfile.ProfileRetrieved";
            public const string ProfileUpdated = "InstructorProfile.ProfileUpdated";
            public const string EditNotAllowedBeforeApproval = "InstructorProfile.EditNotAllowedBeforeApproval";
        }

        public static class LiveClasses
        {
            public const string SessionIdRequired = "LiveClasses.SessionIdRequired";
            public const string ServiceNotConfigured = "LiveClasses.ServiceNotConfigured";
            public const string OnlyInstructorCanStart = "LiveClasses.OnlyInstructorCanStart";
            public const string OnlyInstructorCanEnd = "LiveClasses.OnlyInstructorCanEnd";
            public const string SessionMustBeConfirmed = "LiveClasses.SessionMustBeConfirmed";
            public const string JoinWindowNotOpen = "LiveClasses.JoinWindowNotOpen";
            public const string SessionWindowPassed = "LiveClasses.SessionWindowPassed";
            public const string ClassAlreadyEnded = "LiveClasses.ClassAlreadyEnded";
            public const string NotAuthorizedToJoin = "LiveClasses.NotAuthorizedToJoin";
            public const string NotAuthorizedToView = "LiveClasses.NotAuthorizedToView";
            public const string NotAuthorizedToRefreshToken = "LiveClasses.NotAuthorizedToRefreshToken";
            public const string RoomNotActive = "LiveClasses.RoomNotActive";
            public const string RoomNotFound = "LiveClasses.RoomNotFound";
            public const string CannotCancelWhileLive = "LiveClasses.CannotCancelWhileLive";
            public const string CannotRescheduleStartedOrEnded = "LiveClasses.CannotRescheduleStartedOrEnded";
            public const string ClassStartedSuccess = "LiveClasses.ClassStartedSuccess";
            public const string JoinedSuccess = "LiveClasses.JoinedSuccess";
            public const string LeftSuccess = "LiveClasses.LeftSuccess";
            public const string ClassEndedSuccess = "LiveClasses.ClassEndedSuccess";
            public const string TokenRefreshedSuccess = "LiveClasses.TokenRefreshedSuccess";
            public const string ConfigRetrieved = "LiveClasses.ConfigRetrieved";
            public const string SessionDetailsRetrieved = "LiveClasses.SessionDetailsRetrieved";
            public const string SessionNotPaidStudent = "LiveClasses.SessionNotPaidStudent";
            public const string SessionNotPaidJoin = "LiveClasses.SessionNotPaidJoin";
            public const string GroupSessionNoPaidSeats = "LiveClasses.GroupSessionNoPaidSeats";
        }

        public static class Packages
        {
            public const string InstructorIdRequired = "Packages.InstructorIdRequired";
            public const string AllInstructors = "Packages.AllInstructors";
            public const string PurchaseSuccess = "Packages.PurchaseSuccess";
            public const string ActivePlanCreditRemaining = "Packages.ActivePlanCreditRemaining";
            public const string CatalogRetrieved = "Packages.CatalogRetrieved";
            public const string PackagesRetrieved = "Packages.PackagesRetrieved";
            public const string PackageHoursExceedTotal = "Packages.PackageHoursExceedTotal";
            public const string PackageAdjustmentHoursNegative = "Packages.PackageAdjustmentHoursNegative";
            public const string PackageAdjustmentReasonRequired = "Packages.PackageAdjustmentReasonRequired";
            public const string PackageAdjustmentReasonTooLong = "Packages.PackageAdjustmentReasonTooLong";
            public const string TierNotFound = "Packages.TierNotFound";
            public const string TiersUnavailable = "Packages.TiersUnavailable";
            public const string TiersRetrieved = "Packages.TiersRetrieved";
            public const string TierCreated = "Packages.TierCreated";
            public const string TierUpdated = "Packages.TierUpdated";
            public const string TierDeleted = "Packages.TierDeleted";
            public const string TierNameRequired = "Packages.TierNameRequired";
            public const string TierNameTooLong = "Packages.TierNameTooLong";
            public const string TierHoursMustBePositive = "Packages.TierHoursMustBePositive";
            public const string TierHoursAlreadyUsed = "Packages.TierHoursAlreadyUsed";
            public const string TierSessionsInvalid = "Packages.TierSessionsInvalid";
            public const string TierDescriptionRequired = "Packages.TierDescriptionRequired";
            public const string TierDescriptionTooLong = "Packages.TierDescriptionTooLong";
            public const string TierIdRequired = "Packages.TierIdRequired";
        }

        public static class Wallets
        {
            public const string SummaryRetrieved = "Wallets.SummaryRetrieved";
            public const string TransactionsRetrieved = "Wallets.TransactionsRetrieved";
            public const string NoTransactions = "Wallets.NoTransactions";
            public const string WithdrawalAmountMustBePositive = "Wallets.WithdrawalAmountMustBePositive";
            public const string WithdrawalAmountExceedsBalance = "Wallets.WithdrawalAmountExceedsBalance";
            public const string WithdrawalSuccess = "Wallets.WithdrawalSuccess";
        }

        public static class Subscriptions        {
            public const string PlanIdRequired = "Subscriptions.PlanIdRequired";
            public const string PlanNotFound = "Subscriptions.PlanNotFound";
            public const string PlanUnavailable = "Subscriptions.PlanUnavailable";
            public const string PlanNameRequired = "Subscriptions.PlanNameRequired";
            public const string PlanNameTooLong = "Subscriptions.PlanNameTooLong";
            public const string PlanDescriptionRequired = "Subscriptions.PlanDescriptionRequired";
            public const string PlanDescriptionTooLong = "Subscriptions.PlanDescriptionTooLong";
            public const string PlanPriceInvalid = "Subscriptions.PlanPriceInvalid";
            public const string PlanDurationInvalid = "Subscriptions.PlanDurationInvalid";
            public const string PlanCategoryRequired = "Subscriptions.PlanCategoryRequired";
            public const string PlanCategoryNotFound = "Subscriptions.PlanCategoryNotFound";
            public const string PlanCategoryUnavailable = "Subscriptions.PlanCategoryUnavailable";
            public const string DuplicatePlanForCategory = "Subscriptions.DuplicatePlanForCategory";
            public const string PlanInUse = "Subscriptions.PlanInUse";
            public const string PlanCreatedSuccess = "Subscriptions.PlanCreatedSuccess";
            public const string PlanUpdatedSuccess = "Subscriptions.PlanUpdatedSuccess";
            public const string PlanDeletedSuccess = "Subscriptions.PlanDeletedSuccess";
            public const string PlansRetrieved = "Subscriptions.PlansRetrieved";
            public const string PlanRetrieved = "Subscriptions.PlanRetrieved";
            public const string SubscriptionNotFound = "Subscriptions.SubscriptionNotFound";
            public const string SubscriptionRequired = "Subscriptions.SubscriptionRequired";
            public const string SubscriptionActivatedSuccess = "Subscriptions.SubscriptionActivatedSuccess";
            public const string MySubscriptionsRetrieved = "Subscriptions.MySubscriptionsRetrieved";
        }

        public static class InstructorBanPolicy
        {
            public const string Retrieved = "InstructorBanPolicy.Retrieved";
            public const string Updated = "InstructorBanPolicy.Updated";
            public const string DurationOutOfRange = "InstructorBanPolicy.DurationOutOfRange";
        }

        public static class LearnerDevices
        {
            public const string PolicyRetrieved = "LearnerDevices.PolicyRetrieved";
            public const string PolicyUpdated = "LearnerDevices.PolicyUpdated";
            public const string InactivityOutOfRange = "LearnerDevices.InactivityOutOfRange";
            public const string DevicesRetrieved = "LearnerDevices.DevicesRetrieved";
            public const string LearnerNotFound = "LearnerDevices.LearnerNotFound";
            public const string DeviceNotFound = "LearnerDevices.DeviceNotFound";
            public const string DeviceRemoved = "LearnerDevices.DeviceRemoved";
            public const string DevicesReset = "LearnerDevices.DevicesReset";
        }

        public static class InstructorBan
        {
            public const string InstructorIdRequired = "InstructorBan.InstructorIdRequired";
            public const string ReasonRequired = "InstructorBan.ReasonRequired";
            public const string ReasonTooLong = "InstructorBan.ReasonTooLong";
            public const string AlreadyBanned = "InstructorBan.AlreadyBanned";
            public const string AlreadyBannedIndefinitely = "InstructorBan.AlreadyBannedIndefinitely";
            public const string BannedSuccess = "InstructorBan.BannedSuccess";
            public const string NotBanned = "InstructorBan.NotBanned";
            public const string UnbannedSuccess = "InstructorBan.UnbannedSuccess";
        }

        public static class AdminManagement
        {
            public const string TeachersRetrievedSuccess = "AdminManagement.TeachersRetrievedSuccess";
            public const string TeacherDetailsRetrievedSuccess = "AdminManagement.TeacherDetailsRetrievedSuccess";
            public const string TeacherStatusUpdatedSuccess = "AdminManagement.TeacherStatusUpdatedSuccess";
            public const string PackagesRetrievedSuccess = "AdminManagement.PackagesRetrievedSuccess";
            public const string PackageAdjustedSuccess = "AdminManagement.PackageAdjustedSuccess";
            public const string SessionsRetrievedSuccess = "AdminManagement.SessionsRetrievedSuccess";
            public const string SessionCancelledSuccess = "AdminManagement.SessionCancelledSuccess";
            public const string OverviewRetrievedSuccess = "AdminManagement.OverviewRetrievedSuccess";
        }

        public static class TeacherManagement
        {
            public const string LearnersRetrievedSuccess = "TeacherManagement.LearnersRetrievedSuccess";
            public const string LearnerDetailsRetrievedSuccess = "TeacherManagement.LearnerDetailsRetrievedSuccess";
            public const string LearnerProfileRetrievedSuccess = "TeacherManagement.LearnerProfileRetrievedSuccess";
        }

        public static class TeacherDashboard
        {
            public const string OverviewRetrieved = "TeacherDashboard.OverviewRetrieved";
        }

        public static class Reviews
        {
            public const string SessionIdRequired = "Reviews.SessionIdRequired";
            public const string RatingRangeInvalid = "Reviews.RatingRangeInvalid";
            public const string CommentTooLong = "Reviews.CommentTooLong";
            public const string CannotReviewIncomplete = "Reviews.CannotReviewIncomplete";
            public const string AlreadyReviewed = "Reviews.AlreadyReviewed";
            public const string ReviewSuccess = "Reviews.ReviewSuccess";
            public const string CannotRateLearnerIncomplete = "Reviews.CannotRateLearnerIncomplete";
            public const string LearnerIdRequired = "Reviews.LearnerIdRequired";
            public const string LearnerNotInSession = "Reviews.LearnerNotInSession";
            public const string LearnerAlreadyRated = "Reviews.LearnerAlreadyRated";
            public const string LearnerRatingSuccess = "Reviews.LearnerRatingSuccess";
        }

        public static class LearnerProfile
        {
            public const string ReviewsRetrieved = "LearnerProfile.ReviewsRetrieved";
            public const string InstructorsRetrieved = "LearnerProfile.InstructorsRetrieved";
            public const string InstructorDetailsRetrieved = "LearnerProfile.InstructorDetailsRetrieved";
        }

        public static class Pricing
        {
            public const string InstructorIdRequired = "Pricing.InstructorIdRequired";
            public const string HourlyRateMustBePositive = "Pricing.HourlyRateMustBePositive";
            public const string CommissionRateRange = "Pricing.CommissionRateRange";
            public const string PricingUpdatedSuccess = "Pricing.PricingUpdatedSuccess";
        }

        public static class Policies
        {
            public const string NotFound = "Policies.NotFound";
            public const string Retrieved = "Policies.Retrieved";
            public const string UpdatedSuccess = "Policies.UpdatedSuccess";
            public const string TermsName = "Policies.TermsName";
            public const string PrivacyName = "Policies.PrivacyName";
            public const string RefundName = "Policies.RefundName";
            public const string TitleRequired = "Policies.TitleRequired";
            public const string TitleTooLong = "Policies.TitleTooLong";
            public const string SectionsRequired = "Policies.SectionsRequired";
            public const string TooManySections = "Policies.TooManySections";
            public const string SectionTitleRequired = "Policies.SectionTitleRequired";
            public const string SectionTitleTooLong = "Policies.SectionTitleTooLong";
            public const string SectionBodyRequired = "Policies.SectionBodyRequired";
            public const string SectionBodyTooLong = "Policies.SectionBodyTooLong";
        }

        public static class AppVersions
        {
            public const string Retrieved = "AppVersions.Retrieved";
            public const string UpdatedSuccess = "AppVersions.UpdatedSuccess";
            public const string LatestVersionRequired = "AppVersions.LatestVersionRequired";
            public const string MinimumVersionRequired = "AppVersions.MinimumVersionRequired";
            public const string InvalidVersion = "AppVersions.InvalidVersion";
            public const string MinimumVersionTooHigh = "AppVersions.MinimumVersionTooHigh";
        }

        public static class Wishlist
        {
            public const string Retrieved = "Wishlist.Retrieved";
            public const string AddedSuccess = "Wishlist.AddedSuccess";
            public const string RemovedSuccess = "Wishlist.RemovedSuccess";
            public const string InstructorNotFound = "Wishlist.InstructorNotFound";
            public const string AlreadyExists = "Wishlist.AlreadyExists";
            public const string NotInWishlist = "Wishlist.NotInWishlist";
        }

        public static class Permissions
        {
            public const string FeaturePrefix = "Permissions.Features";
            public const string ActionPrefix = "Permissions.Actions";
            public const string UnknownPermissionCode = "Permissions.UnknownPermissionCode";
            public const string DuplicatePermissionCode = "Permissions.DuplicatePermissionCode";
            public const string TooManyPermissionCodes = "Permissions.TooManyPermissionCodes";
            public const string CannotGrantPermissionYouDoNotHold = "Permissions.CannotGrantPermissionYouDoNotHold";
            public const string GrantsRequireSubAdminRole = "Permissions.GrantsRequireSubAdminRole";
            public const string CatalogRetrievedSuccess = "Permissions.CatalogRetrievedSuccess";
            public const string GrantsRetrievedSuccess = "Permissions.GrantsRetrievedSuccess";
            public const string GrantsUpdatedSuccess = "Permissions.GrantsUpdatedSuccess";
            public const string ForbiddenMissingPermission = "Permissions.ForbiddenMissingPermission";
        }

        public static class Home
        {
            public const string Retrieved = "Home.Retrieved";
            public const string BudgetUpdated = "Home.BudgetUpdated";
            public const string MaxPriceInvalid = "Home.MaxPriceInvalid";
        }

        public static class Conversations
        {
            public const string Retrieved = "Conversations.Retrieved";
            public const string NotFound = "Conversations.NotFound";
            public const string NotParticipant = "Conversations.NotParticipant";
            public const string StartedSuccess = "Conversations.StartedSuccess";
            public const string MessageSent = "Conversations.MessageSent";
            public const string MessagesRetrieved = "Conversations.MessagesRetrieved";
            public const string MarkedRead = "Conversations.MarkedRead";
            public const string AccessGranted = "Conversations.AccessGranted";
            public const string UnreadRetrieved = "Conversations.UnreadRetrieved";
            public const string CounterpartRequired = "Conversations.CounterpartRequired";
            public const string ConversationIdRequired = "Conversations.ConversationIdRequired";
            public const string SelfConversation = "Conversations.SelfConversation";
            public const string CounterpartNotFound = "Conversations.CounterpartNotFound";
            public const string SenderNotEligible = "Conversations.SenderNotEligible";
            public const string CounterpartInstructorBanned = "Conversations.CounterpartInstructorBanned";
            public const string ChatNotAllowedBetweenRoles = "Conversations.ChatNotAllowedBetweenRoles";
            public const string MessageContentRequired = "Conversations.MessageContentRequired";
            public const string MessageTooLong = "Conversations.MessageTooLong";
            public const string MediaKindRequired = "Conversations.MediaKindRequired";
            public const string MediaKindInvalid = "Conversations.MediaKindInvalid";
            public const string AttachmentUrlTooLong = "Conversations.AttachmentUrlTooLong";
            public const string AttachmentNameTooLong = "Conversations.AttachmentNameTooLong";
            public const string AttachmentNameRequired = "Conversations.AttachmentNameRequired";
            public const string AttachmentInvalid = "Conversations.AttachmentInvalid";
            public const string AttachmentNotFound = "Conversations.AttachmentNotFound";
        }

        public static class Coupons
        {
            public const string Retrieved = "Coupons.Retrieved";
            public const string Created = "Coupons.Created";
            public const string Updated = "Coupons.Updated";
            public const string Deleted = "Coupons.Deleted";
            public const string NotFound = "Coupons.NotFound";
            public const string AlreadyExists = "Coupons.AlreadyExists";
            public const string InvalidCode = "Coupons.InvalidCode";
            public const string Expired = "Coupons.Expired";
            public const string Inactive = "Coupons.Inactive";
            public const string MaxUsageReached = "Coupons.MaxUsageReached";
            public const string NotApplicableToPlan = "Coupons.NotApplicableToPlan";
            public const string MinPriceNotMet = "Coupons.MinPriceNotMet";
            public const string AppliedSuccess = "Coupons.AppliedSuccess";
            public const string ValidatedSuccess = "Coupons.ValidatedSuccess";
            public const string CodeRequired = "Coupons.CodeRequired";
            public const string CodeTooLong = "Coupons.CodeTooLong";
            public const string DiscountTypeInvalid = "Coupons.DiscountTypeInvalid";
            public const string DiscountValueInvalid = "Coupons.DiscountValueInvalid";
            public const string ExpiryDateInvalid = "Coupons.ExpiryDateInvalid";
            public const string MaxUsageInvalid = "Coupons.MaxUsageInvalid";
            public const string MinPlanPriceInvalid = "Coupons.MinPlanPriceInvalid";
            public const string AlreadyUsedByLearner = "Coupons.AlreadyUsedByLearner";
        }

        public static class Notifications
        {
            public const string SentSuccess = "Notifications.SentSuccess";
            public const string Retrieved = "Notifications.Retrieved";
            public const string DetailsRetrieved = "Notifications.DetailsRetrieved";
            public const string MarkedRead = "Notifications.MarkedRead";
            public const string MarkedAllRead = "Notifications.MarkedAllRead";
            public const string NotFound = "Notifications.NotFound";
            public const string TitleRequired = "Notifications.TitleRequired";
            public const string TitleTooLong = "Notifications.TitleTooLong";
            public const string BodyRequired = "Notifications.BodyRequired";
            public const string BodyTooLong = "Notifications.BodyTooLong";
            public const string AudienceInvalid = "Notifications.AudienceInvalid";
            public const string UserIdInvalid = "Notifications.UserIdInvalid";
            public const string UsersNotEligible = "Notifications.UsersNotEligible";
            public const string NoRecipientsFound = "Notifications.NoRecipientsFound";
            public const string FcmTokenRequired = "Notifications.FcmTokenRequired";
            public const string FcmTokenTooLong = "Notifications.FcmTokenTooLong";
            public const string FcmTokenRegistered = "Notifications.FcmTokenRegistered";
            public const string FcmPlatformInvalid = "Notifications.FcmPlatformInvalid";
        }
    }
}
