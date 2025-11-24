using Microsoft.AspNetCore.Mvc;
using VideoGameCharacterAPI.Dtos;
using VideoGameCharacterAPI.Model;
using VideoGameCharacterAPI.Service;

namespace VideoGameCharacterAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class VideogamecharacterController(IVideoGameCharacter service) : Controller
{
   [HttpGet]
   public async Task<ActionResult<IEnumerable<VideoGameResponse>>> GetAll()=> 
    Ok(await service.GetAll());

   [HttpGet("{id}")]
   public async Task<ActionResult<VideoGameResponse?>> GetById(int id)
   {
       var character = await service.GetById(id);
       return character != null ? Ok(character) : NotFound("character with the given id was not found");
   }

   [HttpPost]
   public async Task<ActionResult<VideoGameResponse>> Create(VideoGameRequest videoGameRequest)
   {
       var characterCreated = await service.Create(videoGameRequest);
       return CreatedAtAction(nameof(GetById), new { id = characterCreated.Id }, characterCreated);
   }

   [HttpPut("{id}")]
   public async Task<ActionResult<bool>> Update(int id, VideoGameRequest videoGameRequest)
   {
       var updatedCharacter = await service.Update(id,videoGameRequest);
       return  updatedCharacter ? NoContent() : NotFound("character with the given id was not found");
   }

   [HttpDelete("{id}")]
   public async Task<ActionResult<bool>> Delete(int id)
   {
       var deletedCharacter = await service.Delete(id);
       return deletedCharacter ? NoContent() : NotFound("character with the given id was not found");
   }
    
}