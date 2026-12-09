using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Data master hanya boleh diakses Admin.
[Authorize(Roles = "Admin")]
public class MasterMahasiswaController : Controller
{
    private readonly IMasterMahasiswaRepository _repo;
    private readonly IMasterProdiRepository _prodi;

    public MasterMahasiswaController(IMasterMahasiswaRepository repo, IMasterProdiRepository prodi)
    {
        _repo = repo;
        _prodi = prodi;
    }

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x => x.Npm.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Nama.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Email.Contains(q, StringComparison.OrdinalIgnoreCase) || (x.ProdiNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) || (x.FakultasNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        ViewData["Q"] = q;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        IsiDropdown();
        return View(new MasterMahasiswa());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MasterMahasiswa item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Npm, item.Id))
            ModelState.AddModelError(nameof(MasterMahasiswa.Npm), "NPM sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Data Master Mahasiswa berhasil ditambahkan.";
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
    public IActionResult Edit(MasterMahasiswa item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Npm, item.Id))
            ModelState.AddModelError(nameof(MasterMahasiswa.Npm), "NPM sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Update(item);
        TempData["Success"] = "Data Master Mahasiswa berhasil diperbarui.";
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
        TempData["Success"] = "Data Master Mahasiswa berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    private void IsiDropdown()
    {
        ViewBag.ProdiList = new SelectList(_prodi.GetAll(), "Id", "Nama");
    }
}
