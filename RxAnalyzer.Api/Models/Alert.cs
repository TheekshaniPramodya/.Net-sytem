namespace RxAnalyzer.Api.Models;

public enum AlertType { Duration, Interaction, Dosage }
public enum AlertSeverity { Info, Warning, High }

public class Alert
{
    public AlertType Type { get; init; }
    public AlertSeverity Severity { get; init; }
    public string Message { get; init; } = string.Empty;

    public static Alert Info(AlertType t, string m) => new() { Type = t, Severity = AlertSeverity.Info, Message = m };
    public static Alert Warning(AlertType t, string m) => new() { Type = t, Severity = AlertSeverity.Warning, Message = m };
    public static Alert High(AlertType t, string m) => new() { Type = t, Severity = AlertSeverity.High, Message = m };
}
