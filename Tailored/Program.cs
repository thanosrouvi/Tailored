using Microsoft.Extensions.Configuration;
using Tailored.Views.Data;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Προσθήκη υπηρεσιών στην εφαρμογή
builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // Υποστήριξη session
builder.Services.AddAuthentication("CookieAuth") // Αυθεντικοποίηση
    .AddCookie("CookieAuth", options =>
    {
        options.LoginPath = "/Home/Logpage"; // Αν δεν έχει συνδεθεί, πηγαίνει στη σύνδεση
        options.LogoutPath = "/api/Preference/Logout"; // Διαδρομή αποσύνδεσης
    });
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySqlConn"),
        new MySqlServerVersion(new Version(8, 0, 46)),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null)
    ));

// Ρυθμίσεις JSON για τις κυκλικές αναφορές
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
        options.JsonSerializerOptions.WriteIndented = true; // Προαιρετικό: το JSON διαβάζεται πιο εύκολα από άνθρωπο
    });

// Swagger για την τεκμηρίωση του API (προαιρετικό)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

// Ρυθμίσεις του session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Χρόνος λήξης του session
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Σειρά επεξεργασίας των αιτημάτων HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession(); // Ενεργοποίηση του session
app.UseAuthentication(); // Ενεργοποίηση της αυθεντικοποίησης
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
