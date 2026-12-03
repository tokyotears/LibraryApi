using web.DTO;
using web.Enums;
using web.Models;

namespace web.Interfaces;

public interface IBookRepository
{
    Task<RepoResponse<Book>> GetBook(Guid userId, Guid libId, Guid bookId);
    Task<RepoResponse<List<Book>>> GetBooks(Guid userId, Guid libId, string? bookQuery);
    Task<RepoStatus> AddBook(Guid userId, Guid libId, BookCreateRequest req);
    Task<RepoStatus> UpdateBook(Guid userId, Guid libId, Guid bookId, BookUpdateRequest req);
    Task<RepoStatus> DeleteBook(Guid userId, Guid libId, Guid bookId); 
}