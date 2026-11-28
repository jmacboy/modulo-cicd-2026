using Inventory.Infrastructure;
using Inventory.WebApi.ExceptionHandling;
using Inventory.WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

// The DSN is read from the SENTRY_DSN environment variable; without it the SDK stays disabled.
// SENTRY_RELEASE is read the same way. SENTRY_ENVIRONMENT overrides the host environment, because
// production runs as Development to apply migrations on startup.
var sentryEnvironment = builder.Configuration["SENTRY_ENVIRONMENT"]
    ?? builder.Environment.EnvironmentName;
builder.WebHost.UseSentry(options =>
{
    options.Environment = sentryEnvironment;
    options.TracesSampleRate = sentryEnvironment == Environments.Development ? 1.0 : 0.1;
    options.EnableLogs = true;
    options.SendDefaultPii = false;
});

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
// Add services to the container.

// Comma-separated list so a single env var (Cors__AllowedOrigins) replaces the whole set.
var allowedOrigins = (builder.Configuration["Cors:AllowedOrigins"] ?? string.Empty)
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                                        policy =>
                                        {
                                            policy
                                                        .WithOrigins(allowedOrigins)
                                                            .AllowAnyHeader()
                                                            .AllowAnyMethod();
                                        });
});
builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// First middleware: replaces the automatic Developer Exception Page so internal error details never reach clients.
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.ApplyMigrations();
}
//app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);


app.UseAuthorization();

app.MapControllers();

app.Run();