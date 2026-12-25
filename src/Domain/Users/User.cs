using Api.Domain.Shared;

namespace Api.Domain.Users
{
    public sealed class User : Entity<UserId>
    {
        public UserName Name { get; private set; }

        // EF Core用
        private User() { }

        private User(UserName name)
        {
            Name = name;
        }

        private User(UserId id, UserName name)
        {
            Id = id;
            Name = name;
        }

        public static User Create(UserName name) => new(name);

        public static User Reconstitute(UserId id, UserName name) => new(id, name);

        public void ChangeName(UserName name)
        {
            Name = name;
        }
    }
}
