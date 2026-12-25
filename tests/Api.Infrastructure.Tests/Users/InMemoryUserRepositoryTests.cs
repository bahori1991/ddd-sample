using Api.Domain.Users;

namespace Api.Infrastructure.Tests.Users
{
    public class InMemoryUserRepositoryTests
    {
        [Fact]
        public async Task SaveAsync_NewUser_CanBeFoundName()
        {
            var repository = new InMemoryUserRepository();
            var userName = UserName.Create("alice");
            var user = User.Create(userName);

            await repository.SaveAsync(user);
            var found = await repository.FindByNameAsync(UserName.Create("alice"));

            Assert.NotNull(found);
            Assert.Equal(user.Id, found.Id);
        }
    }
}
