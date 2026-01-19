using LibraryManagement.Models;

namespace LibraryManagement.Repositories;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync(string? search = null, int? pageNumber = null, int? pageSize = null);
    Task<Book?> GetByIdAsync(int id);
    Task<Book> CreateAsync(Book book);
    Task<Book?> UpdateAsync(int id, Book book);
    Task<bool> DeleteAsync(int id);
    Task<int> GetTotalCountAsync(string? search = null);
}
