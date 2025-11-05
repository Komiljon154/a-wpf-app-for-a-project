using ProjectPulse.Core.Entities;

namespace ProjectPulse.Core.Interfaces;

/// <summary>
/// Defines the contract for a report repository.
/// </summary>
public interface IReportRepository
{
    /// <summary>
    /// Adds a new report to the database.
    /// </summary>
    /// <param name="report">The report to add.</param>
    Task AddAsync(Report report);

    /// <summary>
    /// Gets all reports from the database.
    /// </summary>
    /// <returns>A list of all reports.</returns>
    Task<List<Report>> GetAllAsync();
}
