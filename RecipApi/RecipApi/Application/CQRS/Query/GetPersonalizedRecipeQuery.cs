using RecipApi.Core.Models;

namespace RecipApi.Application.CQRS.Query
{
    public class GetPersonalizedRecipeQuery : IQuery<IEnumerable<Recipe>>
    {
        public Guid UserId { get; }
        public GetPersonalizedRecipeQuery(Guid userId)
        {
            UserId = userId;
        }
    }
}
