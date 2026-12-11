using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models.Configurations
{
    public class AlbumCOnfigurations : IEntityTypeConfiguration<Album>
    {
        public void Configure(EntityTypeBuilder<Album> builder)
        {
            builder.HasOne(a => a.Author)
                   .WithMany(b => b.Albums)
                   .HasForeignKey(a => a.AuthorId)
                   .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
