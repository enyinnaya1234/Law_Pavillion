using AutoMapper;
using AutoMapper.QueryableExtensions;
using LawPavillion.Api.Data;
using LawPavillion.Api.Dtos;
using LawPavillion.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LawPavillion.Api.Controllers;

[ApiController]
[Route("api/books")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public BooksController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1 || pageSize < 1)
        {
            return BadRequest("pageNumber and pageSize must be greater than zero.");
        }

        if (pageSize > 100)
        {
            pageSize = 100;
        }

        var query = _context.Books.AsNoTracking();

        // Optional search across title/author.
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(book =>
                book.Title.Contains(term) ||
                book.Author.Contains(term));
        }

        // Pagination metadata for clients.
        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var books = await query
            .OrderBy(book => book.Title)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<BookDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            pageNumber,
            pageSize,
            totalCount,
            totalPages,
            items = books
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await _context.Books.AsNoTracking()
            .Where(item => item.Id == id)
            .ProjectTo<BookDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(cancellationToken);

        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(BookCreateUpdateDto request, CancellationToken cancellationToken)
    {
        // Normalize input before persisting.
        var book = _mapper.Map<Book>(request);
        book.Title = book.Title.Trim();
        book.Author = book.Author.Trim();
        book.ISBN = book.ISBN.Trim();

        _context.Books.Add(book);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, _mapper.Map<BookDto>(book));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookDto>> Update(int id, BookCreateUpdateDto request, CancellationToken cancellationToken)
    {
        var book = await _context.Books.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (book is null)
        {
            return NotFound();
        }

        // Update persisted entity fields from the request.
        _mapper.Map(request, book);
        book.Title = book.Title.Trim();
        book.Author = book.Author.Trim();
        book.ISBN = book.ISBN.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(_mapper.Map<BookDto>(book));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var book = await _context.Books.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (book is null)
        {
            return NotFound();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}

