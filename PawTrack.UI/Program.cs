using PawTrack.DAL;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = new AppDbContext();
    db.Database.EnsureCreated();
}

app.UseStaticFiles();
app.UseRouting();
app.UseDeveloperExceptionPage();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
