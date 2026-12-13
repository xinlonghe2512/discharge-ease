using Microsoft.EntityFrameworkCore;
using DomainLayer.Interface;
using DataSourceLayer.Data;
using DataSourceLayer.Gateway;
using Microsoft.AspNetCore.Authentication.Cookies;
using DataSourceLayer.ExternalAPI;
using DomainLayer.Control;
using DomainLayer.InterfaceToOthers;
using DomainLayer.Utility;

var builder = WebApplication.CreateBuilder(args);

// Add logging services
builder.Services.AddLogging(builder => {
    builder.AddConsole();
    builder.AddDebug();
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
optionsBuilder.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));

builder.Services.AddDbContext<DataContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(option => {
        option.AccessDeniedPath = "/Home/Error";
        option.LoginPath = "/AccountLoginInput/AccountLogin";
        option.LogoutPath = "/AccountLoginInput/AccountLogout";
        option.ExpireTimeSpan = TimeSpan.FromMinutes(15);
    });

var cookiePolicyOptions = new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.Strict,
};

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(15);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// For simulation purpose, the team assumes that the SingpassAPI is a singleton
builder.Services.AddSingleton<SingpassAPI>();

// Dependency Injection for Gateway classes
builder.Services.AddScoped<IAdministratorTDG, AdministratorTDG>();
builder.Services.AddScoped<IDoctorTDG, DoctorTDG>();
builder.Services.AddScoped<INurseTDG, NurseTDG>();
builder.Services.AddScoped<IPatientTDG, PatientTDG>();
builder.Services.AddScoped<IPatientCaregiverTDG, PatientCaregiverTDG>();
builder.Services.AddScoped<IAuditTDG, AuditTDG>();
builder.Services.AddScoped<ISingpassAPIAdapterGateway, SingpassAPIAdapterGateway>();

// Dependency Injection for Control classes
builder.Services.AddTransient<AdministratorManagementControl>();
builder.Services.AddTransient<AccountCredentialControl>();
builder.Services.AddTransient<AccountFactory>();
builder.Services.AddTransient<SingpassControl>();
builder.Services.AddTransient<AccountProfileControl>();

// Dependency Injection for Interface classes that is used by other control classes
builder.Services.AddScoped<IAccountNotificationInfo, AccountNotificationInfoControl>();
builder.Services.AddScoped<IAccountProfileInfo, AccountProfileInfoControl>();
builder.Services.AddScoped<IAuditAdmin, AuditAdminControl>();
builder.Services.AddScoped<IAudit, AuditControl>();
builder.Services.AddScoped<IAccountPasswordGenerator, AccountPasswordGenerator>();
builder.Services.AddScoped<IAuditAdmin, AuditAdminControl>();
builder.Services.AddScoped<ISecurity, Security>();
builder.Services.AddScoped<IDoctorInfo, DoctorInfoControl>();
builder.Services.AddScoped<INurseDashboard, NurseDashboardControl>();
builder.Services.AddScoped<INurseInfo, NurseInfoControl>();
builder.Services.AddScoped<IPatientCaregiverInfo, PatientCaregiverInfoControl>();
builder.Services.AddScoped<IPatientInfo, PatientInfoControl>();

// Signal R (for Singpass Authentication Simulation)
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

// app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=AccountLoginInput}/{action=AccountLogin}/{id?}");

app.MapHub<SingpassAPI>("singpass-hub");

app.Run();
