using DevCardResumeWithReact.Server.Data;
using DevCardResumeWithReact.Server.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers with camelCase JSON, matching the React client's property names.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

// OpenAPI document (served at /openapi/v1.json in Development).
builder.Services.AddOpenApi();

// SQL Server via EF Core. Connection string: ConnectionStrings:DefaultConnection in appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Scoped, because it depends on the scoped DbContext.
builder.Services.AddScoped<IPortfolioDataService, PortfolioDataService>();

// CORS for the React dev server (Vite on 5173, or the SPA proxy on 60415).
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173", "https://localhost:60415" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Apply pending migrations, then seed the content if the tables are empty.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbInitializer.SeedAsync(db);
}

app.UseDefaultFiles();
app.MapStaticAssets();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("ReactClient");
app.UseAuthorization();

app.MapControllers();

// Serve the React app for any other route (client-side routing).
app.MapFallbackToFile("/index.html");

app.Run();
