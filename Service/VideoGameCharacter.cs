using Microsoft.EntityFrameworkCore;
using VideoGameCharacterAPI.Data;
using VideoGameCharacterAPI.Dtos;
using VideoGameCharacterAPI.Model;

namespace VideoGameCharacterAPI.Service;

public class VideoGameCharacter(AppDbContext context) : IVideoGameCharacter
{
    public async Task<IEnumerable<VideoGameResponse>> GetAll() =>
        await context.Characters.AsNoTracking().Select(c => new VideoGameResponse
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            DateCreated = c.DateCreated
        }).ToListAsync();
  
    

    public async Task<VideoGameResponse?> GetById(int id)
    {
        var character = await context.Characters.Where(c => c.Id == id).AsNoTracking().
            Select( c => new VideoGameResponse
                {
                    
                    Name = c.Name,
                    Description = c.Description,
                    DateCreated = c.DateCreated
                }).FirstOrDefaultAsync();
        return character;
    }

    public async Task<VideoGameResponse> Create(VideoGameRequest videoGameRequest)
    {
        var newChracter = new Character()
        {
            Name = videoGameRequest.Name,
            Description = videoGameRequest.Description,
            DateCreated = videoGameRequest.DateCreated
        };
        await context.Characters.AddAsync(newChracter);
        await context.SaveChangesAsync();
        return new VideoGameResponse()
        {
            Name = newChracter.Name,
            Description = newChracter.Description,
            DateCreated = newChracter.DateCreated
        };
    }

    public async Task<bool> Update(int id, VideoGameRequest videoGameRequest)
    {
        var existingCharacter = await context.Characters.FindAsync(id);
        if (existingCharacter == null) return false;
        existingCharacter.Name = videoGameRequest.Name;
        existingCharacter.Description = videoGameRequest.Description;
        existingCharacter.DateCreated = videoGameRequest.DateCreated;
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var characterToDelete = await context.Characters.FindAsync(id);
        if (characterToDelete == null) return false;
        context.Characters.Remove(characterToDelete);
        await context.SaveChangesAsync();
        return true;
        
    }   
}