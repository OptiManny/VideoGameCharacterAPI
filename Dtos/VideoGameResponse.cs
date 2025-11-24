namespace VideoGameCharacterAPI.Dtos;

public class VideoGameResponse
{
    public int Id { get; set; }
    public string? Name { get; set; } 
    public string? Description { get; set; }
    public DateTime DateCreated { get; set; }
}