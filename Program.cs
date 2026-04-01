using SocialGasy.Services;
using SocialGasy.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MongoDB.Driver;
using System.Security.Claims;
using Microsoft.AspNetCore.Localization;
using System.Globalization; 

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURATION MONGODB ---
string connectionString = "mongodb+srv://diary:diary1234@cluster0.q60ysss.mongodb.net/?retryWrites=true&w=majority";
string databaseName = "SocialGasyDb";

var mongoClient = new MongoClient(connectionString);
var database = mongoClient.GetDatabase(databaseName);

builder.Services.AddSingleton<IMongoClient>(mongoClient);
builder.Services.AddScoped<IMongoDatabase>(sp => database);

// --- 2. REGISTRATION NY COLLECTIONS ---
builder.Services.AddScoped<IMongoCollection<User>>(sp => 
    database.GetCollection<User>("Users")); 

builder.Services.AddScoped<IMongoCollection<Campaign>>(sp => 
    database.GetCollection<Campaign>("Campaigns"));

builder.Services.AddScoped<IMongoCollection<Citizen>>(sp => 
    database.GetCollection<Citizen>("Citizens"));

// --- 3. SERVICES  ---
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources"); 

builder.Services.AddControllersWithViews()
    .AddViewLocalization(Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 
builder.Services.AddSingleton<QRCodeService>();

// --- 4. AUTHENTICATION ---
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
    options.AccessDeniedPath = "/Auth/AccessDenied";
    options.Cookie.Name = "SocialGasyAuth";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; 
    options.Cookie.SameSite = SameSiteMode.Lax; 
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true; 
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ItyNoKeySecretBeIndrindraHoAnnySocialGasy2026")),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role
    };
});

// --- 5. AUTHORIZATION POLICIES ---
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireAgent", policy => policy.RequireRole("Agent"));
});

var app = builder.Build();

// --- 6. MIDDLEWARE LOCALIsATION ---
var supportedCultures = new[] {
    new CultureInfo("mg"),
    new CultureInfo("fr")
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("mg"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

// --- 7. MIDDLEWARE ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCookiePolicy(); 

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
    
app.MapControllers(); 

app.Run();