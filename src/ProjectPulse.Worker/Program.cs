using Microsoft.EntityFrameworkCore;
using ProjectPulse.Core.Interfaces;
using ProjectPulse.Core.Services;
using ProjectPulse.Infrastructure.Data;
using ProjectPulse.Infrastructure.Data.Repositories;
using ProjectPulse.Infrastructure.Services;
using ProjectPulse.Worker;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {
        var connectionString = hostContext.Configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IReportingService, ReportingService>();

        services.AddHostedService<TimedReportGenerator>();
    })
    .Build();

host.Run();
