using RecipApi.Core.Models;

namespace RecipApi.Application.Interfaces
{
    public interface IRecommendationService
    {
        Task<IEnumerable<Recipe>> GetPersonalizedAsync(User user, IEnumerable<Recipe> allRecipes);
    }
}
