namespace LMS.Application.Common.Interfaces
{
    public interface IInstructorBanJobScheduler
    {
        void ScheduleUnban(Guid instructorId, TimeSpan delay);
    }
}
