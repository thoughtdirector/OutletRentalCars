using OutletRentalCars.API.Middleware;
using OutletRentalCars.Application;
using OutletRentalCars.Infrastructure;
using OutletRentalCars.Infrastructure.Seeding;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Outlet Rental Cars API",
        Version = "v1",
        Description = "RESTful API for vehicle search and reservation management. " +
                      "This API allows users to search for available vehicles based on location and date range, " +
                      "and create reservations for vehicle rentals."
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
var app = builder.Build();
using (IServiceScope scope = app.Services.CreateScope())
{
    IServiceProvider services = scope.ServiceProvider;
    try
    {
        MongoDbSeeder mongoSeeder = services.GetRequiredService<MongoDbSeeder>();
        await mongoSeeder.SeedAsync();
        MySqlSeeder mySqlSeeder = services.GetRequiredService<MySqlSeeder>();
        await mySqlSeeder.SeedAsync();
    }
    catch (Exception ex)
    {
        ILogger<Program> logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database");
    }
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Outlet Rental Cars API v1");
    });
}
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();