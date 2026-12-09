using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class MahasiswaStaticRepository : IMahasiswaRepository
{
    private readonly List<Mahasiswa> _data = new()
    {
        new Mahasiswa { Id = 1, Npm = "50424001", Nama = "Rina Putri", Jurusan = "Teknik Informatika", Email = "rina.putri@student.kampus.ac.id" },
        new Mahasiswa { Id = 2, Npm = "50424002", Nama = "Dimas Pratama", Jurusan = "Sistem Informasi", Email = "dimas.pratama@student.kampus.ac.id" },
        new Mahasiswa { Id = 3, Npm = "50424003", Nama = "Salsa Nabila", Jurusan = "Teknik Informatika", Email = "salsa.nabila@student.kampus.ac.id" },
    };

    private int _nextId = 4;

    public IEnumerable<Mahasiswa> GetAll() => _data.OrderBy(x => x.Id);

    public Mahasiswa? GetById(int id) => _data.FirstOrDefault(x => x.Id == id);

    public void Add(Mahasiswa item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(Mahasiswa item)
    {
        var existing = GetById(item.Id);
        if (existing is null) return;
        existing.Npm = item.Npm;
        existing.Nama = item.Nama;
        existing.Jurusan = item.Jurusan;
        existing.Email = item.Email;
    }

    public void Delete(int id)
    {
        var existing = GetById(id);
        if (existing is not null) _data.Remove(existing);
    }

    public bool IsDuplicate(string key, int id) =>
        _data.Any(x => x.Npm.Equals(key, StringComparison.OrdinalIgnoreCase) && x.Id != id);
}
