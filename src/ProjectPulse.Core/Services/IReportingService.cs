namespace ProjectPulse.Core.Services;

/// <summary>
/// Defines the contract for a service that generates reports.
/// </summary>
public interface IReportingService
{
    /// <summary>
    /// Generates a summary report of all projects and their statuses.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task GenerateProjectSummaryReport();
}
