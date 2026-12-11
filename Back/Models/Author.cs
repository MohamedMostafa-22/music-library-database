#nullable disable
namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }
        public string Origin { get; set; }

        public ICollection<Songs_Authors> Songs_Authors { get; set; } = new List<Songs_Authors>();
        public ICollection<Album> Albums { get; set; } = new List<Album>();
    }
}