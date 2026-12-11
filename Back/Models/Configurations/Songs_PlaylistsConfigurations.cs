using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Models.Configurations
{
    public class Songs_PlaylistsConfigurations : IEntityTypeConfiguration<Songs_Playlists>
    {
        public void Configure(EntityTypeBuilder<Songs_Playlists> builder)
        {
            builder.HasOne(sp => sp.Song)
                   .WithMany(s => s.Songs_Playlist)
                   .HasForeignKey(sp => sp.SongId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sp => sp.Playlist)
                     .WithMany(p => p.Songs_Playlists)
                     .HasForeignKey(sp => sp.PlaylistId)
                     .OnDelete(DeleteBehavior.Cascade);

            builder.HasKey(sp => new { sp.SongId, sp.PlaylistId });
        }
    }
}
