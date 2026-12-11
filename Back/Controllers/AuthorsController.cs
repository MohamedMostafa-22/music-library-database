using _6OTU.DatabaseProject.MusicLiberary.APIs.Dtos;
using _6OTU.DatabaseProject.MusicLiberary.APIs.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _6OTU.DatabaseProject.MusicLiberary.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly musiclibraryContext _context;
    private readonly IMapper _mapper;

    public AuthorsController(musiclibraryContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<AuthorReadDto>> Create(AuthorCreateDto dto)
    {
        var entity = _mapper.Map<Author>(dto);
        _context.Authors.Add(entity);
        await _context.SaveChangesAsync();

        var readDto = _mapper.Map<AuthorReadDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.AuthorId }, readDto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorReadDto>> GetById(int id)
    {
        var entity = await _context.Authors.FindAsync(id);
        if (entity is null)
            return NotFound();

        return _mapper.Map<AuthorReadDto>(entity);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorReadDto>>> GetAll()
    {
        var entities = await _context.Authors.AsNoTracking().ToListAsync();
        var dtos = _mapper.Map<IEnumerable<AuthorReadDto>>(entities);
        return Ok(dtos);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorUpdateDto dto)
    {
        var entity = await _context.Authors.FindAsync(id);
        if (entity is null)
            return NotFound();

        _mapper.Map(dto, entity);
        await _context.SaveChangesAsync();

        return Ok("Updated");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.Authors.FindAsync(id);
        if (entity is null)
            return NotFound();

        _context.Authors.Remove(entity);
        await _context.SaveChangesAsync();

        return Ok("Deleted");
    }
}