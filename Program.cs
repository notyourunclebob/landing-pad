using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using web_application_project_3_notyourunclebob.Areas.Identity.Data;
using web_application_project_3_notyourunclebob.Data;

// Load .env file if it exists (local development only)
if (File.Exists(".env"))
{
    Env.Load();
}

var builder = WebApplication.CreateBuilder(args);

var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

// only used for local dev
// var serverVersion = ServerVersion.AutoDetect(connectionString);

// // db variables for Identity
// builder.Services.AddDbContext<Auth>(options => options.UseMySql(connectionString, serverVersion));

// builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<Auth>();

// // db variables for tblPermalinks
// builder.Services.AddDbContext<PermalinksContext>(options => options.UseMySql(connectionString, serverVersion));

// db variables for Identity
builder.Services.AddDbContext<Auth>(options => options.UseMySql(
    connectionString, new MySqlServerVersion(new Version(8, 0, 0))
    ));

builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<Auth>();

// db variables for tblPermalinks
builder.Services.AddDbContext<PermalinksContext>(options => options.UseMySql(
    connectionString, new MySqlServerVersion(new Version(8, 0, 0))
    ));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
