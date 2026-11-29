using web.Enums;

namespace web.DTO;

public class RepoResponse 
{
    public RepoStatus Status { get; init; }
}

public class RepoResponse<T>  : RepoResponse 
{
    public T? Data { get; set; }
}