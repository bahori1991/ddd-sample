using Api.Application.Users.Command;
using Api.Application.Users.Exceptions;
using Api.Domain.Users;

namespace Api.Application.Users
{
    public class UserUpdateService(IUserRepository userRepository, UserService userService)
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly UserService _userService = userService;

        public async Task Handle(UserUpdateCommand command)
        {
            var userId = UserId.Create(command.Id);
            var user =
                await _userRepository.FindByIdAsync(userId)
                ?? throw new UserNotFoundException(userId);

            var name = command.Name;

            if (name is not null)
            {
                var newUserName = UserName.Create(name);

                if (user.IsNameEqual(newUserName))
                {
                    return;
                }

                user.ChangeName(newUserName);

                if (await _userService.Exists(newUserName))
                {
                    throw new DuplicateUserNameException(newUserName);
                }

                await _userRepository.SaveAsync(user);
            }
        }
    }
}
