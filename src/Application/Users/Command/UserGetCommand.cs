namespace Api.Application.Users.Command;

public class UserGetCommand(long id)
{
    public long Id { get; } = id;
}
