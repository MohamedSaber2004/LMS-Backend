namespace LMS.Application.Common.Options
{
    public class SchedulingOptions
    {
        public const string SectionName = "Scheduling";

        public const int DefaultJoinTailMinutes = 30;

        public int DaysAhead { get; set; } = 30;

        public int JoinTailMinutes { get; set; } = DefaultJoinTailMinutes;

        public int MaxDaysAhead { get; set; } = 365;

        public int InstructorBatchSize { get; set; } = 50;

        public int MinimumBreakMinutes { get; set; } = 15;

        public int AttendanceLateGraceMinutes { get; set; } = 15;

        public int HostNoShowGraceMinutes { get; set; } = 15;

        public int BreakMinutes30 { get; set; } = 5;

        public int BreakMinutes60 { get; set; } = 10;

        public int BreakMinutesFor(int durationMinutes) => durationMinutes switch
        {
            25 or 30 => BreakMinutes30,
            50 or 60 => BreakMinutes60,
            _ => BreakMinutes60
        };

        public int BreakMinutesBetween(int leftDurationMinutes, int rightDurationMinutes)
        {
            var left = BreakMinutesFor(leftDurationMinutes);
            var right = BreakMinutesFor(rightDurationMinutes);

            return left > right ? left : right;
        }

        public int InstructorLockHours { get; set; } = 24;

        public int LearnerLockHours { get; set; } = 24;

        public int GroupJoinCutoffHours { get; set; } = 24;

        public int GroupSessionMinParticipants { get; set; } = 2;

        public int GroupSessionSeatCapacity { get; set; } = 5;
    }
}
