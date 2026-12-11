namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models
{
    public class Songs_Musicians
    {
        public int MusicianId { get; set; }
        public int SongId { get; set; }

        // Navigation properties are set by EF based on foreign keys; avoid creating new tracked instances.
        public Song Song { get; set; } = null!;
        public Musician Musician { get; set; } = null!;
    }
}
