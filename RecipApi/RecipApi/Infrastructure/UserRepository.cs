using RecipApi.Application.Interfaces;

namespace RecipApi.Infrastructure
{
    public class UserRepository : IUserRepository
    {
        private readonly List<Core.Models.User> _users;
        public UserRepository()
        {
            // Sample in-memory data
            _users = new List<Core.Models.User>
            {
                new Core.Models.User { Id = Guid.NewGuid(), Name = "Alice", DietaryPreference = "Vegetarian", HealthGoal = "Weight Loss" },
                new Core.Models.User { Id = Guid.NewGuid(), Name = "Bob", DietaryPreference = "Keto", HealthGoal = "Muscle Gain" },
                // Add more sample users as needed
            };
        }
        public Task<Core.Models.User> GetUserByIdAsync(Guid userId)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            return Task.FromResult(user);
        }
        public Task SaveUserAsync(Core.Models.User user)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser != null)
            {
                _users.Remove(existingUser);
            }
            _users.Add(user);
            return Task.CompletedTask;
        }
        public Task<IEnumerable<Core.Models.User>> GetAllUsersAsync()
        {
            return Task.FromResult<IEnumerable<Core.Models.User>>(_users);
        }
        public Task DeleteUserAsync(Guid userId)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                _users.Remove(user);
            }
            return Task.CompletedTask;
        }
    }
}
