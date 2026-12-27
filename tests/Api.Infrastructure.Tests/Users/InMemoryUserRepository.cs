using Api.Domain.Users;

namespace Api.Infrastructure.Tests.Users
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = [];

        public Task<User?> FindByIdAsync(UserId id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
        }

        public Task<User?> FindByNameAsync(
            UserName name,
            CancellationToken cancellationToken = default
        )
        {
            return Task.FromResult(_users.FirstOrDefault(u => u.IsNameEqual(name)));
        }

        public Task SaveAsync(User user, CancellationToken cancellationToken = default)
        {
            var index = _users.FindIndex(u => u.Id == user.Id);

            if (index >= 0)
            {
                _users[index] = user;
            }
            else
            {
                _users.Add(user);
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(User user, CancellationToken cancellationToken = default)
        {
            var index = _users.FindIndex(u => u.Id == user.Id);

            if (index >= 0)
            {
                _users.RemoveAt(index);
            }

            return Task.CompletedTask;
        }
    }
}
