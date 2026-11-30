namespace LMS.API.Services
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
        bool IsAuthenticated { get; }
        bool IsInstructor { get; }
        bool IsEmailVerified { get; }
        string? IpAddress { get; }
        int? UserTypes { get; }
        IReadOnlyCollection<int> PermissionCodes { get; }
        string CorrelationId { get; }
        string? Email { get; }
        string? FullName { get; }
        string? Device { get; }
    }
}
