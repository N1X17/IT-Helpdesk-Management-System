using ITHMS.Remote.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews()
    .AddCookieTempDataProvider(options => options.Cookie.Name = ".ITHMS.Remote.TempData");
builder.Services.AddAntiforgery(options => options.Cookie.Name = ".ITHMS.Remote.Antiforgery");
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = ".ITHMS.Remote.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});
builder.Services.AddHttpClient<HelpdeskApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["HelpdeskApi:BaseUrl"]!);
    client.Timeout = TimeSpan.FromSeconds(15);
});

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapControllerRoute("default", "{controller=Tickets}/{action=Index}/{id?}");
app.Run();
