using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models.Configurations
{
    public class Songs_AuthorsConfigurations : IEntityTypeConfiguration<Songs_Authors>
    {
        public void Configure(EntityTypeBuilder<Songs_Authors> builder)
        {
            builder.HasOne(sa => sa.Song)
                   .WithMany(s => s.Songs_Authors)
                   .HasForeignKey(sa => sa.SongId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sa => sa.Author)
                     .WithMany(a => a.Songs_Authors)
                     .HasForeignKey(sa => sa.AuthorId)
                     .OnDelete(DeleteBehavior.Cascade);

            builder.HasKey(sa => new { sa.SongId, sa.AuthorId });
        }
    }
}
