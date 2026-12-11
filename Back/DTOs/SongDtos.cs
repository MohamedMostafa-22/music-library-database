using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;

public class SongReadDto
{
    public int SongId { get; set; }
    public int Duration { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int AlbumId { get; set; }
}

public class SongCreateDto
{
    public int Duration { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int AlbumId { get; set; }
}

public class SongUpdateDto
{
    public int Duration { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int AlbumId { get; set; }
}