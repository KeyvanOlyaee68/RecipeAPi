namespace RecipApi.Application.CQRS.Command
{
    public class UpdateUserPreferencesCommand : ICommand
    {
        public Guid UserId { get; }
        public string DietaryPreference { get; }
        public string HealthGoal { get; }


        public UpdateUserPreferencesCommand(Guid userId, string dietaryPreference, string healthGoal)
        {
            UserId = userId;
            DietaryPreference = dietaryPreference;
            HealthGoal = healthGoal;
        }
    }
}
