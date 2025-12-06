using RecipApi.Application.Interfaces;
using RecipApi.Core.Models;

namespace RecipApi.Application.CQRS.Query
{
    public class GetPersonalizedRecipeHandler : IQueryHandler<GetPersonalizedRecipeQuery, IEnumerable<Recipe>>
    {
        private readonly IRecipeRepository _recipeRepository;
        private readonly IUserRepository _userRepository;
        public GetPersonalizedRecipeHandler(IRecipeRepository recipeRepository, IUserRepository userRepository)
        {
            _recipeRepository = recipeRepository;
            _userRepository = userRepository;
        }
        public async Task<IEnumerable<Recipe>> HandleAsync(GetPersonalizedRecipeQuery query)
        {
            var user = await _userRepository.GetUserByIdAsync(query.UserId);
            if (user == null)
            {
                throw new ArgumentException("User not found");
            }
            var recommendedRecipes = await _recipeRepository.GetRecommendedRecipesAsync(user,10);
            return recommendedRecipes;
        }
    }
}
