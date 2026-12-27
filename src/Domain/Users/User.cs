using Api.Primitives;

namespace Api.Domain.Users
{
    public sealed class User : Entity<UserId>
    {
        private UserName Name = null!;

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

        public bool IsNameEqual(UserName name)
        {
            return Name == name;
        }

        public void ChangeName(UserName name)
        {
            Name = name;
        }

        public void Notify(IUserNotification note)
        {
            note.Id(Id);
            note.Name(Name);
        }
    }
}
