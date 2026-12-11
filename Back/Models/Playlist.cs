namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models
{
    public class Playlist
    {
        public int PlaylistId { get; set; }
        public string Name { get; set; }
        public ICollection<Songs_Playlists> Songs_Playlists { get; set; } = new List<Songs_Playlists>();
    }
}