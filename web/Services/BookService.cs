using web.DTO;
using web.Enums;
using web.Interfaces;
using web.Models;

namespace web.Services;

public class BookService(IBookRepository bookRepository, IRequestValidationDispatcher validationDispatcher)
{
    public async Task<ServiceResponse<IEnumerable<Book>>> GetBooks(Guid userId, Guid libId, string? bookQuery)
    {
        var res = await bookRepository.GetBooks(userId, libId, bookQuery);

        return res.Status == RepoStatus.NotFound
            ? new ServiceResponse<IEnumerable<Book>> { Error = ErrorType.NotFound }
            : new ServiceResponse<IEnumerable<Book>> { Data = res.Data };
    }

    public async Task<ServiceResponse<Book>> GetBook(Guid userId, Guid libId, Guid bookId)
    {
        var res = await bookRepository.GetBook(userId, libId, bookId);

        return res.Status == RepoStatus.Success ? new ServiceResponse<Book> { Data = res.Data } : new ServiceResponse<Book> { Error = ErrorType.NotFound };
    }
    
    public async Task<ServiceResponse> AddBook(Guid userId, Guid libId, BookCreateRequest req)
    {
        var validationRes = await validationDispatcher.ValidateAsync(req);

        if (!validationRes.IsValid)
            return new ServiceResponse { Error = ErrorType.InvalidInput, Errors = [.. validationRes.Errors.Select(e => e.ErrorMessage)] };

        var res = await bookRepository.AddBook(userId, libId, req);
        
        return res == RepoStatus.Success ? new ServiceResponse() : new ServiceResponse { Error = ErrorType.NotFound }; 
    }
    
    public async Task<ServiceResponse> DeleteBook(Guid userId, Guid libId, Guid bookId)
    {
        var res = await bookRepository.DeleteBook(userId, libId, bookId);
        
        return res == RepoStatus.Success ? new ServiceResponse() : new ServiceResponse { Error = ErrorType.NotFound }; 
    }

    public async Task<ServiceResponse> UpdateBook(Guid userId, Guid libId, Guid bookId, BookUpdateRequest req)
    {
        var validationRes = await validationDispatcher.ValidateAsync(req);

        if (!validationRes.IsValid)
            return new ServiceResponse { Error = ErrorType.InvalidInput, Errors = [.. validationRes.Errors.Select(e => e.ErrorMessage)] };

        var res = await bookRepository.UpdateBook(userId, libId, bookId, req);

        return res == RepoStatus.Success ? new ServiceResponse() : new ServiceResponse { Error = ErrorType.NotFound };
    }
}