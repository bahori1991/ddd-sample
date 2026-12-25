using Api.Application.Users.Exceptions;
using Api.Domain.Users;
using Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Api.Infrastructure.Users
{
    public class UserRepository(AppDbContext db) : IUserRepository
    {
        private static bool IsUniqueViolation(DbUpdateException ex) =>
            ex.InnerException is PostgresException { SqlState: "23505" };

        public async Task<User?> FindByIdAsync(
            UserId id,
            CancellationToken cancellationToken = default
        )
        {
            return await db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<User?> FindByNameAsync(
            UserName name,
            CancellationToken cancellationToken = default
        )
        {
            return await db.Users.FirstOrDefaultAsync(u => u.Name == name, cancellationToken);
        }

        public async Task SaveAsync(User user, CancellationToken cancellationToken = default)
        {
            var existingUser = await FindByIdAsync(user.Id, cancellationToken);

            if (existingUser is null)
            {
                await db.Users.AddAsync(user, cancellationToken);
            }
            else
            {
                db.Users.Update(user);
            }

            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                throw new DuplicateUserNameException(user.Name);
            }
        }

        public async Task DeleteAsync(User user, CancellationToken cancellationToken = default)
        {
            var existingUser = await FindByIdAsync(user.Id, cancellationToken);

            if (existingUser != null)
            {
                db.Users.Remove(existingUser);
                await db.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
