using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using SistemAkademik.Data;
using SistemAkademik.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Login berbasis cookie (tanpa package tambahan).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// Semua halaman wajib login, kecuali yang diberi [AllowAnonymous] (AccountController).
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Saklar sumber data (appsettings.json -> "UseDatabase"):
//   true  = Fase 2, data dari PostgreSQL lewat Dapper
//   false = Fase 1, data statis di memori
if (builder.Configuration.GetValue<bool>("UseDatabase"))
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "ConnectionStrings:DefaultConnection belum diatur di appsettings.json");

    builder.Services.AddSingleton<IDbConnectionFactory>(new NpgsqlConnectionFactory(connectionString));
    builder.Services.AddScoped<IDosenRepository, DosenDapperRepository>();
    builder.Services.AddScoped<IFakultasRepository, FakultasDapperRepository>();
    builder.Services.AddScoped<IProdiRepository, ProdiDapperRepository>();
    builder.Services.AddScoped<IRuangRepository, RuangDapperRepository>();
    builder.Services.AddScoped<IMasterFakultasRepository, MasterFakultasDapperRepository>();
    builder.Services.AddScoped<IMasterProdiRepository, MasterProdiDapperRepository>();
    builder.Services.AddScoped<IMasterDosenRepository, MasterDosenDapperRepository>();
    builder.Services.AddScoped<IMasterRuangRepository, MasterRuangDapperRepository>();
    builder.Services.AddScoped<IMasterMahasiswaRepository, MasterMahasiswaDapperRepository>();
    builder.Services.AddScoped<IMasterMataKuliahRepository, MasterMataKuliahDapperRepository>();
    builder.Services.AddScoped<IJadwalRepository, JadwalDapperRepository>();
}
else
{
    // Singleton agar data statis tidak hilang antar request.
    builder.Services.AddSingleton<IDosenRepository, DosenStaticRepository>();
    builder.Services.AddSingleton<IFakultasRepository, FakultasStaticRepository>();
    builder.Services.AddSingleton<IProdiRepository, ProdiStaticRepository>();
    builder.Services.AddSingleton<IRuangRepository, RuangStaticRepository>();
    builder.Services.AddSingleton<IMasterFakultasRepository, MasterFakultasStaticRepository>();
    builder.Services.AddSingleton<IMasterProdiRepository, MasterProdiStaticRepository>();
    builder.Services.AddSingleton<IMasterDosenRepository, MasterDosenStaticRepository>();
    builder.Services.AddSingleton<IMasterRuangRepository, MasterRuangStaticRepository>();
    builder.Services.AddSingleton<IMasterMahasiswaRepository, MasterMahasiswaStaticRepository>();
    builder.Services.AddSingleton<IMasterMataKuliahRepository, MasterMataKuliahStaticRepository>();
    builder.Services.AddSingleton<IJadwalRepository, JadwalStaticRepository>();
}

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
