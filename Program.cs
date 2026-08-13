using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Common;
using TaskManagerApi.Data;
using TaskManagerApi.Middlewares;
using TaskManagerApi.Repositories;
using TaskManagerApi.Repositories.Interfaces;
using TaskManagerApi.Services;
using TaskManagerApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serialize enums as strings (e.g. "Pending" instead of 0) in requests/responses.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Return a consistent ApiResponse envelope for automatic model-validation failures too.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .SelectMany(e => e.Value!.Errors.Select(err =>
                string.IsNullOrEmpty(err.ErrorMessage) ? "Invalid value." : err.ErrorMessage))
            .ToList();

        var response = ApiResponse<object>.FailureResponse("One or more validation errors occurred.", errors);
        return new BadRequestObjectResult(response);
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Smart Task Manager API",
        Version = "v1",
        Description = "A task manager REST API built with ASP.NET Core 8, EF Core, and the Repository + Unit of Work pattern."
    });
});

// ---------- Database ----------
// Defaults to SQLite (zero external setup). Switch to SQL Server by changing the
// connection string in appsettings.json and swapping UseSqlite -> UseSqlServer.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=taskmanager.db"));

// ---------- Repository Pattern / Unit of Work ----------
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// ---------- Services ----------
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// ---------- CORS ----------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// ---------- Auto-create the database on startup ----------
// Using EnsureCreated() for zero-setup local development (no dotnet-ef tooling required).
// For production, prefer EF Core Migrations instead:
//   dotnet ef migrations add InitialCreate
//   dotnet ef database update
// and replace the line below with db.Database.Migrate().
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ---------- Middleware pipeline ----------

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Smart Task Manager API v1");
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Exposed for integration testing with WebApplicationFactory.
public partial class Program { }
