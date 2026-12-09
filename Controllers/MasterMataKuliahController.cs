using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Data master hanya boleh diakses Admin.
[Authorize(Roles = "Admin")]
public class MasterMataKuliahController : Controller
{
    private readonly IMasterMataKuliahRepository _repo;
    private readonly IMasterProdiRepository _prodi;
    private readonly IJadwalRepository _jadwal;

    public MasterMataKuliahController(IMasterMataKuliahRepository repo, IMasterProdiRepository prodi, IJadwalRepository jadwal)
    {
        _repo = repo;
        _prodi = prodi;
        _jadwal = jadwal;
    }

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x => x.Kode.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Nama.Contains(q, StringComparison.OrdinalIgnoreCase) || (x.ProdiNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        ViewData["Q"] = q;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        IsiDropdown();
        return View(new MasterMataKuliah());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MasterMataKuliah item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MasterMataKuliah.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Data Master Mata Kuliah berhasil ditambahkan.";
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
    public IActionResult Edit(MasterMataKuliah item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MasterMataKuliah.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Update(item);
        TempData["Success"] = "Data Master Mata Kuliah berhasil diperbarui.";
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
        if (_jadwal.GetAll().Any(j => j.MataKuliahId == id))
        {
            TempData["Error"] = "Mata kuliah tidak dapat dihapus karena sudah dipakai di Jadwal.";
            return RedirectToAction(nameof(Index));
        }

        _repo.Delete(id);
        TempData["Success"] = "Data Master Mata Kuliah berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    private void IsiDropdown()
    {
        ViewBag.ProdiList = new SelectList(_prodi.GetAll(), "Id", "Nama");
    }
}
