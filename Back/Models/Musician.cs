#nullable disable
namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models
{
    public class Musician
    {
        public int MusicianId { get; set; }
        public string FullName { get; set; }
        public string PrimaryInstrument { get; set; }

        public ICollection<Songs_Musicians> Songs_Musicians { get; set; } = new List<Songs_Musicians>();
    }
}