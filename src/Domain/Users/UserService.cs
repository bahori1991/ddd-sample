namespace Api.Domain.Users
{
    public class UserService(IUserRepository userRepository)
    {
        private readonly IUserRepository _userRepository = userRepository;

        public async Task<bool> Exists(User user)
        {
            var existingUser = await _userRepository.FindByNameAsync(user.Name);

            return existingUser is not null;
        }
    }
}
