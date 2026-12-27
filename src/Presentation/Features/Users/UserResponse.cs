using Api.Domain.Users;

namespace Api.Presentation.Features.Users;

public sealed record UserResponse(long Id, string Name)
{
    public static UserResponse From(UserDto dto) => new(dto.Id, dto.Name);
}
