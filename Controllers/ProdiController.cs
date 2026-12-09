using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Semua pengguna yang sudah masuk boleh melihat daftar; hanya Admin yang boleh mendaftarkan/menghapus.
[Authorize]
public class ProdiController : Controller
{
    private readonly IProdiRepository _repo;
    private readonly IMasterProdiRepository _master;
    private readonly IFakultasRepository _fakultas;
    private readonly IDosenRepository _dosen;

    public ProdiController(IProdiRepository repo, IMasterProdiRepository master, IFakultasRepository fakultas, IDosenRepository dosen)
    {
        _repo = repo;
        _master = master;
        _fakultas = fakultas;
        _dosen = dosen;
    }

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x => (x.Kode ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) || (x.Nama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) || (x.Jenjang ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) || (x.FakultasNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        ViewData["Q"] = q;
        return View(data);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        IsiDropdown();
        return View(new Prodi());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Prodi item)
    {
        if (ModelState.IsValid)
        {
            var master = _master.GetById(item.MasterProdiId!.Value);
            if (master is null)
                ModelState.AddModelError(nameof(Prodi.MasterProdiId), "Data master tidak ditemukan.");
            else if (_repo.GetByMasterId(master.Id) is not null)
                ModelState.AddModelError(nameof(Prodi.MasterProdiId), "Data ini sudah terdaftar.");
            else if (_fakultas.GetByMasterId(master.FakultasId ?? 0) is null)
                ModelState.AddModelError(nameof(Prodi.MasterProdiId), "Fakultas dari prodi ini belum terdaftar di tabel Fakultas.");
        }
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Data Prodi berhasil didaftarkan.";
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

        if (_dosen.GetAll().Any(d => d.MasterProdiId == item.MasterProdiId))
        {
            TempData["Error"] = "Prodi tidak dapat dihapus karena masih dipakai oleh Dosen.";
            return RedirectToAction(nameof(Index));
        }

        _repo.Delete(id);
        TempData["Success"] = "Data Prodi berhasil dihapus dari tabel.";
        return RedirectToAction(nameof(Index));
    }

    // Hanya data master yang boleh dipilih (belum terdaftar dan induknya sudah terdaftar).
    private void IsiDropdown()
    {
        ViewBag.MasterList = new SelectList(_master.GetAll().Where(m => _repo.GetByMasterId(m.Id) is null && _fakultas.GetByMasterId(m.FakultasId ?? 0) is not null), "Id", "Tampil");
    }
}
