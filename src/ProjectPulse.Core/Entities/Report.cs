namespace ProjectPulse.Core.Entities;

/// <summary>
/// Represents a generated report.
/// </summary>
public class Report
{
    /// <summary>
    /// Gets or sets the unique identifier for the report.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the report.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the timestamp when the report was generated.
    /// </summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>
    /// Gets or sets the content of the report, typically in JSON format.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of the report.
    /// </summary>
    public string ReportType { get; set; } = string.Empty;
}
