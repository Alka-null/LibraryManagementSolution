using LibraryManagement.DTOs;
using LibraryManagement.Models;
using LibraryManagement.Repositories;

namespace LibraryManagement.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    /// <summary>
    /// Retrieves all books with optional search and pagination support
    /// </summary>
    public async Task<PaginatedResponse<BookDto>> GetAllBooksAsync(string? search = null, int? pageNumber = null, int? pageSize = null)
    {
        var books = await _bookRepository.GetAllAsync(search, pageNumber, pageSize);
        var bookDtos = books.Select(MapToDto).ToList();

        // If pagination parameters are provided, calculate pagination metadata
        if (pageNumber.HasValue && pageSize.HasValue)
        {
            var totalRecords = await _bookRepository.GetTotalCountAsync(search);
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize.Value);

            return new PaginatedResponse<BookDto>
            {
                Data = bookDtos,
                PageNumber = pageNumber.Value,
                PageSize = pageSize.Value,
                TotalRecords = totalRecords,
                TotalPages = totalPages
            };
        }

        // Return all books without pagination metadata
        return new PaginatedResponse<BookDto>
        {
            Data = bookDtos,
            PageNumber = 1,
            PageSize = bookDtos.Count,
            TotalRecords = bookDtos.Count,
            TotalPages = 1
        };
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        return book != null ? MapToDto(book) : null;
    }

    public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
    {
        var book = new Book
        {
            Title = createBookDto.Title,
            Author = createBookDto.Author,
            ISBN = createBookDto.ISBN,
            PublishedDate = createBookDto.PublishedDate
        };

        var createdBook = await _bookRepository.CreateAsync(book);
        return MapToDto(createdBook);
    }

    public async Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto)
    {
        var book = new Book
        {
            Title = updateBookDto.Title,
            Author = updateBookDto.Author,
            ISBN = updateBookDto.ISBN,
            PublishedDate = updateBookDto.PublishedDate
        };

        var updatedBook = await _bookRepository.UpdateAsync(id, book);
        return updatedBook != null ? MapToDto(updatedBook) : null;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        return await _bookRepository.DeleteAsync(id);
    }

    /// <summary>
    /// Maps Book entity to BookDto for API response
    /// </summary>
    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            PublishedDate = book.PublishedDate
        };
    }
}
