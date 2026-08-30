using Microsoft.EntityFrameworkCore;
using Backend.DataAccess.DbContext;
using Backend.DataAccess.Repositories;
using Backend.UseCases.Interfaces;
using Backend.UseCases.Services;
using Backend.Common.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Enable CORS for local frontend dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDev", policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    });
});

// Add DbContext (using local DB by connection string in appsettings)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories and services
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IAssetAssignmentRepository, AssetAssignmentRepository>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<IAssetAssignmentService, AssetAssignmentService>();

var app = builder.Build();

// Configure middleware
app.UseMiddleware<ExceptionMiddleware>();

// Enable Swagger in Development and Production for now
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("LocalDev");

app.MapControllers();

app.Run();
