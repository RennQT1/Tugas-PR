using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Semua pengguna yang sudah masuk boleh melihat daftar; hanya Admin yang boleh mendaftarkan/menghapus.
[Authorize]
public class RuangController : Controller
{
    private readonly IRuangRepository _repo;
    private readonly IMasterRuangRepository _master;
    private readonly IJadwalRepository _jadwal;

    public RuangController(IRuangRepository repo, IMasterRuangRepository master, IJadwalRepository jadwal)
    {
        _repo = repo;
        _master = master;
        _jadwal = jadwal;
    }

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x => (x.Kode ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) || (x.Nama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        ViewData["Q"] = q;
        return View(data);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        IsiDropdown();
        return View(new Ruang());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Ruang item)
    {
        if (ModelState.IsValid)
        {
            var master = _master.GetById(item.MasterRuangId!.Value);
            if (master is null)
                ModelState.AddModelError(nameof(Ruang.MasterRuangId), "Data master tidak ditemukan.");
            else if (_repo.GetByMasterId(master.Id) is not null)
                ModelState.AddModelError(nameof(Ruang.MasterRuangId), "Data ini sudah terdaftar.");

        }
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Data Ruang berhasil didaftarkan.";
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
        var item = _repo.GetById(id);
        if (item is null) return NotFound();

        if (_jadwal.GetAll().Any(j => j.RuangId == item.Id))
        {
            TempData["Error"] = "Ruang tidak dapat dihapus karena sudah dipakai di Jadwal.";
            return RedirectToAction(nameof(Index));
        }

        _repo.Delete(id);
        TempData["Success"] = "Data Ruang berhasil dihapus dari tabel.";
        return RedirectToAction(nameof(Index));
    }

    // Hanya data master yang boleh dipilih (belum terdaftar dan induknya sudah terdaftar).
    private void IsiDropdown()
    {
        ViewBag.MasterList = new SelectList(_master.GetAll().Where(m => _repo.GetByMasterId(m.Id) is null), "Id", "Tampil");
    }
}
