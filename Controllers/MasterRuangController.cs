using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Data master hanya boleh diakses Admin.
[Authorize(Roles = "Admin")]
public class MasterRuangController : Controller
{
    private readonly IMasterRuangRepository _repo;
    private readonly IRuangRepository _ruangSub;

    public MasterRuangController(IMasterRuangRepository repo, IRuangRepository ruangSub)
    {
        _repo = repo;
        _ruangSub = ruangSub;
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
        return View(new MasterRuang());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MasterRuang item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MasterRuang.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Data Master Ruang berhasil ditambahkan.";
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
    public IActionResult Edit(MasterRuang item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MasterRuang.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Update(item);
        TempData["Success"] = "Data Master Ruang berhasil diperbarui.";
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
        if (_ruangSub.GetByMasterId(id) is not null)
        {
            TempData["Error"] = "Ruang tidak dapat dihapus karena sudah terdaftar di tabel Ruang.";
            return RedirectToAction(nameof(Index));
        }

        _repo.Delete(id);
        TempData["Success"] = "Data Master Ruang berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    private void IsiDropdown()
    {
        // tidak ada dropdown
    }
}
