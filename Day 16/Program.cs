using Day_16___LearnerProgressEFCore10.Data;
using Day_16___LearnerProgressEFCore10.ConsoleApp;
using Day_16___LearnerProgressEFCore10.Interfaces;
using Day_16___LearnerProgressEFCore10.Repositories;
using Day_16___LearnerProgressEFCore10.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is not configured.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString)
        .UseLazyLoadingProxies();
    options.LogTo(SqlQueryLogger.Write, LogLevel.Information);

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
    }
});

builder.Services.AddScoped<ILearnerRepository, LearnerRepository>();
builder.Services.AddScoped(_ => new AdoNetLearnerRepository(connectionString));
builder.Services.AddScoped<LearnerService>();
builder.Services.AddScoped<ILearnerService>(
    services => services.GetRequiredService<LearnerService>());
builder.Services.AddSingleton<LearnerConsoleApplication>();

using var host = builder.Build();
try
{
    await host.Services
        .GetRequiredService<LearnerConsoleApplication>()
        .RunAsync();
}
catch (Exception exception)
{
    host.Services.GetRequiredService<ILoggerFactory>()
        .CreateLogger("LearnerProgress")
        .LogCritical(exception, "The console application stopped unexpectedly.");
    Environment.ExitCode = 1;
}
