using LibraryManagement.DTOs;

namespace LibraryManagement.Services;

public interface IBookService
{
    Task<PaginatedResponse<BookDto>> GetAllBooksAsync(string? search = null, int? pageNumber = null, int? pageSize = null);
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<BookDto> CreateBookAsync(CreateBookDto createBookDto);
    Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto);
    Task<bool> DeleteBookAsync(int id);
}
