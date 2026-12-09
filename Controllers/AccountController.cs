using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private const string PlaceholderPassword = "GANTI_PASSWORD_ADMIN";

    private readonly IDosenRepository _dosen;
    private readonly IConfiguration _config;

    public AccountController(IDosenRepository dosen, IConfiguration config)
    {
        _dosen = dosen;
        _config = config;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginAdmin(string? password)
    {
        var expected = _config["Auth:AdminPassword"];
        if (string.IsNullOrWhiteSpace(expected) || expected == PlaceholderPassword)
            return TampilkanError("Admin", "Password admin belum diatur di appsettings.json (Auth:AdminPassword).");

        if (string.IsNullOrEmpty(password) || !SamaAman(password, expected))
            return TampilkanError("Admin", "Password salah.");

        await MasukAsync("Administrator", "Admin");
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginDosen(string? nidn)
    {
        if (string.IsNullOrWhiteSpace(nidn))
            return TampilkanError("Dosen", "NIDN wajib diisi.");

        var dosen = _dosen.GetByNidn(nidn.Trim());
        if (dosen is null)
            return TampilkanError("Dosen", "NIDN tidak terdaftar.");

        await MasukAsync(dosen.Nama ?? "Dosen", "Dosen", new Claim("Nidn", dosen.Nidn ?? nidn.Trim()));
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginMahasiswa()
    {
        await MasukAsync("Mahasiswa", "Mahasiswa");
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private IActionResult TampilkanError(string role, string pesan)
    {
        ViewData["ErrorRole"] = role;
        ViewData["Error"] = pesan;
        return View("Login");
    }

    private async Task MasukAsync(string nama, string role, params Claim[] tambahan)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, nama),
            new(ClaimTypes.Role, role)
        };
        claims.AddRange(tambahan);

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = false });
    }

    // Perbandingan password dengan waktu konstan.
    private static bool SamaAman(string a, string b)
    {
        var ha = SHA256.HashData(Encoding.UTF8.GetBytes(a));
        var hb = SHA256.HashData(Encoding.UTF8.GetBytes(b));
        return CryptographicOperations.FixedTimeEquals(ha, hb);
    }
}
