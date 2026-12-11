using _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlbumsController : ControllerBase
{
    private readonly musiclibraryContext _context;
    private readonly IMapper _mapper;

    public AlbumsController(musiclibraryContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<AlbumReadDto>> Create(AlbumCreateDto dto)
    {
        var entity = _mapper.Map<Album>(dto);
        _context.Albums.Add(entity);
        await _context.SaveChangesAsync();

        var readDto = _mapper.Map<AlbumReadDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.AlbumId }, readDto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlbumReadDto>> GetById(int id)
    {
        var entity = await _context.Albums.FindAsync(id);
        if (entity is null)
            return NotFound();

        return _mapper.Map<AlbumReadDto>(entity);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlbumReadDto>>> GetAll()
    {
        var entities = await _context.Albums.AsNoTracking().ToListAsync();
        var dtos = _mapper.Map<IEnumerable<AlbumReadDto>>(entities);
        return Ok(dtos);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AlbumUpdateDto dto)
    {
        var entity = await _context.Albums.FindAsync(id);
        if (entity is null)
            return NotFound();

        _mapper.Map(dto,entity);

        await _context.SaveChangesAsync();

        return Ok("Updated");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.Albums.FindAsync(id);
        if (entity is null)
            return NotFound();

        _context.Albums.Remove(entity);
        await _context.SaveChangesAsync();

        return Ok("Deleted");
    }
}