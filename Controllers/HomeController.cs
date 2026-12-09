using Microsoft.AspNetCore.Mvc;
using SistemAkademik.Models;
using SistemAkademik.Repositories;

namespace SistemAkademik.Controllers;

public class HomeController : Controller
{
    private readonly IFakultasRepository _fakultas;
    private readonly IProdiRepository _prodi;
    private readonly IDosenRepository _dosen;
    private readonly IRuangRepository _ruang;
    private readonly IMasterMataKuliahRepository _matkul;
    private readonly IMasterMahasiswaRepository _mahasiswa;
    private readonly IJadwalRepository _jadwal;

    public HomeController(
        IFakultasRepository fakultas,
        IProdiRepository prodi,
        IDosenRepository dosen,
        IRuangRepository ruang,
        IMasterMataKuliahRepository matkul,
        IMasterMahasiswaRepository mahasiswa,
        IJadwalRepository jadwal)
    {
        _fakultas = fakultas;
        _prodi = prodi;
        _dosen = dosen;
        _ruang = ruang;
        _matkul = matkul;
        _mahasiswa = mahasiswa;
        _jadwal = jadwal;
    }

    public IActionResult Index()
    {
        var jadwal = _jadwal.GetAll().ToList();
        if (User.IsInRole("Dosen"))
        {
            var nidn = User.FindFirst("Nidn")?.Value;
            jadwal = jadwal.Where(j => j.DosenNidn == nidn).ToList();
        }

        var vm = new DashboardViewModel
        {
            JumlahFakultas = _fakultas.GetAll().Count(),
            JumlahProdi = _prodi.GetAll().Count(),
            JumlahDosen = _dosen.GetAll().Count(),
            JumlahRuang = _ruang.GetAll().Count(),
            JumlahMataKuliah = _matkul.GetAll().Count(),
            JumlahMahasiswa = _mahasiswa.GetAll().Count(),
            JumlahJadwal = jadwal.Count,
            TotalSks = _matkul.GetAll().Sum(m => m.Sks),
            JadwalTerdekat = jadwal
                .Where(j => j.WaktuSelesai >= DateTime.Now)
                .OrderBy(j => j.WaktuMulai)
                .Take(5)
                .ToList()
        };

        return View(vm);
    }
}
