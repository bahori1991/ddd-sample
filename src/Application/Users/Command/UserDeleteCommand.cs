namespace Api.Application.Users.Command;

public class UserDeleteCommand(long id)
{
    public long Id { get; } = id;
}
