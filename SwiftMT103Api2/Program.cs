using NLog;
using NLog.Web;
using SwiftMT103Api2.Repositories;
using SwiftMT103Api2.Repositories.Interfaces;
using SwiftMT103Api2.Services;
using SwiftMT103Api2.Services.Interfaces;
using SwiftMT103Api2.Middleware;

var logger = LogManager.Setup()
    .LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();

try
{
    logger.Info("Starting SwiftMT103Api");

    var builder = WebApplication.CreateBuilder(args);

    // NLog
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    // Controllers
    builder.Services.AddControllers();

    // Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new()
        {
            Title = "Swift MT103 API",
            Version = "v1",
            Description = "API for parsing and storing Swift MT103 messages"
        });
        options.OperationFilter<FileUploadOperationFilter>();
    });

    // Connection string
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

    // Database
    var dbInitializer = new DatabaseInitializer(connectionString);
    dbInitializer.Initialize();

    // Repositories
    builder.Services.AddSingleton<IMT103Repository>(new MT103Repository(connectionString));

    // Services
    builder.Services.AddScoped<IMT103Service, MT103Service>();

    var app = builder.Build();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Swift MT103 API v1");
        options.RoutePrefix = string.Empty;
    });

    app.UseHttpsRedirection();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Application failed to start");
    throw;
}
finally
{
    LogManager.Shutdown();
}