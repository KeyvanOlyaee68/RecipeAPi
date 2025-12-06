using RecipApi.Core.Models;

namespace RecipApi.Application.Interfaces
{
    public interface IUserRecipeInteractionRepository
    {
        Task SaveUserRecipeInteractionAsync(UserRecipeInteraction interaction);
        Task<UserRecipeInteraction> GetUserRecipeInteractionAsync(Guid userId, Guid recipeId);
    }
}
