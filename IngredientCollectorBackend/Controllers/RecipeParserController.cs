using IngredientCollectorBackend.Manager;
using IngredientCollectorBackend.Model;
using IngredientCollectorBackend.Parser;
using Microsoft.AspNetCore.Mvc;

namespace IngredientCollectorBackend.Controllers;

[ApiController]
[Route("[controller]")]
public class RecipeParserController(RecipeManager recipeManager) : ControllerBase {
    [HttpGet("supported-websites")]
    public IEnumerable<string> GetSupportedWebsites() => ParserRegistry.GetSupportedWebsites();

    [HttpPost("parsing-jobs")]
    public async Task<RecipeParsingResult> PostNewParsingJob([FromBody] ParsingJob job) =>
        await recipeManager.GetRecipeParsingResult(job);
}
