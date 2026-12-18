using ITHMS.Services;
using ITHMS.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<HelpdeskDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("HelpdeskDb")
    )
);


builder.Services.AddRazorPages();

builder.Services.AddControllersWithViews();

//Session state
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

//Cache state
builder.Services.AddMemoryCache();

//Application state 
builder.Services.AddSingleton<HelpdeskAppState>();

//SQL helper used by Admin and Technician pages


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();

app.MapControllerRoute(
    name: "employeeMvc",
    pattern: "mvc/Employee/{action=Dashboard}/{id?}",
    defaults: new { controller = "Employee" });

app.MapControllerRoute(
    name: "adminMvc",
    pattern: "mvc/Admin/{action=Dashboard}/{id?}",
    defaults: new { controller = "Admin" });
app.MapControllerRoute(
    name: "technicianMvc",
    pattern: "mvc/Technician/{action=Dashboard}/{id?}",
    defaults: new { controller = "Technician" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tickets}/{action=Index}/{id?}");
app.Run();