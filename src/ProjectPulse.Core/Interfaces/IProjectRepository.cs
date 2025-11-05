using ProjectPulse.Core.Entities;

namespace ProjectPulse.Core.Interfaces;

/// <summary>
/// Defines the contract for a project repository.
/// </summary>
public interface IProjectRepository
{
    /// <summary>
    /// Gets a project by its identifier.
    /// </summary>
    /// <param name="id">The project identifier.</param>
    /// <returns>The project if found; otherwise, null.</returns>
    Task<Project?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all projects with their associated tasks.
    /// </summary>
    /// <returns>A list of all projects.</returns>
    Task<List<Project>> GetAllAsync();

    /// <summary>
    /// Adds a new project.
    /// </summary>
    /// <param name="project">The project to add.</param>
    Task AddAsync(Project project);

    /// <summary>
    /// Updates an existing project.
    /// </summary>
    /// <param name="project">The project to update.</param>
    Task UpdateAsync(Project project);

    /// <summary>
    /// Deletes a project by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the project to delete.</param>
    Task DeleteAsync(Guid id);
}
