using Microsoft.EntityFrameworkCore;
using ClinicApp.DataAccess;
using Microsoft.AspNetCore.Identity;
using ClinicApp.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

string connStr = builder.Configuration.GetConnectionString("FinalExamDb");
builder.Services.AddDbContext<ClinicScheduleDbContext>(options => options.UseSqlServer(connStr));

builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireNonAlphanumeric = true; // Ensures a special character is required
})
   .AddEntityFrameworkStores<ClinicScheduleDbContext>()
        .AddDefaultTokenProviders();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
using (var scope = scopeFactory.CreateScope())
{
    await ClinicScheduleDbContext.CreateAdminUser(scope.ServiceProvider);
    
    // Test database connection
    await TestDatabaseConnection();
}

app.Run();

// Test database connection method
static async Task TestDatabaseConnection()
{
    Console.WriteLine("Testing Database Connection...");
    
    var optionsBuilder = new DbContextOptionsBuilder<ClinicScheduleDbContext>();
    optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ClinicScheduleDb;Trusted_Connection=true;MultipleActiveResultSets=true");
    
    using var context = new ClinicScheduleDbContext(optionsBuilder.Options);
    
    try
    {
        // Test connection
        var canConnect = await context.Database.CanConnectAsync();
        Console.WriteLine($"Database connection: {canConnect}");
        
        if (canConnect)
        {
            // Check schedules
            var schedules = await context.Schedules.ToListAsync();
            Console.WriteLine($"Found {schedules.Count} schedules:");
            foreach (var schedule in schedules)
            {
                Console.WriteLine($"- {schedule.Name} (ID: {schedule.ScheduleId})");
            }
            
            // Check clinicians
            var clinicians = await context.Clinicians.ToListAsync();
            Console.WriteLine($"Found {clinicians.Count} clinicians:");
            foreach (var clinician in clinicians)
            {
                Console.WriteLine($"- {clinician.FirstName} {clinician.LastName} ({clinician.Specialty})");
            }
            
            // Check appointments
            var appointments = await context.Appointments.ToListAsync();
            Console.WriteLine($"Found {appointments.Count} appointments");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
