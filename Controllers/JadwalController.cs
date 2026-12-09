using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Admin: CRUD. Dosen: hanya melihat jadwalnya sendiri. Mahasiswa: melihat semua jadwal.
[Authorize]
public class JadwalController : Controller
{
    private readonly IJadwalRepository _repo;
    private readonly IDosenRepository _dosen;
    private readonly IMasterMataKuliahRepository _matkul;
    private readonly IRuangRepository _ruang;

    public JadwalController(
        IJadwalRepository repo,
        IDosenRepository dosen,
        IMasterMataKuliahRepository matkul,
        IRuangRepository ruang)
    {
        _repo = repo;
        _dosen = dosen;
        _matkul = matkul;
        _ruang = ruang;
    }

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();

        if (User.IsInRole("Dosen"))
        {
            var nidn = User.FindFirst("Nidn")?.Value;
            data = data.Where(x => x.DosenNidn == nidn);
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x =>
                (x.DosenNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                (x.MataKuliahNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                (x.RuangNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                x.Hari.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        ViewData["Q"] = q;
        return View(data.ToList());
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        IsiDropdown();
        var sekarang = DateTime.Now;
        var mulai = new DateTime(sekarang.Year, sekarang.Month, sekarang.Day, sekarang.Hour, 0, 0).AddHours(1);
        return View(new Jadwal { WaktuMulai = mulai, WaktuSelesai = mulai.AddHours(2) });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Jadwal item)
    {
        Validasi(item);
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Jadwal berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var item = _repo.GetById(id);
        if (item is null) return NotFound();
        IsiDropdown();
        return View(item);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Jadwal item)
    {
        Validasi(item);
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Update(item);
        TempData["Success"] = "Jadwal berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var item = _repo.GetById(id);
        if (item is null) return NotFound();
        return View(item);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _repo.Delete(id);
        TempData["Success"] = "Jadwal berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    // Cek referensi dan bentrok jadwal (dosen yang sama atau ruang yang sama pada waktu beririsan).
    private void Validasi(Jadwal item)
    {
        if (!ModelState.IsValid) return;

        if (_dosen.GetById(item.DosenId!.Value) is null)
            ModelState.AddModelError(nameof(Jadwal.DosenId), "Dosen tidak valid.");
        if (_matkul.GetById(item.MataKuliahId!.Value) is null)
            ModelState.AddModelError(nameof(Jadwal.MataKuliahId), "Mata kuliah tidak valid.");
        if (_ruang.GetById(item.RuangId!.Value) is null)
            ModelState.AddModelError(nameof(Jadwal.RuangId), "Ruang tidak valid.");
        if (!ModelState.IsValid) return;

        var bentrok = _repo.CariBentrok(
            item.DosenId!.Value, item.RuangId!.Value,
            item.WaktuMulai!.Value, item.WaktuSelesai!.Value, item.Id).ToList();

        foreach (var b in bentrok.Where(b => b.DosenId == item.DosenId))
            ModelState.AddModelError(nameof(Jadwal.DosenId),
                $"Dosen sudah punya jadwal yang bentrok: {b.MataKuliahNama} ({b.WaktuMulai:dd/MM/yyyy HH:mm} - {b.WaktuSelesai:HH:mm}).");

        foreach (var b in bentrok.Where(b => b.RuangId == item.RuangId))
            ModelState.AddModelError(nameof(Jadwal.RuangId),
                $"Ruang sudah dipakai: {b.MataKuliahNama} ({b.WaktuMulai:dd/MM/yyyy HH:mm} - {b.WaktuSelesai:HH:mm}).");
    }

    private void IsiDropdown()
    {
        ViewBag.DosenList = new SelectList(_dosen.GetAll(), "Id", "Tampil");
        ViewBag.MatkulList = new SelectList(_matkul.GetAll(), "Id", "Tampil");
        ViewBag.RuangList = new SelectList(_ruang.GetAll(), "Id", "Tampil");
    }
}
