using Microsoft.AspNetCore.Localization;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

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
app.UseStaticFiles();

// Minification
//app.UseWebMarkupMin();
app.UseCookiePolicy();

app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();

// Habilita el uso datos en el middleware
app.UseSession();

app.UseCors();


app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Login}/{action=InicioLogin}");
});

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

var supportedCultures = new[]
{
                new CultureInfo("es-ES"),
                new CultureInfo("es-SV"),
                new CultureInfo("es-GT"),
                new CultureInfo("es-HN"),
                new CultureInfo("es-NI"),
                new CultureInfo("es-CR"),
                new CultureInfo("es-PA")
            };

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("es-ES"),
    // Formatting numbers, dates, etc.
    SupportedCultures = supportedCultures,
    // UI strings that we have localized.
    SupportedUICultures = supportedCultures
});


app.Run();

