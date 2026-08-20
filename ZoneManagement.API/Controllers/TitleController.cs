using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZoneManagement.Application.DTOs;
using ZoneManagement.Application.Interfaces;

namespace ZoneManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TitleController : ControllerBase
    {
        private readonly ITitleService _titleService;
        public TitleController(ITitleService titleService)
        {
            _titleService = titleService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(TitleResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTitle()
        {
            try
            {
                var result = await _titleService.GetTitle();

                if (result == null)
                {
                    return NotFound();
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching title.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}
