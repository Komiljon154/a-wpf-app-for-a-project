# ProjectPulse - Project Management System

ProjectPulse is a modern, desktop-based project management application built with WPF, designed to help teams organize, track, and visualize their work. It features a rich user interface, data-driven dashboards, and a background reporting service.

## Features

- **Modern Desktop UI**: Built with WPF and the Material Design in XAML Toolkit for a clean and intuitive user experience.
- **Project & Task Management**: Full CRUD (Create, Read, Update, Delete) functionality for projects and their associated tasks.
- **Data Visualization Dashboard**: An interactive dashboard powered by LiveCharts2 to visualize key metrics like project statuses and task completion rates.
- **Background Reporting**: A .NET Worker Service runs in the background to automatically generate and store daily project summary reports.
- **Robust Backend**: Utilizes Entity Framework Core for data access with a SQL Server database.
- **MVVM Architecture**: Follows the Model-View-ViewModel pattern for a clean separation of concerns and testability.
- **Dependency Injection**: Loosely coupled components managed by `Microsoft.Extensions.DependencyInjection`.

## Getting Started

Follow these instructions to get a copy of the project up and running on your local machine for development and testing purposes.

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express, Developer, or other editions)
- An IDE like Visual Studio 2022 or VS Code

### Installation & Setup

1.  **Clone the repository**
    ```sh
    git clone <your-repository-url>
    cd ProjectPulse
    ```

2.  **Restore .NET packages**
    ```sh
    dotnet restore
    ```

3.  **Configure Database Connection**

    You need to update the connection string in two places:

    -   `src/ProjectPulse.Wpf/appsettings.json`
    -   `src/ProjectPulse.Worker/appsettings.json`

    Open both files and replace the placeholder value for `DefaultConnection` with your actual SQL Server connection string.

    **Example `appsettings.json`:**
    ```json
    {
      "ConnectionStrings": {
        "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProjectPulseDB;Trusted_Connection=True;MultipleActiveResultSets=true"
      }
    }
    ```

4.  **Apply EF Core Migrations**

    Run the following command from the root `ProjectPulse` directory to create the database and apply the initial schema. We specify the WPF project as the startup project because it has the necessary EF Core design-time tools configured.

    ```sh
    dotnet ef database update --project src/ProjectPulse.Infrastructure --startup-project src/ProjectPulse.Wpf
    ```
    This will create the `ProjectPulseDB` database with all the required tables and seed it with sample data.

### Running the Application

The solution contains two runnable applications: the main WPF app and the background worker service.

1.  **Run the WPF Application**

    ```sh
    dotnet run --project src/ProjectPulse.Wpf/ProjectPulse.Wpf.csproj
    ```

2.  **Run the Worker Service**

    Open a new terminal and run the worker service. This service will generate a new report every 24 hours (configurable in `TimedReportGenerator.cs`).

    ```sh
    dotnet run --project src/ProjectPulse.Worker/ProjectPulse.Worker.csproj
    ```

## Application Structure

-   **`ProjectPulse.Wpf`**: The main WPF client application (UI layer).
-   **`ProjectPulse.Worker`**: A background service for automated tasks like reporting.
-   **`ProjectPulse.Core`**: Contains domain models (entities), enums, and data access interfaces (repositories).
-   **`ProjectPulse.Infrastructure`**: Implements data access using EF Core, repositories, and other infrastructure-related services.
-   **`tests/ProjectPulse.Core.Tests`**: Unit tests for the solution's business logic.
