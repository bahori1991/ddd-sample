using Api.Domain.Users;

namespace Api.Application.Users.Dto
{
    public sealed record UserDto
    {
        public long Id { get; }
        public string Name { get; }

        public UserDto(User source)
        {
            Id = source.Id.Value;
            Name = source.Name.Value;
        }
    }
}
