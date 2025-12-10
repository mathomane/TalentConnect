using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;
using WeCareWebApis.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<WeCareDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Handle circular references
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        // Optional: Make property names camelCase for consistency
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Add dependency injection for services and Interfaces
builder.Services.AddTransient<IWorkerService, WorkerService>();
builder.Services.AddTransient<IRatingService, RatingService>();
builder.Services.AddTransient<IReviewService, ReviewService>();
builder.Services.AddTransient<ICommentService, CommentService>();
builder.Services.AddTransient<IBookingService, BookingService>();
builder.Services.AddTransient<IJobApplicationService, JobApplicationService>();
builder.Services.AddTransient<IJobService, JobService>();
builder.Services.AddTransient<ICustomerService, CustomerService>();
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IGeoSpatialService, GeoSpatialService>();

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<WeCareDbContext>();
        // Ensure database is created
        context.Database.EnsureCreated();
        // Or use migrations: context.Database.Migrate();
        //context.Database.Migrate();
        // Seed data
        context.SeedData();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
