using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VideoGameCharacterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGameCharacterController(Repositories.IVideoGameCharacter videoGameCharacter) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Model.Character>>> GetCharacters()
        {
            var characters = await videoGameCharacter.GetCharacters();
            return Ok(characters);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Model.Character>> GetCharacterById(int id)
        {
            var character = await videoGameCharacter.GetCharacterById(id);
            return Ok(character);
        }
    }
}
