using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Data master hanya boleh diakses Admin.
[Authorize(Roles = "Admin")]
public class MasterDosenController : Controller
{
    private readonly IMasterDosenRepository _repo;
    private readonly IMasterProdiRepository _prodi;
    private readonly IDosenRepository _dosenSub;

    public MasterDosenController(IMasterDosenRepository repo, IMasterProdiRepository prodi, IDosenRepository dosenSub)
    {
        _repo = repo;
        _prodi = prodi;
        _dosenSub = dosenSub;
    }

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x => x.Nidn.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Nama.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Email.Contains(q, StringComparison.OrdinalIgnoreCase) || (x.ProdiNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) || (x.FakultasNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        ViewData["Q"] = q;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        IsiDropdown();
        return View(new MasterDosen());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MasterDosen item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Nidn, item.Id))
            ModelState.AddModelError(nameof(MasterDosen.Nidn), "NIDN sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Data Master Dosen berhasil ditambahkan.";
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
    public IActionResult Edit(MasterDosen item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Nidn, item.Id))
            ModelState.AddModelError(nameof(MasterDosen.Nidn), "NIDN sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Update(item);
        TempData["Success"] = "Data Master Dosen berhasil diperbarui.";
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
        if (_dosenSub.GetByMasterId(id) is not null)
        {
            TempData["Error"] = "Dosen tidak dapat dihapus karena sudah terdaftar di tabel Dosen.";
            return RedirectToAction(nameof(Index));
        }

        _repo.Delete(id);
        TempData["Success"] = "Data Master Dosen berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    private void IsiDropdown()
    {
        ViewBag.ProdiList = new SelectList(_prodi.GetAll(), "Id", "Nama");
    }
}
