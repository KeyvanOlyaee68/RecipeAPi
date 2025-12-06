using RecipApi.Core.Models;

namespace RecipApi.Application.Interfaces
{
    public interface IRecipeRepository
    {
        Task<IEnumerable<Recipe>> GetRecommendedRecipesAsync(User user, int count);
        Task SaveUserRecipeInteractionAsync(UserRecipeInteraction interaction);
        Task<Recipe> GetRecipeByIdAsync(Guid recipeId);
        Task<IEnumerable<Recipe>> GetAllRecipesAsync();
    }
}
