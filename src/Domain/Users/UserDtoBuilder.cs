namespace Api.Domain.Users;

public class UserDtoBuilder : IUserNotification
{
    private UserId id;
    private UserName? name;

    public void Id(UserId id)
    {
        this.id = id;
    }

    public void Name(UserName name)
    {
        this.name = name;
    }

    public UserDto Build()
    {
        if (name is null)
        {
            throw new InvalidOperationException(
                "nameの値がセットされていないためBuild()を実行できません"
            );
        }

        return new UserDto(id.Value, name.Value);
    }
}
