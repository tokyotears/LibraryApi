using web.Models;
using web.DTO;

namespace web.Interfaces;

public interface ILibRepository {
	Task<RepoResponse<List<Library>>> GetLibraries();
	Task<RepoResponse<List<Library>>> GetMyLibraries(Guid libId, string? libName);
	Task<RepoResponse<Library>> GetLibrary(Guid userId, Guid libId);
	Task<RepoResponse> AddLibrary(Guid userId, string name, string? desc);
	Task<RepoResponse> DeleteLibrary(Guid userId, Guid libId);
	Task<RepoResponse> UpdateLibrary(Guid userId, Guid libId, string? name, string? desc);
}
