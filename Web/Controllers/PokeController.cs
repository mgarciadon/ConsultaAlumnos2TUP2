using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Route("api/Poke")]
    [ApiController]
    public class PokeController : Controller
    {
        private readonly PokeService _pokeService;
        public PokeController(PokeService pokeService)
        {
            _pokeService = pokeService;
        }

        [HttpGet("/{name}")]
        public ActionResult<string> GetPokemonData([FromRoute] string name)
        {
            return Ok(_pokeService.GetPokemonDataAsync(name).Result);
        }
    }
}
