using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Hanya Admin yang boleh mengelola data Mahasiswa.
[Authorize(Roles = "Admin")]
public class MahasiswaController : Controller
{
    private readonly IMahasiswaRepository _repo;

    public MahasiswaController(IMahasiswaRepository repo) => _repo = repo;

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x => x.Npm.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Nama.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Jurusan.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Email.Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        ViewData["Q"] = q;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create() => View(new Mahasiswa());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Mahasiswa item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Npm, item.Id))
            ModelState.AddModelError(nameof(Mahasiswa.Npm), "NPM sudah terdaftar");
        if (!ModelState.IsValid) return View(item);

        _repo.Add(item);
        TempData["Success"] = "Data Mahasiswa berhasil ditambahkan.";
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
    public IActionResult Edit(Mahasiswa item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Npm, item.Id))
            ModelState.AddModelError(nameof(Mahasiswa.Npm), "NPM sudah terdaftar");
        if (!ModelState.IsValid) return View(item);

        _repo.Update(item);
        TempData["Success"] = "Data Mahasiswa berhasil diperbarui.";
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
        TempData["Success"] = "Data Mahasiswa berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
