using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using web_application_project_3_notyourunclebob.Areas.Identity.Data;
using web_application_project_3_notyourunclebob.Data;

Env.Load();

var connectionString = Env.GetString("CONNECTION_STRING");

var serverVersion = ServerVersion.AutoDetect(connectionString);

var builder = WebApplication.CreateBuilder(args);

// db variables for Identity
builder.Services.AddDbContext<Auth>(options => options.UseMySql(connectionString, serverVersion));

builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<Auth>();

// db variables for tblPermalinks
builder.Services.AddDbContext<PermalinksContext>(options =>
{
    options.UseMySql(
        Env.GetString("CONNECTION_STRING"),
        ServerVersion.AutoDetect(Env.GetString("CONNECTION_STRING"))
    );
});

// db variables for tblCategories
builder.Services.AddDbContext<CategoriesContext>(options =>
{
    options.UseMySql(
        Env.GetString("CONNECTION_STRING"),
        ServerVersion.AutoDetect(Env.GetString("CONNECTION_STRING"))
    );
});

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
