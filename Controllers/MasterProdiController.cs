using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

// Data master hanya boleh diakses Admin.
[Authorize(Roles = "Admin")]
public class MasterProdiController : Controller
{
    private readonly IMasterProdiRepository _repo;
    private readonly IMasterFakultasRepository _fakultas;
    private readonly IMasterDosenRepository _dosen;
    private readonly IMasterMahasiswaRepository _mahasiswa;
    private readonly IMasterMataKuliahRepository _matkul;
    private readonly IProdiRepository _prodiSub;

    public MasterProdiController(IMasterProdiRepository repo, IMasterFakultasRepository fakultas, IMasterDosenRepository dosen, IMasterMahasiswaRepository mahasiswa, IMasterMataKuliahRepository matkul, IProdiRepository prodiSub)
    {
        _repo = repo;
        _fakultas = fakultas;
        _dosen = dosen;
        _mahasiswa = mahasiswa;
        _matkul = matkul;
        _prodiSub = prodiSub;
    }

    public IActionResult Index(string? q)
    {
        var data = _repo.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            data = data.Where(x => x.Kode.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Nama.Contains(q, StringComparison.OrdinalIgnoreCase) || (x.FakultasNama ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        ViewData["Q"] = q;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        IsiDropdown();
        return View(new MasterProdi());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MasterProdi item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MasterProdi.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Add(item);
        TempData["Success"] = "Data Master Prodi berhasil ditambahkan.";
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
    public IActionResult Edit(MasterProdi item)
    {
        if (ModelState.IsValid && _repo.IsDuplicate(item.Kode, item.Id))
            ModelState.AddModelError(nameof(MasterProdi.Kode), "Kode sudah terdaftar");
        if (!ModelState.IsValid)
        {
            IsiDropdown();
            return View(item);
        }

        _repo.Update(item);
        TempData["Success"] = "Data Master Prodi berhasil diperbarui.";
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
        if (_dosen.GetAll().Any(d => d.ProdiId == id) || _mahasiswa.GetAll().Any(m => m.ProdiId == id) || _matkul.GetAll().Any(m => m.ProdiId == id) || _prodiSub.GetByMasterId(id) is not null)
        {
            TempData["Error"] = "Prodi tidak dapat dihapus karena masih dipakai oleh Dosen, Mahasiswa, Mata Kuliah, atau tabel Prodi.";
            return RedirectToAction(nameof(Index));
        }

        _repo.Delete(id);
        TempData["Success"] = "Data Master Prodi berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }

    private void IsiDropdown()
    {
        ViewBag.FakultasList = new SelectList(_fakultas.GetAll(), "Id", "Nama");
    }
}
