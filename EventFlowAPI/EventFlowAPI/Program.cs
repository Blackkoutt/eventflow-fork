using EventFlowAPI.Enums;
using EventFlowAPI.Extensions;
using EventFlowAPI.Logic.Enums;
using Serilog;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// PDF generation (QuestPDF license and fonts)
builder.AddPdfGeneration();

// Database (relational, object-relational or NoSQL, chosen by "Database:Provider")
builder.AddDatabase();

// Add local file storage (replaces Azure Blob Storage)
builder.AddLocalFileStorage();

// Add JWT Token
builder.AddJwtSecurityKey(AuthConfiguration.JWTAuth);
builder.AddAuthentication(AuthConfiguration.JWTAuth);

// Logger
Log.Logger = new LoggerConfiguration().MinimumLevel.Information().WriteTo.Console().CreateLogger();

// CORS
builder.Services.AddCorsPolicy();

// App Services
builder.Services.AddApplicationServices();

// Other Services
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerUI();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

await app.InitializeDatabaseAsync();

// Test services
app.AddServicesTests();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.AddApplicationMiddleware();

app.UseCors(CORSPolicy.AllowSpecificOrigins);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapDefaultEndpoints();

app.Run();

public partial class Program { }
