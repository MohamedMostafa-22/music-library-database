using _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlaylistsController : ControllerBase
{
    private readonly musiclibraryContext _context;
    private readonly IMapper _mapper;

    public PlaylistsController(musiclibraryContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<PlaylistReadDto>> Create(PlaylistCreateDto dto)
    {
        var entity = _mapper.Map<Playlist>(dto);
        _context.playlists.Add(entity);
        await _context.SaveChangesAsync();

        var readDto = _mapper.Map<PlaylistReadDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.PlaylistId }, readDto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlaylistReadDto>> GetById(int id)
    {
        var entity = await _context.playlists.FindAsync(id);
        if (entity is null)
            return NotFound();

        return _mapper.Map<PlaylistReadDto>(entity);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlaylistReadDto>>> GetAll()
    {
        var entities = await _context.playlists.AsNoTracking().ToListAsync();
        var dtos = _mapper.Map<IEnumerable<PlaylistReadDto>>(entities);
        return Ok(dtos);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PlaylistUpdateDto dto)
    {
        var entity = await _context.playlists.FindAsync(id);
        if (entity is null)
            return NotFound();

        _mapper.Map(dto, entity);
        await _context.SaveChangesAsync();

        return Ok("Updated");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.playlists.FindAsync(id);
        if (entity is null)
            return NotFound();

        _context.playlists.Remove(entity);
        await _context.SaveChangesAsync();

        return Ok("Deleted");
    }
}