using RecipApi.Application.Interfaces;

namespace RecipApi.Infrastructure
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly List<Core.Models.Recipe> _recipes;
        public RecipeRepository()
        {
            // Sample in-memory data
            _recipes = new List<Core.Models.Recipe>
            {
                new Core.Models.Recipe { Id = Guid.NewGuid(), Title = "Spaghetti Bolognese", Calories = 600, Protein = 25, Carbs = 75, Fat = 20 },
                new Core.Models.Recipe { Id = Guid.NewGuid(), Title = "Chicken Salad", Calories = 400, Protein = 30, Carbs = 20, Fat = 15 },
                // Add more sample recipes as needed
            };
        }
        public Task<IEnumerable<Core.Models.Recipe>> GetRecommendedRecipesAsync(Core.Models.User user, int count)
        {
            // Simple recommendation logic based on user's dietary preference
            var recommended = _recipes.Take(count);
            return Task.FromResult(recommended);
        }
        public Task SaveUserRecipeInteractionAsync(Core.Models.UserRecipeInteraction interaction)
        {
            // Save interaction logic (in-memory for this example)
            return Task.CompletedTask;
        }
        public Task<Core.Models.Recipe> GetRecipeByIdAsync(Guid recipeId)
        {
            var recipe = _recipes.FirstOrDefault(r => r.Id == recipeId);
            return Task.FromResult(recipe);
        }
        public Task<IEnumerable<Core.Models.Recipe>> GetAllRecipesAsync()
        {
            return Task.FromResult<IEnumerable<Core.Models.Recipe>>(_recipes);
        }

    }
}
