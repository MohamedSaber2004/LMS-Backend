namespace LMS.Application.Features.TeacherDashboard.DTOs
{
    public class InstructorDashboardOverviewDto
    {
        public decimal TotalGrossRevenue { get; set; }
        public decimal TotalWalletBalance { get; set; }
        public decimal TotalPendingEarnings { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalPackageHoursLiability { get; set; }
        public decimal TotalHoursPurchased { get; set; }
        public int TotalPackages { get; set; }
        public int TotalSessions { get; set; }
        public int TotalCompletedSessions { get; set; }
        public int TotalUpcomingSessions { get; set; }
        public int TotalStudents { get; set; }
        public int TotalActiveStudents { get; set; }
        public decimal AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public decimal ThisMonthEarnings { get; set; }
        public int ThisMonthSessions { get; set; }
    }
}
