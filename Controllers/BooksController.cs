using LibraryManagement.DTOs;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// Get all books with optional search and pagination
    /// </summary>
    /// <param name="search">Search term to filter by title or author</param>
    /// <param name="pageNumber">Page number for pagination (starts at 1)</param>
    /// <param name="pageSize">Number of items per page</param>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<BookDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllBooks([FromQuery] string? search, [FromQuery] int? pageNumber, [FromQuery] int? pageSize)
    {
        var result = await _bookService.GetAllBooksAsync(search, pageNumber, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific book by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBookById(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);

        if (book == null)
        {
            return NotFound(new { Message = $"Book with ID {id} not found" });
        }

        return Ok(book);
    }

    /// <summary>
    /// Add a new book
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBook([FromBody] CreateBookDto createBookDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var createdBook = await _bookService.CreateBookAsync(createBookDto);
        return CreatedAtAction(nameof(GetBookById), new { id = createdBook.Id }, createdBook);
    }

    /// <summary>
    /// Update an existing book
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDto updateBookDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updatedBook = await _bookService.UpdateBookAsync(id, updateBookDto);

        if (updatedBook == null)
        {
            return NotFound(new { Message = $"Book with ID {id} not found" });
        }

        return Ok(updatedBook);
    }

    /// <summary>
    /// Delete a book by ID
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var result = await _bookService.DeleteBookAsync(id);

        if (!result)
        {
            return NotFound(new { Message = $"Book with ID {id} not found" });
        }

        return NoContent();
    }
}
