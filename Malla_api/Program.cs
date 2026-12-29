using Malla_api.Data;
using Malla_api.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySQL(builder.Configuration.GetConnectionString("Malla")
        ?? throw new InvalidOperationException("Connection string 'Malla' is not configured."));

    // Sample ads for local development; runs after `dotnet ef database update` / Migrate().
    if (builder.Environment.IsDevelopment())
        options.UseSeeding((db, _) => DemoData.Seed(db))
               .UseAsyncSeeding((db, _, ct) => DemoData.SeedAsync(db, ct));
});

builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
          .AllowAnyHeader()
          .AllowAnyMethod()));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // UI at /scalar
}

// Not in Development: the Vite dev proxy calls the API over plain http, and a 307 to https
// would send the browser straight to the API with the untrusted dev certificate.
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
