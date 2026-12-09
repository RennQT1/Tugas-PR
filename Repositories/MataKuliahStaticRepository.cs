using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class MataKuliahStaticRepository : IMataKuliahRepository
{
    private readonly List<MataKuliah> _data = new()
    {
        new MataKuliah { Id = 1, Kode = "IF101", Nama = "Algoritma dan Pemrograman", Sks = 3 },
        new MataKuliah { Id = 2, Kode = "IF205", Nama = "Basis Data", Sks = 3 },
        new MataKuliah { Id = 3, Kode = "IF310", Nama = "Pemrograman Web", Sks = 3 },
    };

    private int _nextId = 4;

    public IEnumerable<MataKuliah> GetAll() => _data.OrderBy(x => x.Id);

    public MataKuliah? GetById(int id) => _data.FirstOrDefault(x => x.Id == id);

    public void Add(MataKuliah item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(MataKuliah item)
    {
        var existing = GetById(item.Id);
        if (existing is null) return;
        existing.Kode = item.Kode;
        existing.Nama = item.Nama;
        existing.Sks = item.Sks;
    }

    public void Delete(int id)
    {
        var existing = GetById(id);
        if (existing is not null) _data.Remove(existing);
    }

    public bool IsDuplicate(string key, int id) =>
        _data.Any(x => x.Kode.Equals(key, StringComparison.OrdinalIgnoreCase) && x.Id != id);
}
