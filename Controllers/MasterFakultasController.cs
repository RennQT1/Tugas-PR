using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Data master hanya boleh diakses Admin.
[Authorize(Roles = "Admin")]
public class MasterFakultasController : Controller
{
    private readonly IMasterFakultasRepository _repo;
    private readonly IMasterProdiRepository _masterProdi;
    private readonly IFakultasRepository _fakultasSub;

    public MasterFakultasController(IMasterFakultasRepository repo, IMasterProdiRepository masterProdi, IFakultasRepository fakultasSub)
    {
        _repo = repo;
        _masterProdi = masterProdi;
        _fakultasSub = fakultasSub;
    }

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x => x.Kode.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Nama.Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        ViewData["Q"] = q;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        IsiDropdown();
        return View(new MasterFakultas());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MasterFakultas item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MasterFakultas.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Data Master Fakultas berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var item = _repo.GetById(id);
        if (item is null) return NotFound();
        IsiDropdown();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(MasterFakultas item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MasterFakultas.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Update(item);
        TempData["Success"] = "Data Master Fakultas berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var item = _repo.GetById(id);
        if (item is null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (_masterProdi.GetAll().Any(p => p.FakultasId == id) || _fakultasSub.GetByMasterId(id) is not null)
        {
            TempData["Error"] = "Fakultas tidak dapat dihapus karena masih dipakai oleh Prodi atau tabel Fakultas.";
            return RedirectToAction(nameof(Index));
        }

        _repo.Delete(id);
        TempData["Success"] = "Data Master Fakultas berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    private void IsiDropdown()
    {
        // tidak ada dropdown
    }
}
