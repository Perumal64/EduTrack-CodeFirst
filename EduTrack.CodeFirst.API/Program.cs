
using EduTrack.CodeFirst.API.Configuration;
using EduTrack.CodeFirst.API.Data;
using EduTrack.CodeFirst.API.Models;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Interfaces.Services;
using EduTrack.CodeFirst.API.Repositories;
using EduTrack.CodeFirst.API.Services;
using EduTrack.CodeFirst.API.Middleware;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// 1. REGISTER CONTROLLERS
// =============================================

builder.Services.AddControllers();

// =============================================
// 2. SWAGGER CONFIGURATION
// =============================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EduTrack Code-First API",
        Version = "v1",
        Description =
            "Full-Stack Learning Management System using Entity Framework Core Code-First"
    });

    // JWT Bearer authentication in Swagger

    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type = SecuritySchemeType.Http,

            Scheme = "bearer",

            BearerFormat = "JWT",

            In = ParameterLocation.Header,

            Description =
                "Enter your JWT token without the Bearer prefix."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,

                        Id = "Bearer"
                    }
                },

                Array.Empty<string>()
            }
        });
});

// =============================================
// 3. DATABASE CONNECTION STRING
// =============================================

var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is not configured.");
}

// =============================================
// 4. ENTITY FRAMEWORK CORE CONFIGURATION
// =============================================

builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
    {
        options.UseSqlServer(connectionString);
    });

// =============================================
// 5. REPOSITORY DEPENDENCY INJECTION
// =============================================

// User Repository

builder.Services.AddScoped<
    IUserRepository,
    UserRepository>();

// Category Repository

builder.Services.AddScoped<
    ICategoryRepository,
    CategoryRepository>();

// Course Repository

builder.Services.AddScoped<
    ICourseRepository,
    CourseRepository>();

// Resource Repository

builder.Services.AddScoped<
    IResourceRepository,
    ResourceRepository>();

// Dashboard Repository

builder.Services.AddScoped<
    IDashboardRepository,
    DashboardRepository>();

// =============================================
// 6. SERVICE DEPENDENCY INJECTION
// =============================================

// Authentication Service

builder.Services.AddScoped<
    IAuthService,
    AuthService>();

// JWT Service

builder.Services.AddScoped<
    IJwtService,
    JwtService>();

// Course Service

builder.Services.AddScoped<
    ICourseService,
    CourseService>();

// Resource Service

builder.Services.AddScoped<
    IResourceService,
    ResourceService>();

// =============================================
// 7. PASSWORD HASHING
// =============================================

builder.Services.AddScoped<
    IPasswordHasher<User>,
    PasswordHasher<User>>();

// =============================================
// 8. JWT SETTINGS CONFIGURATION
// =============================================

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

var jwtSettings =
    builder.Configuration
        .GetSection("Jwt")
        .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "JWT configuration is missing.");

// Validate JWT signing key

if (string.IsNullOrWhiteSpace(jwtSettings.Key))
{
    throw new InvalidOperationException(
        "JWT signing key is missing.");
}

// Convert Base64 secret into byte array

var signingKey =
    Convert.FromBase64String(jwtSettings.Key);

if (signingKey.Length < 32)
{
    throw new InvalidOperationException(
        "JWT signing key must contain at least 32 bytes.");
}

// =============================================
// 9. JWT AUTHENTICATION
// =============================================

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)

    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                // Validate token issuer

                ValidateIssuer = true,

                ValidIssuer = jwtSettings.Issuer,

                // Validate token audience

                ValidateAudience = true,

                ValidAudience = jwtSettings.Audience,

                // Validate token expiration

                ValidateLifetime = true,

                // Validate token signature

                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(signingKey),

                // Do not allow extra expiry time

                ClockSkew = TimeSpan.Zero
            };
    });

// =============================================
// 10. ROLE-BASED AUTHORIZATION
// =============================================

builder.Services.AddAuthorization();

// =============================================
// 11. BUILD APPLICATION
// =============================================

var app = builder.Build();

// =============================================
// 12. GLOBAL EXCEPTION HANDLING
// =============================================

app.UseMiddleware<ExceptionMiddleware>();

// =============================================
// 13. SWAGGER DEVELOPMENT CONFIGURATION
// =============================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "EduTrack Code-First API V1");

        options.RoutePrefix = "swagger";
    });

    // Redirect root URL to Swagger

    app.MapGet("/", () =>
        Results.Redirect("/swagger"))
        .ExcludeFromDescription();
}

// =============================================
// 14. HTTPS REDIRECTION
// =============================================

app.UseHttpsRedirection();

// =============================================
// REACT FRONTEND STATIC FILE HOSTING
// =============================================

app.UseDefaultFiles();

app.UseStaticFiles();

// =============================================
// 15. AUTHENTICATION MIDDLEWARE
// =============================================

app.UseAuthentication();

// =============================================
// 16. AUTHORIZATION MIDDLEWARE
// =============================================

app.UseAuthorization();

// =============================================
// 17. DATABASE HEALTH CHECK ENDPOINT
// =============================================

app.MapGet("/api/health/database",
    async (ApplicationDbContext context) =>
    {
        bool connected =
            await context.Database.CanConnectAsync();

        if (connected)
        {
            return Results.Ok(new
            {
                status = "Connected",

                database = context.Database
                    .GetDbConnection().Database
            });
        }

        return Results.StatusCode(
            StatusCodes.Status503ServiceUnavailable);
    });

// =============================================
// 18. MAP REST API CONTROLLERS
// =============================================

app.MapControllers();

// =============================================
// 19. START APPLICATION
// =============================================

app.Run();
