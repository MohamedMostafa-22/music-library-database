using _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SongsController : ControllerBase
{
    private readonly musiclibraryContext _context;
    private readonly IMapper _mapper;

    public SongsController(musiclibraryContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<SongReadDto>> Create(SongCreateDto dto)
    {
        var entity = _mapper.Map<Song>(dto);
        _context.Songs.Add(entity);
        await _context.SaveChangesAsync();

        var readDto = _mapper.Map<SongReadDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.SongId }, readDto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SongReadDto>> GetById(int id)
    {
        var entity = await _context.Songs.FindAsync(id);
        if (entity is null)
            return NotFound();

        return _mapper.Map<SongReadDto>(entity);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SongReadDto>>> GetAll()
    {
        var entities = await _context.Songs.AsNoTracking().ToListAsync();
        var dtos = _mapper.Map<IEnumerable<SongReadDto>>(entities);
        return Ok(dtos);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SongUpdateDto dto)
    {
        var entity = await _context.Songs.FindAsync(id);
        if (entity is null)
            return NotFound();

        _mapper.Map(dto, entity);
        await _context.SaveChangesAsync();

        return Ok("Updated");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.Songs.FindAsync(id);
        if (entity is null)
            return NotFound();

        _context.Songs.Remove(entity);
        await _context.SaveChangesAsync();

        return Ok("Deleted");
    }
}