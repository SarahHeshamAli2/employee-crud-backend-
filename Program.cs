using EmployeeApi.Data;
using EmployeeApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc; // 👈 needed for ApiBehaviorOptions / BadRequestObjectResult

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 👇 add this block
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key.StartsWith("$.") ? kvp.Key[2..] : kvp.Key,
                kvp => kvp.Value!.Errors
                    .Select(e => e.Exception is System.Text.Json.JsonException
                        || e.ErrorMessage.Contains("could not be converted")
                            ? $"{kvp.Key.TrimStart('$', '.')} must be a valid number"
                            : e.ErrorMessage)
                    .ToArray()
            );

        errors.Remove("dto");
        errors.Remove("$");

        return new BadRequestObjectResult(new
        {
            title = "One or more validation errors occurred.",
            status = 400,
            errors
        });
    };
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
       policy.WithOrigins(
                "http://localhost:5173",
                "https://employee-crud-backend-production.up.railway.app/api"
            )              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();
app.MapControllers();

app.Run();