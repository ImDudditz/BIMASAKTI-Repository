using System;
using System.Text;
using BimasaktiRepository.Backend.Engines;
using BimasaktiRepository.Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configure Sqlite DB Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=sakti.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Configure JWT Authentication
var secretKey = builder.Configuration["Jwt:Secret"] ?? "BIMASAKTI_REPOSITORY_SUPER_SECURE_TOKEN_KEY_1234567890!";
var issuer = builder.Configuration["Jwt:Issuer"] ?? "BimasaktiRepository";
var audience = builder.Configuration["Jwt:Audience"] ?? "BimasaktiAppClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// 3. Register Core Services
builder.Services.AddScoped<IJwtProvider, JwtProvider>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddSingleton<IDocumentProcessorEngine, DocumentProcessorEngine>();

// 4. Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000", "http://localhost:5174")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// 5. Add MVC Controllers and Swagger
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Format enums as string in responses for easier web dashboard handling
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 6. Ensure SQLite Database is initialized and seeded on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // EnsureCreated will run database creation and apply our seeding
    context.Database.EnsureCreated();
}

// 7. Pipeline Middlewares
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
    // Integrate Scalar Interactive API Reference GUI
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("SAKTI Repository API Reference")
               .WithTheme(ScalarTheme.Purple)
               .WithPreferredScheme("Bearer");
        options.OpenApiRoutePattern = "/swagger/v1/swagger.json";
    });
}

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

// Redirect root API path to Scalar GUI documentation
app.MapGet("/", async context =>
{
    context.Response.Redirect("/scalar/v1");
    await Task.CompletedTask;
});

app.MapControllers();

app.Run();
