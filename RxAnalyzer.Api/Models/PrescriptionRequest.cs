using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RxAnalyzer.Api.Models;
/// <summary>
/// Incoming request describing a single prescription to analyze.
/// </summary>

public class PrescriptionRequest
{
    /// <summary>Patient full name, 2–100 chars.</summary>
    // Patient's full name: letters, spaces, ' . - allowed (2..100 chars)
    [Required]
    [StringLength(100, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-z][A-Za-z '.-]{1,99}$",
        ErrorMessage = "PatientName must contain only letters, spaces, apostrophes, periods, or hyphens.")]
    public string PatientName { get; set; } = string.Empty;

    // One or more medication names
    [Required]
    [MinLength(1, ErrorMessage = "At least one medication is required.")]
    public List<string> MedicationNames { get; set; } = new();

    // Dosage in milligrams (e.g., 1..5000 mg)
    [Required]
    [Range(1, 5000, ErrorMessage = "DosageMg must be between 1 and 5000 mg.")]
    public int DosageMg { get; set; }

    // Frequency (times per day), e.g., 1..24
    [Required]
    [Range(1, 24, ErrorMessage = "FrequencyPerDay must be between 1 and 24.")]
    public int FrequencyPerDay { get; set; }

    // Duration (days), e.g., 1..365
    [Required]
    [Range(1, 365, ErrorMessage = "DurationDays must be between 1 and 365.")]
    public int DurationDays { get; set; }

    // Prescriber name
    [Required]
    [StringLength(100, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-z][A-Za-z '.-]{1,99}$",
        ErrorMessage = "PrescriberName must contain only letters, spaces, apostrophes, periods, or hyphens.")]
    public string PrescriberName { get; set; } = string.Empty;

    // Nice-to-have JSON names (optional)
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public string? Notes { get; set; }
}
