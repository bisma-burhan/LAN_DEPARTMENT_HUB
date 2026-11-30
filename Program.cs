using Microsoft.AspNetCore.Authentication.Cookies;
using LAN_Department_Hub.Services;
using LAN_Department_Hub.DATA;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
    });
builder.Services.AddScoped<DatabaseConnection>();
builder.Services.AddScoped<UserService>();
// Module 2: Department Hierarchy
builder.Services.AddScoped<DepartmentRepository>();
builder.Services.AddScoped<ProgramRepository>();
builder.Services.AddScoped<BatchRepository>();
builder.Services.AddScoped<SectionRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
