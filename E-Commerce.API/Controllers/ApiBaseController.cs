using E_Commerce.Application.Common;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiBaseController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {

            if (result.IsSuccess)
                return new OkObjectResult(result.data);
            else
                return ToProblem(result.Errors);


        }

        //fe 7alet lw msh hy return data 
        public static ActionResult ToActionResult(Result result)
        {
            if (result.IsSuccess)
                return new OkResult();
            else
                return ToProblem(result.Errors);
        }
        protected string GetEmailFromToken()
        {
            return User.FindFirstValue(ClaimTypes.Email)?? throw new UnauthorizedAccessException("No Email Claim Found");
        }

        //object result bdal action 34an na ha return 7aga w7da na 3arefha
        protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var problem = new ProblemDetails
            {
                Status = errors[0].ErrorType switch
                {
                    ErrorType.Validation => StatusCodes.Status400BadRequest,
                    ErrorType.NotFound => StatusCodes.Status404NotFound,
                    ErrorType.Conflict => StatusCodes.Status409Conflict,
                    ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                    ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                    _ => StatusCodes.Status500InternalServerError
                },
                Title = errors[0].Code,
                Detail = errors[0].Description,
                Extensions = { ["errors"] = errors }
            };
            return new ObjectResult(problem)
            {
                StatusCode = problem.Status
            };
        }
       
    }

}
