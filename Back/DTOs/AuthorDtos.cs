using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;

public class AuthorReadDto
{
    public int AuthorId { get; set; }
    public string Name { get; set; }
    public string Origin { get; set; }
}

public class AuthorCreateDto
{
    public string Name { get; set; }
    public string Origin { get; set; }
}

public class AuthorUpdateDto
{
    public string Name { get; set; }
    public string Origin { get; set; }
}