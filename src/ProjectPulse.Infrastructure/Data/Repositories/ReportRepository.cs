using Microsoft.EntityFrameworkCore;
using ProjectPulse.Core.Entities;
using ProjectPulse.Core.Interfaces;

namespace ProjectPulse.Infrastructure.Data.Repositories;

/// <summary>
/// Implements the IReportRepository interface using Entity Framework Core.
/// </summary>
public class ReportRepository : IReportRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public ReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task AddAsync(Report report)
    {
        await _context.Reports.AddAsync(report);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task<List<Report>> GetAllAsync()
    {
        return await _context.Reports.OrderByDescending(r => r.GeneratedAt).ToListAsync();
    }
}
