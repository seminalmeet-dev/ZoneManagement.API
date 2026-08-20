using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.IO;
using ZoneManagement.Application.DTOs;
using ZoneManagement.Application.Interfaces;

namespace ZoneManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoneController : ControllerBase
    {
            private readonly IZoneService _service;
            private readonly ILogger<ZoneController> _logger;

            public ZoneController(IZoneService service, ILogger<ZoneController> logger)
            {
                _service = service;
                _logger = logger;
            }

            // GET

                        [HttpGet("{cityId}")]
                        [ProducesResponseType(typeof(List<ZoneResponseDto>), StatusCodes.Status200OK)]
                        [ProducesResponseType(StatusCodes.Status400BadRequest)]
                        [ProducesResponseType(StatusCodes.Status404NotFound)]
                        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
                        public async Task<IActionResult> GetZones(int cityId)
                        {
                            if (cityId <= 0)
                            {
                                return BadRequest("cityId must be a positive integer.");
                            }

                            try
                            {
                                var result = await _service.GetZonesAsync(cityId);

                                // preserve existing behavior: return NotFound when null, but return Ok(empty) if service returns empty list
                                if (result == null)
                                {
                                    return NotFound();
                                }

                                return Ok(result);
                            }
                            catch (OperationCanceledException)
                            {
                                _logger.LogWarning("Request cancelled while retrieving zones for cityId {CityId}", cityId);
                                return BadRequest("Request cancelled.");
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error while retrieving zones for cityId {CityId}", cityId);
                                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
                            }
                        }

            // GET BY ID

            [HttpGet("details/{zoneId}")]
            public async Task<IActionResult> GetZone(int zoneId)
            {
                var result =
                    await _service.GetZoneByIdAsync(zoneId);

                if (result == null)
                    return NotFound();

                return Ok(result);
            }

            // INSERT

            [HttpPost]
            public async Task<IActionResult> Insert(ZoneInsertDto dto)
            {
                var result =
                    await _service.InsertZoneAsync(dto);

                return Ok(result);
            }

            // UPDATE

            [HttpPut]
            public async Task<IActionResult> Update(ZoneUpdateDto dto)
            {
                var result =
                    await _service.UpdateZoneAsync(dto);

                return Ok(result);
            }

            // DELETE

            [HttpDelete("{zoneId}")]
            public async Task<IActionResult> Delete(int zoneId)
            {
                var result =
                    await _service.DeleteZoneAsync(zoneId);

                return Ok(result);
            }

            // EXISTS

            [HttpGet("exists/{zoneId}")]
            public async Task<IActionResult> ZoneExists(int zoneId)
            {
                if (zoneId <= 0)
                    return BadRequest("zoneId must be a positive integer.");

                var result = await _service.ZoneExistsAsync(zoneId);

                return Ok(result);
            }


        private void SaveErrorToFile(Exception ex)
        {
            try
            {
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "ErrorLogs");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, $"Error_{DateTime.Now:yyyyMMdd}.txt");

                string errorMessage =
                    "--------------------------------------------------" + Environment.NewLine +
                    "Date : " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + Environment.NewLine +
                    "Message : " + ex.Message + Environment.NewLine +
                    "Source : " + ex.Source + Environment.NewLine +
                    "StackTrace : " + ex.StackTrace + Environment.NewLine;

                if (ex.InnerException != null)
                {
                    errorMessage += "Inner Exception : " + ex.InnerException.Message + Environment.NewLine;
                }

                errorMessage += "--------------------------------------------------" + Environment.NewLine + Environment.NewLine;

                System.IO.File.AppendAllText(filePath, errorMessage);
            }
            catch
            {
                // Logging bhi fail ho jaye to application crash na ho.
            }
        }
    }
    }

