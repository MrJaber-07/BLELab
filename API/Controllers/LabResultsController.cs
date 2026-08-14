using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LabResultsController : ControllerBase
    {
        private readonly ILabTestResultService _labTestResultService;
        private readonly IWeatherService _weatherService;
        private readonly IPdfReportService _pdfReportService; // Properly injected
        private readonly ILogger<LabResultsController> _logger;

        public LabResultsController(
            ILabTestResultService labTestResultService,
            IWeatherService weatherService,
            IPdfReportService pdfReportService, // Added to constructor
            ILogger<LabResultsController> logger)
        {
            _labTestResultService = labTestResultService;
            _weatherService = weatherService;
            _pdfReportService = pdfReportService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateLabResult([FromBody] CreateLabTestResultDto dto)
        {
            try
            {
                if (dto == null) return BadRequest("Sample data is required.");

                var entity = new LabTestResult
                {
                    SampleName = dto.SampleName,
                    PhLevel = dto.PhLevel,
                    LabLocation = dto.LabLocation,
                    ValidationStatus = string.IsNullOrEmpty(dto.ValidationStatus) ? "Pending" : dto.ValidationStatus
                };

                var createdSample = await _labTestResultService.CreateAsync(entity);
                return Ok(createdSample);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a lab test result.");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var results = await _labTestResultService.GetAllAsync();
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all lab results.");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateValidationStatusDto dto)
        {
            try
            {
                await _labTestResultService.UpdateStatusAsync(id, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating status for ID {Id}", id);
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet("environment/{location}")]
        public async Task<IActionResult> GetEnvironment(string location)
        {
            try
            {
                var weatherInfo = await _weatherService.GetWeatherForLocationAsync(location);
                return Ok(weatherInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching weather for location {Location}", location);
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPost("bulk-import")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BulkImport([FromForm] BulkImportRequestDto request)
        {
            var file = request?.File;

            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Invalid file upload. Please provide a valid CSV file." });

            if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Only .csv file formats are supported." });

            try
            {
                var importedCount = await _labTestResultService.BulkImportCsvAsync(file);
                return Ok(new { message = $"Successfully imported {importedCount} lab sample records.", count = importedCount });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during CSV bulk import.");
                return StatusCode(500, new { message = "An error occurred while processing the CSV file.", error = ex.Message });
            }
        }

        [HttpGet("{id}/pdf")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadPdfReport(int id)
        {
            try
            {
                // 1. Retrieve sample data via service layer
                var sampleDto = await _labTestResultService.GetByIdAsync(id);
                if (sampleDto == null)
                {
                    return NotFound(new { message = $"Sample with ID {id} not found." });
                }

                // 2. Map DTO back to entity format
                var entity = new LabTestResult
                {
                    Id = sampleDto.Id,
                    SampleName = sampleDto.SampleName,
                    PhLevel = sampleDto.PhLevel,
                    LabLocation = sampleDto.LabLocation,
                    ValidationStatus = sampleDto.ValidationStatus
                };

                // 3. Fetch live weather context (This declares the 'weather' variable)
                var weather = await _weatherService.GetWeatherForLocationAsync(entity.LabLocation);

                // 4. Generate the PDF (Now 'weather' is accessible here)
                // Note: (decimal) cast is included to solve the double-to-decimal error
                var pdfBytes = _pdfReportService.GenerateLabReport(
                    entity,
                    weather?.Condition ?? "Clear",
                    (decimal)(weather?.Temperature ?? 0.0)
                );

                return File(pdfBytes, "application/pdf", $"Lab_Report_Sample_{id}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while generating PDF report for ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while generating the PDF report.", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLabResult(int id)
        {
            try
            {
                await _labTestResultService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting lab result ID {Id}", id);
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}