using FluentAssertions;
using RxAnalyzer.Api.Models;
using RxAnalyzer.Api.Services;
using Xunit;

namespace RxAnalyzer.Tests;

public class AnalysisServiceTests
{
    private static PrescriptionRequest BaseReq(params string[] meds) => new()
    {
        PatientName = "John Doe",
        MedicationNames = meds.ToList(),
        DosageMg = 250,
        FrequencyPerDay = 2,
        DurationDays = 30,
        PrescriberName = "Dr. Smith"
    };

    [Fact]
    public void Duration_Over_90_Should_Warn()
    {
        var svc = new AnalysisService();
        var req = BaseReq("Medication A");
        req.DurationDays = 91;

        var alerts = svc.Analyze(req);

        alerts.Should().ContainSingle(a => a.Type == AlertType.Duration && a.Severity == AlertSeverity.Warning);
    }

    [Fact]
    public void MedA_Plus_MedB_Should_HighRisk()
    {
        var svc = new AnalysisService();
        var req = BaseReq("Medication A", "Medication B");

        var alerts = svc.Analyze(req);

        alerts.Should().ContainSingle(a => a.Type == AlertType.Interaction && a.Severity == AlertSeverity.High);
    }

    [Fact]
    public void MedX_Dosage_Over_500_Should_HighRisk()
    {
        var svc = new AnalysisService();
        var req = BaseReq("Medication X");
        req.DosageMg = 501;

        var alerts = svc.Analyze(req);

        alerts.Should().ContainSingle(a => a.Type == AlertType.Dosage && a.Severity == AlertSeverity.High);
    }

    [Fact]
    public void No_Rules_Triggered_Should_Return_Empty()
    {
        var svc = new AnalysisService();
        var req = BaseReq("Medication A");
        // Duration 30, Dosage 250, only MedA

        var alerts = svc.Analyze(req);

        alerts.Should().BeEmpty();
    }
}
