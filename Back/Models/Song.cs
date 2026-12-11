#nullable disable
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models
{
    public class Song
    {
        public int SongId { get; set; }
        public int Duration { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int AlbumId { get; set; }

        public Album Album { get; set; }
        public ICollection<Songs_Authors> Songs_Authors { get; set; } = new List<Songs_Authors>();
        public ICollection<Songs_Musicians> Songs_Musicians { get; set; } = new List<Songs_Musicians>();
        public ICollection<Songs_Playlists> Songs_Playlist { get; set; } = new List<Songs_Playlists>();
    }
}