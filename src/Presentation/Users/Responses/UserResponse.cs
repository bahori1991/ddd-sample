using Api.Application.Users.Dto;

namespace Api.Presentation.Users.Responses;

public sealed record UserResponse(long Id, string Name)
{
    public static UserResponse From(UserDto dto) => new(dto.Id, dto.Name);
}
