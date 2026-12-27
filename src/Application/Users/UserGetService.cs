using Api.Application.Users.Command;
using Api.Domain.Users;

namespace Api.Application.Users
{
    public class UserGetService(IUserRepository userRepository)
    {
        private readonly IUserRepository _userRepository = userRepository;

        public async Task<UserDto?> Handle(UserGetCommand command)
        {
            var userId = UserId.Create(command.Id);
            var user = await _userRepository.FindByIdAsync(userId);

            if (user is null)
            {
                return null;
            }

            var builder = new UserDtoBuilder();
            user.Notify(builder);

            return builder.Build();
        }
    }
}
