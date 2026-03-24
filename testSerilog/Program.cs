using Serilog;
using Serilog.Core;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Глобальный switch для runtime-управления минимальным уровнем
var levelSwitch = LogLevelController.LevelSwitch;

// Инициализируем стартовый уровень из конфигурации (по умолчанию Information)
if (Enum.TryParse(builder.Configuration["Serilog:InitialLevel"], true, out LogEventLevel initialLevel))
{
    levelSwitch.MinimumLevel = initialLevel;
}
else
{
    levelSwitch.MinimumLevel = LogEventLevel.Information;
}

// Подключаем Serilog к Host + конфигурация из appsettings.json
builder.Host.UseSerilog((context, _, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .MinimumLevel.ControlledBy(levelSwitch)
        .Enrich.FromLogContext();
});

var app = builder.Build();

app.MapGet("/loglevel", () =>
{
    return Results.Ok(new
    {
        level = levelSwitch.MinimumLevel.ToString()
    });
});

app.MapPost("/loglevel", (SetLogLevelRequest request) =>
{
    if (request is null || string.IsNullOrWhiteSpace(request.Level))
    {
        return Results.BadRequest(new
        {
            error = "Поле 'level' обязательно. Допустимые значения: Verbose, Debug, Information, Warning, Error, Fatal."
        });
    }

    if (!Enum.TryParse<LogEventLevel>(request.Level, true, out var newLevel))
    {
        return Results.BadRequest(new
        {
            error = $"Некорректный уровень '{request.Level}'. Допустимые значения: Verbose, Debug, Information, Warning, Error, Fatal."
        });
    }

    var oldLevel = levelSwitch.MinimumLevel;
    levelSwitch.MinimumLevel = newLevel;

    // Логируем факт изменения уровня (на самом установленном уровне, чтобы запись не отфильтровалась)
    Log.Write(newLevel, "Log level changed from {OldLevel} to {NewLevel}", oldLevel, newLevel);

    return Results.Ok(new
    {
        previousLevel = oldLevel.ToString(),
        currentLevel = newLevel.ToString()
    });
});

// Демонстрационные логи разных уровней каждую секунду
_ = Task.Run(async () =>
{
    using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

    while (await timer.WaitForNextTickAsync())
    {
        Log.Verbose("Demo log: Verbose");
        Log.Debug("Demo log: Debug");
        Log.Information("Demo log: Information");
        Log.Warning("Demo log: Warning");
        Log.Error("Demo log: Error");
        Log.Fatal("Demo log: Fatal");
    }
});

app.MapGet("/", () => Results.Ok(new
{
    message = "Serilog runtime level switch demo",
    endpoints = new[] { "GET /loglevel", "POST /loglevel" }
}));

try
{
    Log.Information("Starting application with level {Level}", levelSwitch.MinimumLevel);
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

public sealed class SetLogLevelRequest
{
    public string? Level { get; init; }
}

public static class LogLevelController
{
    public static readonly LoggingLevelSwitch LevelSwitch = new(LogEventLevel.Information);
}