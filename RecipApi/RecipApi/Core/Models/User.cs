namespace RecipApi.Core.Models
{
    public class User
    {
        public Guid Id { get; set; } = new Guid();
        public string Name { get; set; }
        public string DietaryPreference { get; set; }
        public string HealthGoal { get; set; }

    }
}   
