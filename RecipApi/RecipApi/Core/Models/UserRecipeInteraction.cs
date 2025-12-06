namespace RecipApi.Core.Models
{
    public class UserRecipeInteraction
    {
        public Guid Id { get; set; } = new Guid();
        public Guid UserId { get; set; }
        public Guid RecipeId { get; set; }
        public bool Liked { get; set; }
        public DateTime InteractionDate { get; set; }
        public string Description { get; set; }
    }
}
