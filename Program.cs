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

// --- MONGODB CONFIGURATION ---
var mongoUri = Environment.GetEnvironmentVariable("MONGODB_URI") 
    ?? "mongodb+srv://diary:diary1234@cluster0.q60ysss.mongodb.net/?retryWrites=true&w=majority";
var dbName = "SocialGasyDb";

var mongoClient = new MongoClient(mongoUri);
var database = mongoClient.GetDatabase(dbName);

builder.Services.AddSingleton<IMongoClient>(mongoClient);
builder.Services.AddScoped<IMongoDatabase>(sp => database);

// --- COLLECTIONS REGISTRATION ---
builder.Services.AddScoped<IMongoCollection<User>>(sp => 
    database.GetCollection<User>("Users")); 

builder.Services.AddScoped<IMongoCollection<Campaign>>(sp => 
    database.GetCollection<Campaign>("Campaigns"));

builder.Services.AddScoped<IMongoCollection<Citizen>>(sp => 
    database.GetCollection<Citizen>("Citizens"));

// --- CORE SERVICES ---
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources"); 

builder.Services.AddControllersWithViews()
    .AddViewLocalization(Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 
builder.Services.AddSingleton<QRCodeService>();

// --- AUTHENTICATION ---
var jwtKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") 
    ?? "ItyNoKeySecretBeIndrindraHoAnnySocialGasy2026";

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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role
    };
});

// --- AUTHORIZATION ---
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireAgent", policy => policy.RequireRole("Agent"));
});

var app = builder.Build();

// --- LOCALIZATION MIDDLEWARE ---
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

// --- MIDDLEWARE PIPELINE ---
app.UseSwagger();
app.UseSwaggerUI(); 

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

// --- RENDER PORT BINDING ---
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://0.0.0.0:{port}");

app.Run();