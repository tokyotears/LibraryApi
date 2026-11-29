using Microsoft.AspNetCore.Http.HttpResults;
using web.DTO;
using web.Enums;
using Microsoft.AspNetCore.Mvc;

namespace web.Utilities;

public static class MapServiceResults {
	public static IActionResult ToResult(ServiceResponse response) {
		return response.Error switch {
			ErrorType.InvalidInput => new BadRequestObjectResult(new {errors = response.Errors}),
			ErrorType.Forbidden => new ForbidResult(),
			ErrorType.Conflict => new ConflictResult(),
			ErrorType.NotFound => new NotFoundResult(),
			ErrorType.Unauthorized => new UnauthorizedResult(),
			_ => new ObjectResult("Internal server error") {StatusCode = 500}
		};
	}
}
