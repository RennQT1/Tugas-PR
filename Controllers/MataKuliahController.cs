using Microsoft.AspNetCore.Mvc;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

public class MataKuliahController : Controller
{
    private readonly IMataKuliahRepository _repo;

    public MataKuliahController(IMataKuliahRepository repo) => _repo = repo;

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
    public IActionResult Create() => View(new MataKuliah());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MataKuliah item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MataKuliah.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid) return View(item);

        _repo.Add(item);
        TempData["Success"] = "Data Mata Kuliah berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var item = _repo.GetById(id);
        if (item is null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(MataKuliah item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MataKuliah.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid) return View(item);

        _repo.Update(item);
        TempData["Success"] = "Data Mata Kuliah berhasil diperbarui.";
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
        _repo.Delete(id);
        TempData["Success"] = "Data Mata Kuliah berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
