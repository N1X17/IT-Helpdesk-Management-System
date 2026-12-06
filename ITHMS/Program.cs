using ITHMS.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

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
builder.Services.AddScoped<TicketSql>();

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
app.MapRazorPages()
    .WithStaticAssets();

app.Run();