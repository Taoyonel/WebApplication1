
using SkillHub.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();   // lets us remember who is logged in

// Add DbContext for SQLite
builder.Services.AddDbContext<SkillHubContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=SkillHub.db"));

var app = builder.Build();

// Seed the database with sample data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SkillHubContext>();
    context.Database.EnsureCreated();
    DatabaseSeeder.SeedDatabase(context);
}

DataStore.LoadSampleData();      // Keep for in-memory reference if needed

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
