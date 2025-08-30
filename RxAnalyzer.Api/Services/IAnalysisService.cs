using RxAnalyzer.Api.Models;
using System.Collections.Generic;

namespace RxAnalyzer.Api.Services;

public interface IAnalysisService
{
    IReadOnlyList<Alert> Analyze(PrescriptionRequest request);
}
