using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using RxAnalyzer.Api.Models;
using RxAnalyzer.Api.Services;

namespace RxAnalyzer.Api.Controllers;

/// <summary>
/// Endpoints for prescription analysis.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PrescriptionController : ControllerBase
{
    private readonly IAnalysisService _analysis;

    public PrescriptionController(IAnalysisService analysis)
    {
        _analysis = analysis;
    }

    /// <summary>
    /// Analyze a prescription and return rule-based alerts.
    /// </summary>
    /// <remarks>
    /// Example request:
    ///
    /// ```json
    /// {
    ///   "PatientName": "John A. Doe",
    ///   "MedicationNames": ["Medication A", "Medication B"],
    ///   "DosageMg": 250,
    ///   "FrequencyPerDay": 2,
    ///   "DurationDays": 30,
    ///   "PrescriberName": "Dr. Jane Smith"
    /// }
    /// ```
    /// </remarks>
    /// <param name="request">Prescription details.</param>
    /// <response code="200">Success – returns alerts (may be empty).</response>
    /// <response code="400">Validation failure – returns standardized error list.</response>
    [HttpPost("analyze")]
    [Consumes("application/json")]
    [SwaggerOperation(Summary = "Analyze a prescription", Description = "Validates the request and returns rule-based alerts.")]
    [ProducesResponseType(typeof(AnalysisResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AnalysisResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<AnalysisResponse> Analyze([FromBody] PrescriptionRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState); // handled by InvalidModelStateResponseFactory

        var alerts = _analysis.Analyze(request);

        var response = new AnalysisResponse
        {
            Success = true,
            Errors = new(),
            Alerts = alerts.Select(a => new AlertDto
            {
                Type = a.Type.ToString(),
                Severity = a.Severity.ToString(),
                Message = a.Message
            }).ToList()
        };

        return Ok(response);
    }
}
