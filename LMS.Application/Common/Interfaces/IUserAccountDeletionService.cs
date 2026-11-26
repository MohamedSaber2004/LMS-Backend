namespace LMS.Application.Common.Interfaces
{
    public interface IUserAccountDeletionService
    {
        Task SoftDeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);
        Task HardDeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}

