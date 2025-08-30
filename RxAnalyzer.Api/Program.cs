using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Mvc;                 // <-- add
using RxAnalyzer.Api.Services;
using System.Reflection;                         // <-- add
using Swashbuckle.AspNetCore.Annotations;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // 🔑 The first string is just an ID (must match in SwaggerUI), "v1" is standard
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "RxAnalyzer API",
        Version = "v1",  // ✅ must be a valid version string like "v1", "1.0.0"
        Description = "Simple prescription analysis API (validation + mock rules)."
    });
});


builder.Services.AddScoped<IAnalysisService, AnalysisService>();

// ? Make invalid model state return { success:false, errors:[...], alerts:[] }
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(kvp => kvp.Value?.Errors?.Count > 0)
            .SelectMany(kvp => kvp.Value!.Errors.Select(e =>
                string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage))
            .ToList();

        var body = new { success = false, errors, alerts = Array.Empty<object>() };
        return new BadRequestObjectResult(body);
    };
});

var app = builder.Build();

// Dev-only Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// (keep the health endpoint if you like)
app.MapGet("/health", () => Results.Ok(new { status = "OK" }));

app.Run();
