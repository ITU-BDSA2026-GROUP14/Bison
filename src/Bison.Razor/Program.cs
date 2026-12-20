using Bison.Razor;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Infrastructure.Data;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Services;
using Bison.Core.Interfaces;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Environment.GetEnvironmentVariable("BISONDBPATH") ?? Path.Combine(Path.GetTempPath(), "bison.db");

// Configs for Identity users 
builder.Services.AddDefaultIdentity<Author>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequiredLength = 6;
    options.Lockout.AllowedForNewUsers = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
})
.AddEntityFrameworkStores<BisonDBContext>();

builder.Services.AddAuthentication().AddGitHub(options =>
{
    // set key and screct
    options.ClientId = builder.Configuration["Authentication:GitHub:ClientId"]!;
    options.ClientSecret =
    builder.Configuration["Authentication:GitHub:ClientSecret"]!;

    // redirects to login if user cancled during OAuth authentication
    options.AccessDeniedPath = "/Identity/Account/Login";
});

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<BisonDBContext>(options => options.UseSqlite($"Data Source={dbPath}"));

//Repositorys
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IImageRepository, ImageRepository>();
builder.Services.AddScoped<ITaxonRepository, TaxonRepository>();

//Services
builder.Services.AddScoped<IFilterService, FilterService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<IPostService, PostService>();

//Http Clients
builder.Services.AddHttpClient<ISoundRepository, SoundRepository>(client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Bison/1.0 (ITU student project)");
});
builder.Services.AddMemoryCache();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BisonDBContext>();
    context.Database.EnsureCreated();
    DbInitializer.SeedDatabase(context); //seed the database 
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.Run();

public partial class Program { };
