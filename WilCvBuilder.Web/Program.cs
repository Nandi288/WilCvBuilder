using Microsoft.EntityFrameworkCore;
using WilCvBuilder.Web.Data;
using Microsoft.AspNetCore.Identity;
using WilCvBuilder.Web.Models;
using WilCvBuilder.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string"
        + " 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddHttpClient<IGitHubService, GitHubService>(client =>
{
    client.BaseAddress = new Uri("https://api.github.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
    client.DefaultRequestHeaders.Add("User-Agent", "WilCvBuilder");
    client.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json");
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
   {
       //Password Policy
       options.Password.RequiredLength = 10;
       options.Password.RequireDigit = true;
       options.Password.RequireUppercase = true;
       options.Password.RequireLowercase = true;
       options.Password.RequireNonAlphanumeric = true;

       //  Email requirement
       options.User.RequireUniqueEmail = true;


       //Lockout if password is incorrect ( repeated wrong passwords)
       options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
       options.Lockout.MaxFailedAccessAttempts = 5;
       options.Lockout.AllowedForNewUsers = true;

   })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
options.LoginPath = "/Account/Login";   // keep the normal pages working

options.Events.OnRedirectToLogin = context =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    else
        context.Response.Redirect(context.RedirectUri);
    return Task.CompletedTask;
};

options.Events.OnRedirectToAccessDenied = context =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
    else
        context.Response.Redirect(context.RedirectUri);
    return Task.CompletedTask;
};
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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

app.Run();
