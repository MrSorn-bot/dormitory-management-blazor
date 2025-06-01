global using ProjectBlazor.Data;
global using Microsoft.EntityFrameworkCore;
global using ProjectBlazor.Repository.IRepository;
global using ProjectBlazor.Utility;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using ProjectBlazor.Components;
using ProjectBlazor.Components.Account;
using ProjectBlazor.Repository;
using Microsoft.AspNetCore.Http.Features;
using ProjectBlazor.Services;
using Stripe;
using DinkToPdf;
using DinkToPdf.Contracts;
using System.Runtime.Loader;

// ???? native library ?????? DinkToPdf
var context = new CustomAssemblyLoadContext();
var libPath = Path.Combine(AppContext.BaseDirectory, "libwkhtmltox.dll");
context.LoadUnmanagedLibrary(libPath); // ???? path ???????????????

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

// Register DinkToPdf
builder.Services.AddSingleton<IConverter>(new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<MonthlyBillPdfService>();

// Repositories
builder.Services.AddScoped<RoomTypeRepository>();
builder.Services.AddScoped<RoomRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<FloorRepository>();
builder.Services.AddScoped<BuildingRepository>();
builder.Services.AddScoped<RoomRentalRepository>();
builder.Services.AddScoped<MonthlyBillRepository>();
builder.Services.AddScoped<RentalRequestRepository>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ReportRepository>();

builder.Services.AddServerSideBlazor()
    .AddHubOptions(options =>
    {
        options.ClientTimeoutInterval = TimeSpan.FromMinutes(10);
        options.KeepAliveInterval = TimeSpan.FromSeconds(30);
        options.MaximumReceiveMessageSize = 1024 * 1024 * 100; // 100MB
    });

// Configure large file upload
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = long.MaxValue;
});

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = long.MaxValue;
});

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Identity with Role support
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

// Email sender (noop for development)
builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Stripe config
StripeConfiguration.ApiKey = builder.Configuration.GetSection("StripeApiKey").Value;

app.UsePathBase("/cs67/blazor/s16/ProjectBlazor");


// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseStaticFiles(); // ✅ สำคัญมาก!

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Identity endpoints
app.MapAdditionalIdentityEndpoints();

app.Run();
