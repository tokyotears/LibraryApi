using System.Globalization;
using Microsoft.Data.Sqlite;
using web.Models;
using web.Interfaces;
using web.DTO;
using web.Enums;

namespace web.Repositories;

public class LibRepository(IConfiguration config) : ILibRepository
{
	private readonly string _cs = config.GetConnectionString("DefaultConnection")!;

	public async Task<RepoResponse<List<Library>>> GetLibraries()
	{
		var libs = new List<Library>();
		
		await using var conn = new SqliteConnection(_cs);
		await conn.OpenAsync();

		await using var cmd = conn.CreateCommand();
		cmd.CommandText = "SELECT Id, UserId, Name, Desc, CreatedAt FROM Libraries";

		await using var reader = await cmd.ExecuteReaderAsync();

		while (await reader.ReadAsync())
		{
			var lib = new Library(Guid.Parse(reader.GetString(0)), Guid.Parse(reader.GetString(1)), reader.GetString(2), reader.GetString(3), DateTime.Parse(reader.GetString(4)));
			libs.Add(lib);
		}

		return libs.Count == 0
			? new RepoResponse<List<Library>> { Status = RepoStatus.NotFound }
			: new RepoResponse<List<Library>> { Status = RepoStatus.Success, Data = libs };
	}

	public async Task<RepoResponse<List<Library>>> GetMyLibraries(Guid userId, string? libName)
	{
		var libs = new List<Library>(); 
		
		await using var conn = new SqliteConnection(_cs);
		await conn.OpenAsync();

		await using var cmd = conn.CreateCommand();
		if (libName is null)
		{
			cmd.CommandText = "SELECT Id, UserId, Name, Desc, CreatedAt FROM Libraries WHERE UserId = $id";	
		}
		else
		{
			cmd.CommandText = "SELECT Id, UserId, Name, Desc, CreatedAt FROM Libraries WHERE UserId = $id AND Name = $name";
			cmd.Parameters.AddWithValue("$name", libName);
		}
		cmd.Parameters.AddWithValue("$id", userId.ToString());

		await using var reader = await cmd.ExecuteReaderAsync();

		while (await reader.ReadAsync())
		{
			var lib = new Library(Guid.Parse(reader.GetString(0)), Guid.Parse(reader.GetString(1)), reader.GetString(2), reader.GetString(3),
				DateTime.Parse(reader.GetString(4)));
			libs.Add(lib);
		}

		return libs.Count == 0 ? new RepoResponse<List<Library>> {Status = RepoStatus.NotFound} : new RepoResponse<List<Library>> {Status = RepoStatus.Success, Data = libs};
	}

	public async Task<RepoResponse<Library>> GetLibrary(Guid userId, Guid libId)
	{
		await using var conn = new SqliteConnection(_cs);
		await conn.OpenAsync();

		await using var cmd = conn.CreateCommand();
		cmd.CommandText = "SELECT Id, UserId, Name, Desc, CreatedAt FROM Libraries WHERE UserId = $userId AND Id = $id LIMIT 1";
		cmd.Parameters.AddWithValue("$userId", userId.ToString());
		cmd.Parameters.AddWithValue("$id", libId.ToString());

		await using var reader = await cmd.ExecuteReaderAsync();
		if (!await reader.ReadAsync()) return new RepoResponse<Library> {Status = RepoStatus.NotFound};

		var library = new Library(Guid.Parse(reader.GetString(0)), Guid.Parse(reader.GetString(1)), reader.GetString(2),
			reader.GetString(3), DateTime.Parse(reader.GetString(4)));
		return new RepoResponse<Library> { Status = RepoStatus.Success, Data = library };
	}

	public async Task<RepoResponse> AddLibrary(Guid userId, string name, string? desc)
	{
		await using var conn = new SqliteConnection(_cs);
		await conn.OpenAsync();

		await using var cmd = conn.CreateCommand();
		cmd.CommandText =
			"INSERT INTO Libraries(Id, UserId, Name, Desc, CreatedAt) VALUES ($id, $userId, $name, $desc, $createdAt)";
		cmd.Parameters.AddWithValue("$id", Guid.NewGuid().ToString());
		cmd.Parameters.AddWithValue("$userId", userId.ToString());
		cmd.Parameters.AddWithValue("$name", name);
		cmd.Parameters.AddWithValue("$desc", desc);
		cmd.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));

		await cmd.ExecuteNonQueryAsync();
		return new RepoResponse { Status = RepoStatus.Success };
	}

	public async Task<RepoResponse> DeleteLibrary(Guid userId, Guid libId)
	{
		await using var conn = new SqliteConnection(_cs);
		await conn.OpenAsync();

		await using var cmd = conn.CreateCommand();
		cmd.CommandText = "DELETE FROM Libraries WHERE Id = $libId AND UserId = $userId";
		cmd.Parameters.AddWithValue("$userId", userId.ToString());
		cmd.Parameters.AddWithValue("$libId", libId.ToString());

		var affected = await cmd.ExecuteNonQueryAsync();
		return affected > 0 ? new RepoResponse {Status = RepoStatus.Success} : new RepoResponse {Status = RepoStatus.NotFound};
	}

	public async Task<RepoResponse> UpdateLibrary(Guid userId, Guid libId, string? name, string? desc)
	{
		await using var conn = new SqliteConnection(_cs);
		await conn.OpenAsync();

		await using var cmd = conn.CreateCommand();

		var updates = new List<string>();
		if (name is not null) updates.Add("Name = $name");
		if (desc is not null) updates.Add("Desc = $desc");
		
		cmd.CommandText = $"UPDATE Libraries SET {string.Join(", ", updates)} WHERE Id = $libId AND UserId = $userId";
		cmd.Parameters.AddWithValue("$userId", userId.ToString());
		cmd.Parameters.AddWithValue("$libId", libId.ToString());
		if (name is not null) cmd.Parameters.AddWithValue("$name", name);
		if (desc is not null) cmd.Parameters.AddWithValue("$desc", desc);

		var affected = await cmd.ExecuteNonQueryAsync();

		return affected > 0 ? new RepoResponse {Status = RepoStatus.Success} : new RepoResponse {Status = RepoStatus.NotFound};
	}
}
