using _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MusiciansController : ControllerBase
{
    private readonly musiclibraryContext _context;
    private readonly IMapper _mapper;

    public MusiciansController(musiclibraryContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<MusicianReadDto>> Create(MusicianCreateDto dto)
    {
        var entity = _mapper.Map<Musician>(dto);
        _context.Musicians.Add(entity);
        await _context.SaveChangesAsync();

        var readDto = _mapper.Map<MusicianReadDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.MusicianId }, readDto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MusicianReadDto>> GetById(int id)
    {
        var entity = await _context.Musicians.FindAsync(id);
        if (entity is null)
            return NotFound();

        return _mapper.Map<MusicianReadDto>(entity);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MusicianReadDto>>> GetAll()
    {
        var entities = await _context.Musicians.AsNoTracking().ToListAsync();
        var dtos = _mapper.Map<IEnumerable<MusicianReadDto>>(entities);
        return Ok(dtos);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MusicianUpdateDto dto)
    {
        var entity = await _context.Musicians.FindAsync(id);
        if (entity is null)
            return NotFound();

        _mapper.Map(dto, entity);
        await _context.SaveChangesAsync();

        return Ok("Updated");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.Musicians.FindAsync(id);
        if (entity is null)
            return NotFound();

        _context.Musicians.Remove(entity);
        await _context.SaveChangesAsync();

        return Ok("Deleted");
    }
}