using HeavyLiftingTracker.API.Endpoints;
using HeavyLiftingTracker.Application.Interfaces;
using HeavyLiftingTracker.Application.Services;
using HeavyLiftingTracker.Domain.Entities;
using HeavyLiftingTracker.Domain.Interfaces;
using HeavyLiftingTracker.Infrastructure.Data;
using HeavyLiftingTracker.Infrastructure.Identity;
using HeavyLiftingTracker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ================ Add services to the container. ================

// 1. Configure Serilog (Logging)
builder.Host.UseSerilog((context, loggerConfig) =>
    loggerConfig.ReadFrom.Configuration(context.Configuration));

// 2. Add Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Add Identity System (Users & Roles)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password rules for our gym bros
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 4. Add AutoMapper using the new v13+ Action configuration
builder.Services.AddAutoMapper(cfg =>
    cfg.AddMaps(typeof(HeavyLiftingTracker.Application.Mapping.AuthProfile).Assembly));

// 5. Add Custom Services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IWorkoutRepository, WorkoutRepository>();
builder.Services.AddScoped<IWorkoutService, WorkoutService>();
// Register the modern Global Exception Handler
builder.Services.AddExceptionHandler<HeavyLiftingTracker.API.Middleware.GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// 6. Add In-Memory Caching
builder.Services.AddMemoryCache();

// 7. Configure JWT Authentication
string jwtSecret = builder.Configuration["Jwt:SecretKey"] ?? string.Empty;

if (string.IsNullOrEmpty(jwtSecret))
{
    throw new InvalidOperationException("Jwt:SecretKey is missing.");
}

// Store bytes in a strongly-typed variable
byte[] secretBytes = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(secretBytes),
        ValidateIssuer = false, // Set to true in production
        ValidateAudience = false // Set to true in production
    };
});


// 8. Add standard API services to the container
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 9. Configure OpenAPI (The Native .NET 10 Way)
builder.Services.AddOpenApi();

// 10. Add CORS services to the container (Put this before builder.Build())
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        // Allow the Angular app ports (add 4200, 4201, 4202 just in case)
        policy.WithOrigins("http://localhost:4200", "http://localhost:4201", "http://localhost:4202")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ------------------- MIDDLEWARE PIPELINE -------------------

// Log HTTP requests cleanly using Serilog
app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // The new Modern UI!
}

app.UseHttpsRedirection();

// Enable Global Exception Handling
app.UseExceptionHandler();

// 2. Enable CORS in the pipeline (CRITICAL: Put this BEFORE app.UseAuthentication() and app.UseAuthorization())
app.UseCors("AllowAngularApp");

// IMPORTANT: Authentication MUST come before Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map Controller routes
app.MapControllers();

// Map Minimal API Endpoints
app.MapWorkoutEndpoints();

app.Run();