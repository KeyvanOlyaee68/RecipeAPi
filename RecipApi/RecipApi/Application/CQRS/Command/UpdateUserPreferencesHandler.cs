using RecipApi.Application.Interfaces;

namespace RecipApi.Application.CQRS.Command
{
    public class UpdateUserPreferencesHandler : ICommandHandler<UpdateUserPreferencesCommand>
    {
        private readonly IUserRepository _repository;
        public UpdateUserPreferencesHandler(IUserRepository repository)
        {
            _repository = repository;
        }
        public async Task HandleAsync(UpdateUserPreferencesCommand command)
        {
            var user = await _repository.GetUserByIdAsync(command.UserId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }
            user.DietaryPreference = command.DietaryPreference;
            user.HealthGoal = command.HealthGoal;
            await _repository.SaveUserAsync(user);
        }
    }
}
