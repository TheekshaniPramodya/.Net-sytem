using RxAnalyzer.Api.Models;
using System;
using System.Collections.Generic;

namespace RxAnalyzer.Api.Services;

public class AnalysisService : IAnalysisService
{
    // Mock "known" names used by the brief’s examples
    private const string MedA = "Medication A";
    private const string MedB = "Medication B";
    private const string MedX = "Medication X";

    public IReadOnlyList<Alert> Analyze(PrescriptionRequest request)
    {
        var alerts = new List<Alert>();

        // Normalize med names
        var meds = request.MedicationNames
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Select(m => m.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Rule 1: Duration > 90 days -> Warning
        if (request.DurationDays > 90)
        {
            alerts.Add(Alert.Warning(AlertType.Duration, "Duration exceeds 90 days."));
        }

        // Rule 2: High-risk combo: Medication A + Medication B -> High
        if (meds.Contains(MedA) && meds.Contains(MedB))
        {
            alerts.Add(Alert.High(AlertType.Interaction, $"{MedA} + {MedB} is a high-risk combination."));
        }

        // Rule 3: Dosage threshold: Medication X with dosage > 500 mg -> High
        if (meds.Contains(MedX) && request.DosageMg > 500)
        {
            alerts.Add(Alert.High(AlertType.Dosage, $"{MedX} dosage over 500 mg is high risk."));
        }

        return alerts;
    }
}
