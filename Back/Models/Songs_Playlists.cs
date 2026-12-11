namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models
{
    public class Songs_Playlists
    {
        public int SongId { get; set; }
        public int PlaylistId { get; set; }

        // Navigation properties are set by EF based on foreign keys; avoid creating new tracked instances.
        public Song Song { get; set; } = null!;
        public Playlist Playlist { get; set; } = null!;
    }
}
