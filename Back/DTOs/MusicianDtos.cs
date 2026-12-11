using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;

public class MusicianReadDto
{
    public int MusicianId { get; set; }
    public string FullName { get; set; }
    public string PrimaryInstrument { get; set; }
}

public class MusicianCreateDto
{
    public string FullName { get; set; }
    public string PrimaryInstrument { get; set; }
}

public class MusicianUpdateDto
{
    public string FullName { get; set; }
    public string PrimaryInstrument { get; set; }
}