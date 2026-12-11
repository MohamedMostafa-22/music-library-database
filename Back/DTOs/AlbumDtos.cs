using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;

public class AlbumReadDto
{
    public int AlbumId { get; set; }
    public string Title { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int AuthorId { get; set; }
}

public class AlbumCreateDto
{
    public string Title { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int AuthorId { get; set; }
}

public class AlbumUpdateDto
{
    public string Title { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int AuthorId { get; set; }
}