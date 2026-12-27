namespace Api.Domain.Users
{
    public class UserService(IUserRepository userRepository)
    {
        private readonly IUserRepository _userRepository = userRepository;

        public async Task<bool> Exists(UserName name)
        {
            var existingUser = await _userRepository.FindByNameAsync(name);

            return existingUser is not null;
        }
    }
}
