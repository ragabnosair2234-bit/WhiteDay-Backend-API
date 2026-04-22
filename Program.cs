using WhiteDay.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. SERVICES REGISTRATION
// ---------------------------------------------------------
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Register your Dapper Repositories
builder.Services.AddScoped<BookingRepository>();
builder.Services.AddScoped<PlatformContactRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<ServiceTypeRepository>();
builder.Services.AddScoped<ServiceRepository>();
builder.Services.AddScoped<ServiceDetailRepository>();
builder.Services.AddScoped<BookingIncludesRepository>();
builder.Services.AddScoped<WalletPaymentRepository>();
builder.Services.AddScoped<ReviewRepository>();
builder.Services.AddScoped<DisputeRepository>();

// Configure CORS to allow your Flutter app to connect
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 2. MIDDLEWARE PIPELINE (The order here is critical!)
// ---------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

// UseCors MUST come before MapControllers
app.UseCors("AllowAll");

// Map your API Controllers (the BookingsController we made)
app.MapControllers();

// 3. OPTIONAL: WEATHERFORECAST (You can delete this for production)
// ---------------------------------------------------------
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// 4. RUN THE APPLICATION
// ---------------------------------------------------------
app.Run();


// 5. TYPE DEFINITIONS
// ---------------------------------------------------------
// All 'record' or 'class' definitions MUST be at the end of the file
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}