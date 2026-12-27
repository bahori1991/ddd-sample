namespace Api.Domain.Users;

public class DuplicateUserNameException(UserName name)
    : Exception($"ユーザー名 '{name.Value}' は既に存在します")
{
    public UserName Name { get; } = name;
}
