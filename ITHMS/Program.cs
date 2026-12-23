using ITHMS.Services;
using ITHMS.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<HelpdeskDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("HelpdeskDb")
    )
);


builder.Services.AddControllersWithViews();

// Bearer authentication for remote API clients. MVC keeps its existing session login.
builder.Services.AddAuthentication().AddBearerToken(options =>
{
    options.BearerTokenExpiration = TimeSpan.FromMinutes(30);
});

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


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();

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
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
