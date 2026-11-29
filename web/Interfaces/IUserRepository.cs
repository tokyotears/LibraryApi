using web.DTO;
using web.Models;

namespace web.Interfaces;

public interface IUserRepository {
	Task<RepoResponse<List<User>>> GetAll();
	Task<RepoResponse<User>> GetUser(string name);
	Task<RepoResponse> AddUser(User user);
	Task<RepoResponse> DeleteUser(Guid id);
}
