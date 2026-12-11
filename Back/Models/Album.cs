#nullable disable
namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models
{
    public class Album
    {
        public int AlbumId { get; set; }
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int AuthorId { get; set; }

        public ICollection<Song> Songs { get; set; } = new List<Song>();
        public Author Author { get; set; }
    }
}