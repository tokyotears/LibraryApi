using Microsoft.Data.Sqlite;
using web.DTO;
using web.Interfaces;
using web.Models;
using web.Enums;

namespace web.Repositories;

public class BookRepository(IConfiguration config) : IBookRepository
{
    private readonly string _cs = config.GetConnectionString("DefaultConnection")!;

    public async Task<RepoResponse<Book>> GetBook(Guid userId, Guid libId, Guid bookId)
    {
        await using var conn = new SqliteConnection(_cs);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Author, Title, LibId FROM Books WHERE Id = $bookId AND LibId = $libId AND EXISTS (SELECT 1 FROM Libraries AS l WHERE l.Id = $libId AND l.UserId = $userId)";
        cmd.Parameters.AddWithValue("$userId", userId.ToString());
        cmd.Parameters.AddWithValue("$libId", libId.ToString()); 
        cmd.Parameters.AddWithValue("$bookId", bookId.ToString());

        await using var reader = await cmd.ExecuteReaderAsync();
        if (! await reader.ReadAsync()) return new RepoResponse<Book> {Status = RepoStatus.NotFound};

        var book = new Book(Guid.Parse(reader.GetString(0)), reader.GetString(1), reader.GetString(2),
            Guid.Parse(reader.GetString(3)));
        return new RepoResponse<Book> { Status = RepoStatus.Success, Data = book };
    }

    public async Task<RepoResponse<List<Book>>> GetBooks(Guid userId, Guid libId, string? bookQuery)
    {
        var books = new List<Book>();
        
        await using var conn = new SqliteConnection(_cs);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        if (bookQuery is not null)
        {
            cmd.CommandText =
                "SELECT b.Id, b.Author, b.Title, b.LibId FROM Libraries AS l LEFT JOIN Books AS b ON b.LibId = l.Id WHERE l.Id = $libId AND l.UserId = $userId AND (b.Author = $query OR b.Title = $query)";
            cmd.Parameters.AddWithValue("$query", bookQuery);
        } else
        {
            cmd.CommandText =
                "SELECT b.Id, b.Author, b.Title, b.LibId FROM Libraries AS l LEFT JOIN Books AS b ON b.LibId = l.Id WHERE l.Id = $libId AND l.UserId = $userId";
        }
        
        cmd.Parameters.AddWithValue("$userId", userId.ToString());
        cmd.Parameters.AddWithValue("$libId", libId.ToString()); 
        
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            if (await reader.IsDBNullAsync(0))
                return new RepoResponse<List<Book>> { Status = RepoStatus.Success, Data = books }; 
            
            var book = new Book(Guid.Parse(reader.GetString(0)), reader.GetString(1), reader.GetString(2),
                Guid.Parse(reader.GetString(3)));
            books.Add(book);
        }

        return books.Count == 0
            ? new RepoResponse<List<Book>> { Status = RepoStatus.NotFound }
            : new RepoResponse<List<Book>> { Status = RepoStatus.Success, Data = books };
    }
    
    public async Task<RepoStatus> AddBook(Guid userId, Guid libId, BookCreateRequest req) 
    {
        await using var conn = new SqliteConnection(_cs);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();

        cmd.CommandText = "INSERT INTO Books(Id, Author, Title, LibId) SELECT $id, $author, $title, $libId WHERE EXISTS (SELECT 1 FROM Libraries WHERE Id = $libId AND UserId = $userId)";
        cmd.Parameters.AddWithValue("$id", Guid.NewGuid().ToString());
        cmd.Parameters.AddWithValue("$author", req.Author);
        cmd.Parameters.AddWithValue("$title", req.Title);
        cmd.Parameters.AddWithValue("$userId", userId.ToString());
        cmd.Parameters.AddWithValue("$libId", libId.ToString());

        var affected = await cmd.ExecuteNonQueryAsync();

        return affected > 0 ? RepoStatus.Success : RepoStatus.NotFound;
    }

    public async Task<RepoStatus> UpdateBook(Guid userId, Guid libId, Guid bookId, BookUpdateRequest req)
    {
        await using var conn = new SqliteConnection(_cs);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();

        var updates = new List<string>();
        if (req.Author is not null) updates.Add("Author = $author"); 
        if (req.Title is not null) updates.Add("Title = $title");

        cmd.CommandText = $"UPDATE Books SET {string.Join(", ", updates)} WHERE Id = $bookId AND LibID = $libId AND EXISTS (SELECT 1 FROM Libraries WHERE Libraries.Id = $libId AND Libraries.UserId = $userId)";

        if (req.Author is not null) cmd.Parameters.AddWithValue("$author", req.Author);
        if (req.Title is not null) cmd.Parameters.AddWithValue("$title", req.Title);

        cmd.Parameters.AddWithValue("$userId", userId.ToString());
        cmd.Parameters.AddWithValue("$libId", libId.ToString());
        cmd.Parameters.AddWithValue("$bookId", bookId.ToString());

        var affected = await cmd.ExecuteNonQueryAsync();

        return affected == 0 ? RepoStatus.NotFound : RepoStatus.Success;
    }
    
    public async Task<RepoStatus> DeleteBook(Guid userId, Guid libId, Guid bookId) 
    {
        await using var conn = new SqliteConnection(_cs);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();

        cmd.CommandText =
            "DELETE FROM Books WHERE Id = $bookId AND LibId = $libId AND EXISTS (SELECT 1 FROM Libraries WHERE Libraries.Id = $libId AND Libraries.UserId = $userId) LIMIT 1";

        cmd.Parameters.AddWithValue("$userId", userId.ToString());
        cmd.Parameters.AddWithValue("$libId", libId.ToString());
        cmd.Parameters.AddWithValue("$bookId", bookId.ToString());

        var affected = await cmd.ExecuteNonQueryAsync();

        return affected == 0 ? RepoStatus.NotFound : RepoStatus.Success;
    }
}