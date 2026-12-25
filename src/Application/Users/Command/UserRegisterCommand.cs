namespace Api.Application.Users.Command;

public class UserRegisterCommand(string name)
{
    public string Name { get; } = name;
}
