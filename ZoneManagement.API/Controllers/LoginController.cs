using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZoneManagement.Application.DTOs;
using ZoneManagement.Application.Interfaces;
using ZoneManagement.Application.Services;

namespace ZoneManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _service;
        private readonly ILogger<LoginController> _logger;

        public LoginController(ILoginService service, ILogger<LoginController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            try
            {
                var result = await _service.GetLogins(request);

                if (result == null)
                {
                    return NotFound();
                }

                return Ok(result);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Login request cancelled for user {UserLoginId}", request.UserLoginId);
                return BadRequest("Request cancelled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while processing login for user {UserLoginId}", request.UserLoginId);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}