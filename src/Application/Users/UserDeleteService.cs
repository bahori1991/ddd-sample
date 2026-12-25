using Api.Application.Users.Command;
using Api.Application.Users.Exceptions;
using Api.Domain.Users;

namespace Api.Application.Users
{
    public class UserDeleteService(IUserRepository userRepository)
    {
        private readonly IUserRepository _userRepository = userRepository;

        public async Task Handle(UserDeleteCommand command)
        {
            var userId = UserId.Create(command.Id);
            var user =
                await _userRepository.FindByIdAsync(userId)
                ?? throw new UserNotFoundException(userId);
            await _userRepository.DeleteAsync(user);
        }
    }
}
