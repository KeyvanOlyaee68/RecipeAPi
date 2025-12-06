using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecipApi.Application.CQRS;
using RecipApi.Application.CQRS.Command;
using RecipApi.Application.CQRS.Query;
using RecipApi.Core.Models;

namespace RecipApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeApiController : ControllerBase
    {
        private readonly SimpleMediator _mediator;
        private readonly UpdateUserPreferencesHandler _updateHandler;
        private readonly GetPersonalizedRecipeHandler _personalizedHandler;
        public RecipeApiController(SimpleMediator mediator, UpdateUserPreferencesHandler updateHandler,
        GetPersonalizedRecipeHandler personalizedHandler)
        {
            _mediator = mediator;
            _updateHandler = updateHandler;
            _personalizedHandler = personalizedHandler;
        }
        // -----------------------------------------
        [HttpGet("{userId:guid}")]
        public async Task<IActionResult> GetPersonalizedRecipes(Guid userId)
        {
            var query = new GetPersonalizedRecipeQuery(userId);

            try
            {
                var result = await _personalizedHandler.HandleAsync(query);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }
        }


        [HttpPut("preferences/{userId:guid}")]
        public async Task<IActionResult> UpdatePreferences(
               Guid userId,
                 [FromBody] User dto)
        {
            var command = new UpdateUserPreferencesCommand(
                userId,
                dto.DietaryPreference,
                dto.HealthGoal
            );

            try
            {
                await _updateHandler.HandleAsync(command);
                return Ok(new { message = "User preferences updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
