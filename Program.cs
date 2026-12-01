
using DSALabsApi.Services;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 1. Add services to the container
// =====================================================

// OpenAPI
builder.Services.AddOpenApi();

// Controllers
builder.Services.AddControllers();

// =====================================================
// 2. Register Array and Student services
// =====================================================

// Array Operations (capacity = 15)
builder.Services.AddSingleton<ArrayOperations>(sp => new ArrayOperations(15));

builder.Services.AddSingleton<StudentManager>();

// =====================================================
// 3. Register Mathematical and Analysis services
// =====================================================

builder.Services.AddSingleton<FactorialService>();
builder.Services.AddSingleton<MultiplicationService>();
builder.Services.AddSingleton<TimingService>();
builder.Services.AddSingleton<BigOAnalysisService>();

// =====================================================
// 4. Register Linked List services
// =====================================================

builder.Services.AddSingleton<SinglyLinkedList>();
builder.Services.AddSingleton<DoublyLinkedList>();
builder.Services.AddSingleton<CircularLinkedList>();

// =====================================================
// 5. Register Sorting services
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
// 6. Register Recursion and Stack/Queue services
// =====================================================

builder.Services.AddSingleton<RecursionService>();
builder.Services.AddSingleton<ParenthesesChecker>();

// ArrayQueue - FIXED (Constructor requires capacity)
builder.Services.AddSingleton<ArrayQueue>(sp => new ArrayQueue(10));

// ArrayStack
builder.Services.AddSingleton<ArrayStack>(sp => new ArrayStack(10));

// =====================================================
// 7. Register Swagger services
// =====================================================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =====================================================
// 8. Build application
// =====================================================

var app = builder.Build();

// =====================================================
// 9. Configure HTTP request pipeline
// =====================================================

if (app.Environment.IsDevelopment())
{
    // OpenAPI endpoint
    app.MapOpenApi();

    // Swagger middleware
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS
app.UseHttpsRedirection();

// Authorization
app.UseAuthorization();

// Map controllers
app.MapControllers();

// =====================================================
// 10. Weather Forecast API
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
// 11. Run application
// =====================================================

app.Run();

// =====================================================
// 12. WeatherForecast record
// =====================================================

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
