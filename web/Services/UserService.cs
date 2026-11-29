using FluentValidation;
using web.Models;
using web.Interfaces;
using web.Utilities;
using web.DTO;
using web.Enums;

namespace web.Services;

public class UserService(IUserRepository userRepository, IRequestValidationDispatcher validationDispatcher) {
	public async Task<ServiceResponse<UserResponse>> Login(UserAuthRequest req)
	{
		var validationRes = await validationDispatcher.ValidateAsync(req);

		if (!validationRes.IsValid)
			return new ServiceResponse<UserResponse> { Error = ErrorType.InvalidInput, Errors = [.. validationRes.Errors.Select(e => e.ErrorMessage)] };
		
		var res = await userRepository.GetUser(req.Name);
		if (res.Status == RepoStatus.NotFound) return new ServiceResponse<UserResponse> {Error = ErrorType.NotFound};

		var user = res.Data!;
		
		return Password.VerifyPassword(req.Password, user.HashedPassword) ? new ServiceResponse<UserResponse> {Data = new UserResponse(user.Id, user.Name, user.Role)} : new ServiceResponse<UserResponse> {Error = ErrorType.Unauthorized};
	}

	public async Task<ServiceResponse> Register(UserCreateRequest req)
	{
		var validationRes = await validationDispatcher.ValidateAsync(req);	
		
		if (!validationRes.IsValid)
			return new ServiceResponse
				{ Error = ErrorType.InvalidInput, Errors = [.. validationRes.Errors.Select(e => e.ErrorMessage)] };
		
		var newUser = new User(req.Name, Guid.NewGuid(), Password.HashPassword(req.Password), req.Role);
		var res = await userRepository.AddUser(newUser);

		return res.Status == RepoStatus.Success
			? new ServiceResponse()
			: new ServiceResponse { Error = ErrorType.Conflict };
	}

	public async Task<ServiceResponse> Delete(Guid id)
	{
		var res = await userRepository.DeleteUser(id);

		return res.Status == RepoStatus.Success
			? new ServiceResponse()
			: new ServiceResponse { Error = ErrorType.NotFound };
	}

	public async Task<ServiceResponse<IEnumerable<User>>> GetUsers() 
	{
		var res = await userRepository.GetAll();

		return res.Status == RepoStatus.Success
			? new ServiceResponse<IEnumerable<User>> { Data = res.Data }
			: new ServiceResponse<IEnumerable<User>> { Error = ErrorType.NotFound };
	}
}
