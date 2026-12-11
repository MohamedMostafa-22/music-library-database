using AutoMapper;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            // Author
            CreateMap<Author, AuthorReadDto>();
            CreateMap<AuthorCreateDto, Author>();
            CreateMap<AuthorUpdateDto, Author>();

            // Musician
            CreateMap<Musician, MusicianReadDto>();
            CreateMap<MusicianCreateDto, Musician>();
            CreateMap<MusicianUpdateDto, Musician>();

            // Album
            CreateMap<Album, AlbumReadDto>();
            CreateMap<AlbumCreateDto, Album>();
            CreateMap<AlbumUpdateDto, Album>();

            // Song
            CreateMap<Song, SongReadDto>();
            CreateMap<SongCreateDto, Song>();
            CreateMap<SongUpdateDto, Song>();

            // Playlist
            CreateMap<Playlist, PlaylistReadDto>();
            CreateMap<PlaylistCreateDto, Playlist>();
            CreateMap<PlaylistUpdateDto, Playlist>();
        }
    }
}
