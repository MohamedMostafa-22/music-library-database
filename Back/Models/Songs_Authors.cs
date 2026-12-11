namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models
{
    public class Songs_Authors
    {
        public int SongId { get; set; }
        public int AuthorId { get; set; }

        // Navigation properties are set by EF based on foreign keys; avoid creating new tracked instances.
        public Song Song { get; set; } = null!;
        public Author Author { get; set; } = null!;
    }
}
