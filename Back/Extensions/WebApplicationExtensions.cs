using System.Text.Json;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Extensions;

public static class WebApplicationExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<musiclibraryContext>();

        // Apply any pending migrations
        if ((await context.Database.GetPendingMigrationsAsync()).Any())
            await context.Database.MigrateAsync();
        // Seed data only if tables are empty
        if (!context.Authors.Any())
        {
            var authors = LoadSeedData<Author>(services, Path.Combine("SeedData", "Authors.json"));
            if (authors.Count > 0)
                context.Authors.AddRange(authors);
        }

        if (!context.Musicians.Any())
        {
            var musicians = LoadSeedData<Musician>(services, Path.Combine("SeedData", "Musicians.json"));
            if (musicians.Count > 0)
                context.Musicians.AddRange(musicians);
        }

        if (!context.Albums.Any())
        {
            var albums = LoadSeedData<Album>(services, Path.Combine("SeedData", "Albums.json"));
            if (albums.Count > 0)
                context.Albums.AddRange(albums);
        }

        if (!context.Songs.Any())
        {
            var songs = LoadSeedData<Song>(services, Path.Combine("SeedData", "Songs.json"));
            if (songs.Count > 0)
                context.Songs.AddRange(songs);
        }

        if (!context.playlists.Any())
        {
            var playlists = LoadSeedData<Playlist>(services, Path.Combine("SeedData", "Playlists.json"));
            if (playlists.Count > 0)
                context.playlists.AddRange(playlists);
        }

        if (!context.Songs_Authors.Any())
        {
            var songAuthors = LoadSeedData<Songs_Authors>(services, Path.Combine("SeedData", "Songs_Authors.json"));
            if (songAuthors.Count > 0)
                context.Songs_Authors.AddRange(songAuthors);
        }

        if (!context.Songs_Musicians.Any())
        {
            var songMusicians = LoadSeedData<Songs_Musicians>(services, Path.Combine("SeedData", "Songs_Musicians.json"));
            if (songMusicians.Count > 0)
                context.Songs_Musicians.AddRange(songMusicians);
        }

        if (!context.Songs_Playlists.Any())
        {
            var songPlaylists = LoadSeedData<Songs_Playlists>(services, Path.Combine("SeedData", "Songs_Playlists.json"));
            if (songPlaylists.Count > 0)
                context.Songs_Playlists.AddRange(songPlaylists);
        }

        await context.SaveChangesAsync();
    }

    private static IReadOnlyList<T> LoadSeedData<T>(IServiceProvider services, string relativePath)
    {
        var env = services.GetRequiredService<IHostEnvironment>();
        var fullPath = Path.Combine(env.ContentRootPath, relativePath);

        if (!File.Exists(fullPath))
        {
            return Array.Empty<T>();
        }

        var json = File.ReadAllText(fullPath);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var data = JsonSerializer.Deserialize<List<T>>(json, options);
        return data ?? new List<T>();
    }
}