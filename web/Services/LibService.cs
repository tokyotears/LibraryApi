using FluentValidation;
using web.Interfaces;
using web.Models;
using web.DTO;
using web.Enums;

namespace web.Services;

public class LibService(ILibRepository libRepository, IRequestValidationDispatcher validationDispatcher) {
	public async Task<ServiceResponse<Library>> GetLibrary(Guid userId, Guid libId) {
		var res = await libRepository.GetLibrary(userId, libId);
		return res.Status == RepoStatus.Success
			? new ServiceResponse<Library> { Data = res.Data }
			: new ServiceResponse<Library> { Error = ErrorType.NotFound };
	}

	public async Task<ServiceResponse<List<Library>>> GetMyLibraries(Guid userId, string? libName)
	{
		var res = await libRepository.GetMyLibraries(userId, libName);

		return res.Status == RepoStatus.Success
			? new ServiceResponse<List<Library>> { Data = res.Data }
			: new ServiceResponse<List<Library>> { Error = ErrorType.NotFound };
	}

	public async Task<ServiceResponse<IEnumerable<Library>>> GetAll() 
	{
		var res = await libRepository.GetLibraries();

		return res.Status == RepoStatus.Success
			? new ServiceResponse<IEnumerable<Library>> { Data = res.Data }
			: new ServiceResponse<IEnumerable<Library>> { Error = ErrorType.NotFound };
	}

	public async Task<ServiceResponse> AddLibrary(Guid userId, LibCreateRequest req)
	{
		var validationRes = await validationDispatcher.ValidateAsync(req);

		if (!validationRes.IsValid)
			return new ServiceResponse { Error = ErrorType.InvalidInput, Errors = [.. validationRes.Errors.Select(e => e.ErrorMessage)] };
		
		await libRepository.AddLibrary(userId, req.Name, req.Desc);
		return new ServiceResponse();
	}

	public async Task<ServiceResponse> UpdateLibrary(Guid libId, Guid userId, LibUpdateRequest req)
	{
		var validationRes = await validationDispatcher.ValidateAsync(req);

		if (!validationRes.IsValid)
			return new ServiceResponse { Error = ErrorType.InvalidInput, Errors = [.. validationRes.Errors.Select(e => e.ErrorMessage)] };

		var res = await libRepository.UpdateLibrary(userId, libId, req.Name, req.Desc);

		return res.Status == RepoStatus.Success
			? new ServiceResponse()
			: new ServiceResponse { Error = ErrorType.NotFound };
	}

	public async Task<ServiceResponse> DeleteLibrary(Guid libId, Guid userId)
	{
		var res = await libRepository.DeleteLibrary(userId, libId);

		return res.Status == RepoStatus.Success
			? new ServiceResponse()
			: new ServiceResponse { Error = ErrorType.NotFound };
	}
}
