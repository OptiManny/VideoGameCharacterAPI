using VideoGameCharacterAPI.Dtos;

namespace VideoGameCharacterAPI.Service;

public interface IVideoGameCharacter
{
    Task<IEnumerable<VideoGameResponse>> GetAll();
    Task<VideoGameResponse?> GetById(int id);
    Task<VideoGameResponse> Create(VideoGameRequest videoGameRequest);
    Task<bool> Update(int id, VideoGameRequest videoGameRequest);
    Task<bool> Delete(int id);
}