using web.Enums;

namespace web.DTO;

public class ServiceResponse {
	public bool IsSuccess => Error is null;
	public ErrorType? Error { get; init; }
	public List<string> Errors { get; init; } = [];
}

public class ServiceResponse<T> : ServiceResponse
{
	public T? Data { get; init; }
}
