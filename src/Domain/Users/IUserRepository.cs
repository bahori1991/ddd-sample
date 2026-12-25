namespace Api.Domain.Users
{
    public interface IUserRepository
    {
        Task SaveAsync(User user, CancellationToken cancellationToken = default);
        Task<User?> FindByIdAsync(UserId id, CancellationToken cancellationToken = default);
        Task<User?> FindByNameAsync(UserName name, CancellationToken cancellationToken = default);
        Task DeleteAsync(User user, CancellationToken cancellationToken = default);
    }
}
