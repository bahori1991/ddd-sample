using Api.Domain.Users;

namespace Api.Application.Users.Exceptions;

public class UserNotFoundException(UserId id) : Exception($"ユーザー '{id.Value}' が見つかりません")
{
    public UserId Id { get; } = id;
}
