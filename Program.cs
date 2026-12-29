
using DSALabsApi.Services;
using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 1. Add services to the container
// =====================================================

// OpenAPI
builder.Services.AddOpenApi();

// Controllers
builder.Services.AddControllers();

// Authorization
builder.Services.AddAuthorization();

// =====================================================
// 2. Configure CORS
// =====================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "http://localhost:3000",
                "https://localhost:3000",
                "http://localhost:8100",
                "https://localhost:8100"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// =====================================================
// 3. Register Array and Student services
// =====================================================

// Array Operations (capacity = 15)
builder.Services.AddSingleton<ArrayOperations>(
    sp => new ArrayOperations(15));

builder.Services.AddSingleton<StudentManager>();

// =====================================================
// 4. Register Mathematical and Analysis services
// =====================================================

builder.Services.AddSingleton<FactorialService>();
builder.Services.AddSingleton<MultiplicationService>();
builder.Services.AddSingleton<TimingService>();
builder.Services.AddSingleton<BigOAnalysisService>();

// =====================================================
// 5. Register Linked List services
// =====================================================

builder.Services.AddSingleton<SinglyLinkedList>();
builder.Services.AddSingleton<DoublyLinkedList>();
builder.Services.AddSingleton<CircularLinkedList>();

// =====================================================
// 6. Register Sorting services
// =====================================================

builder.Services.AddSingleton<SortService>();
builder.Services.AddSingleton<StudentSortService>();
builder.Services.AddSingleton<SelectionSortService>();
builder.Services.AddSingleton<MergeSortService>();
builder.Services.AddSingleton<QuickSortService>();
builder.Services.AddSingleton<QuickSelectService>();
builder.Services.AddSingleton<QuickPerformanceService>();
builder.Services.AddSingleton<PerformanceService>();
builder.Services.AddSingleton<StableSortService>();

// =====================================================
// 7. Register Recursion and Stack/Queue services
// =====================================================

builder.Services.AddSingleton<RecursionService>();
builder.Services.AddSingleton<ParenthesesChecker>();


builder.Services.AddSingleton<BinarySearchTreeService>();
builder.Services.AddSingleton<AvlTreeServices>();


builder.Services.AddSingleton<RedBlackTreeService>();

// ArrayQueue (capacity = 10)
builder.Services.AddSingleton<ArrayQueue>(
    sp => new ArrayQueue(10));

// ArrayStack (capacity = 10)
builder.Services.AddSingleton<ArrayStack>(
    sp => new ArrayStack(10));

// =====================================================
// 8. Configure Swagger
// =====================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DSA Labs API",
        Version = "v1",
        Description = "Data Structures and Algorithms API"
    });
});

// =====================================================
// 9. Build application
// =====================================================

var app = builder.Build();

// =====================================================
// 10. Configure HTTP request pipeline
// =====================================================

// Swagger and OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger(options =>
    {
        options.PreSerializeFilters.Add((swaggerDoc, request) =>
        {
            swaggerDoc.Servers = new List<OpenApiServer>
            {
                new OpenApiServer
                {
                    Url = $"{request.Scheme}://{request.Host.Value}"
                }
            };
        });
    });

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "DSA Labs API V1");

        options.RoutePrefix = "swagger";
    });
}

// HTTPS redirection in non-development environments.
// During local HTTP development, avoid unwanted redirects.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// CORS
app.UseCors("AllowFrontend");

// Authorization
app.UseAuthorization();

// Controllers
app.MapControllers();

// =====================================================
// 11. Weather Forecast API
// =====================================================

var summaries = new[]
{
    "Freezing",
    "Bracing",
    "Chilly",
    "Cool",
    "Mild",
    "Warm",
    "Balmy",
    "Hot",
    "Sweltering",
    "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

// =====================================================
// 12. Run application
// =====================================================

app.Run();

// =====================================================
// 13. WeatherForecast record
// =====================================================

record WeatherForecast(
    DateOnly Date,
    int TemperatureC,
    string? Summary)
{
    public int TemperatureF =>
        32 + (int)(TemperatureC / 0.5556);
}
