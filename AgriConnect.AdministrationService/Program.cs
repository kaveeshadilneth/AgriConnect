using AgriConnect.AdministrationService.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "AgriConnect.Admin.Auth";
    });

builder.Services.AddAuthorization();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient("FarmerService", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ServiceUrls:FarmerService"]!);
})
.ConfigurePrimaryHttpMessageHandler(() =>
    new HttpClientHandler { UseCookies = false });

builder.Services.AddHttpClient("SupplierService", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ServiceUrls:SupplierService"]!);
})
.ConfigurePrimaryHttpMessageHandler(() =>
    new HttpClientHandler { UseCookies = false });

builder.Services.AddHttpClient("OfficerService", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ServiceUrls:OfficerService"]!);
})
.ConfigurePrimaryHttpMessageHandler(() =>
    new HttpClientHandler { UseCookies = false });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DbInitializer.SeedAsync(
        dbContext, app.Configuration);

    app.MapOpenApi();

    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();