using Api.Application.Users.Command;
using Api.Application.Users.Exceptions;
using Api.Domain.Users;

namespace Api.Application.Users
{
    public class UserRegisterService(IUserRepository userRepository, UserService userService)
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly UserService _userService = userService;

        public async Task Handle(UserRegisterCommand command)
        {
            var userName = UserName.Create(command.Name);
            var user = User.Create(userName);

            if (await _userService.Exists(user))
            {
                throw new DuplicateUserNameException(userName);
            }

            await _userRepository.SaveAsync(user);
        }
    }
}
