using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;

public class PlaylistReadDto
{
    public int PlaylistId { get; set; }
    public string Name { get; set; }
}

public class PlaylistCreateDto
{
    public string Name { get; set; }
}

public class PlaylistUpdateDto
{
    public string Name { get; set; }
}