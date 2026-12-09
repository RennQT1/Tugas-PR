using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class MasterMahasiswaStaticRepository : IMasterMahasiswaRepository
{
    private readonly IMasterProdiRepository _prodi;

    public MasterMahasiswaStaticRepository(IMasterProdiRepository prodi) => _prodi = prodi;

    private readonly List<MasterMahasiswa> _data = new()
    {
        new MasterMahasiswa { Id = 1, Npm = "50424001", Nama = "Rina Putri", Email = "rina.putri@student.kampus.ac.id", ProdiId = 1 },
        new MasterMahasiswa { Id = 2, Npm = "50424002", Nama = "Dimas Pratama", Email = "dimas.pratama@student.kampus.ac.id", ProdiId = 2 },
        new MasterMahasiswa { Id = 3, Npm = "50424003", Nama = "Salsa Nabila", Email = "salsa.nabila@student.kampus.ac.id", ProdiId = 1 },
    };

    private int _nextId = 4;

    public IEnumerable<MasterMahasiswa> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public MasterMahasiswa? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public void Add(MasterMahasiswa item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(MasterMahasiswa item)
    {
        var existing = _data.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null) return;
        existing.Npm = item.Npm;
        existing.Nama = item.Nama;
        existing.Email = item.Email;
        existing.ProdiId = item.ProdiId;
    }

    public void Delete(int id)
    {
        var existing = _data.FirstOrDefault(x => x.Id == id);
        if (existing is not null) _data.Remove(existing);
    }

    public bool IsDuplicate(string key, int id) =>
        _data.Any(x => x.Npm.Equals(key, StringComparison.OrdinalIgnoreCase) && x.Id != id);

    // Mengisi nama relasi untuk tampilan daftar.
    private MasterMahasiswa Isi(MasterMahasiswa x)
    {
        var p = _prodi.GetById(x.ProdiId ?? 0);
        x.ProdiNama = p?.Nama ?? "-";
        x.FakultasNama = p?.FakultasNama ?? "-";
        return x;
    }
}
