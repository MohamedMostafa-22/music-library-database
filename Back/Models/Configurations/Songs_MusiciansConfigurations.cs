using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models.Configurations
{
    public class Songs_MusiciansConfigurations : IEntityTypeConfiguration<Songs_Musicians>
    {
        public void Configure(EntityTypeBuilder<Songs_Musicians> builder)
        {
            builder.HasOne(sm => sm.Song)
                   .WithMany(s => s.Songs_Musicians)
                   .HasForeignKey(sm => sm.SongId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sm => sm.Musician)
                     .WithMany(m => m.Songs_Musicians)
                     .HasForeignKey(sm => sm.MusicianId)
                     .OnDelete(DeleteBehavior.Cascade);

            builder.HasKey(sm => new { sm.SongId, sm.MusicianId }); 
        }
    }
}
