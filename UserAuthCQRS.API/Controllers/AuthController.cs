using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using UserAuthCQRS.Application.Commands;
using UserAuthCQRS.Application.Models;
using UserAuthCQRS.Application.Queries;

namespace UserAuthCQRS.API.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] Signupcommand command)
        {
            var result = await _mediator.Send(command);
            if (result == "Email already exists")
                return BadRequest(ApiResponse.FailureResponse(result));
            return Ok(ApiResponse.SuccessResponse(result));
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginQuery query)
        {
            var result = await _mediator.Send(query);
            if (result is string message)
                return BadRequest(ApiResponse.FailureResponse(message));
            return Ok(ApiResponse.SuccessResponse("Login successful", result));
        }
        [Authorize]
        [HttpGet("joke")]
        public async Task<IActionResult> GetJoke()
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://v2.jokeapi.dev");
            var response = await client.GetStringAsync("/joke/Programming?type=single");
            var jokeData = System.Text.Json.JsonDocument.Parse(response);
            var joke = jokeData.RootElement.GetProperty("joke").GetString();
            return Ok(ApiResponse.SuccessResponse("Here is your joke", joke));
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("edituser/{id}")]
        public async Task<IActionResult> EditUser(int id, [FromBody] EditUserCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            if (result == null)
                return NotFound(ApiResponse.FailureResponse("User not Found"));
            return Ok(ApiResponse.SuccessResponse("User Updated Successfully", result));
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("deleteuser/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _mediator.Send(new DeleteUserCommand { Id = id });
            if (result == "User not found")
                return NotFound(ApiResponse.FailureResponse(result));
            return Ok(ApiResponse.SuccessResponse(result));
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("deactivate/{id}")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            var result = await _mediator.Send(new DeactivateUserCommand { Id = id });
            if (result == "User not found")
                return NotFound(ApiResponse.FailureResponse(result));
            return Ok(ApiResponse.SuccessResponse(result));
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("activate/{id}")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            var result = await _mediator.Send(new ActivateUserCommand { Id = id });
            if (result == "User not found")
                return NotFound(ApiResponse.FailureResponse(result));
            return Ok(ApiResponse.SuccessResponse(result));
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("bulkimport")]
        public async Task<IActionResult> BulkImport(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse.FailureResponse("Please upload a valid Excel file"));
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var command = new BulkImportCommand
            {
                FileContent = memoryStream.ToArray()
            };
            var result = await _mediator.Send(command);
            return Ok(ApiResponse.SuccessResponse("Bulk import completed", result));


        }

        [Authorize(Roles = "Admin")]
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
            {

             var result = await _mediator.Send(new GetDashboardQuery());
             return Ok (ApiResponse.SuccessResponse("Dashboard data retrieved", result));

            }




    }    
}