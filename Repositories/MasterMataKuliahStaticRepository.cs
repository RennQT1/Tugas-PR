using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class MasterMataKuliahStaticRepository : IMasterMataKuliahRepository
{
    private readonly IMasterProdiRepository _prodi;

    public MasterMataKuliahStaticRepository(IMasterProdiRepository prodi) => _prodi = prodi;

    private readonly List<MasterMataKuliah> _data = new()
    {
        new MasterMataKuliah { Id = 1, Kode = "IF101", Nama = "Algoritma dan Pemrograman", Sks = 3, ProdiId = 1 },
        new MasterMataKuliah { Id = 2, Kode = "IF205", Nama = "Basis Data", Sks = 3, ProdiId = 1 },
        new MasterMataKuliah { Id = 3, Kode = "IF310", Nama = "Pemrograman Web", Sks = 3, ProdiId = 1 },
    };

    private int _nextId = 4;

    public IEnumerable<MasterMataKuliah> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public MasterMataKuliah? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public void Add(MasterMataKuliah item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(MasterMataKuliah item)
    {
        var existing = _data.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null) return;
        existing.Kode = item.Kode;
        existing.Nama = item.Nama;
        existing.Sks = item.Sks;
        existing.ProdiId = item.ProdiId;
    }

    public void Delete(int id)
    {
        var existing = _data.FirstOrDefault(x => x.Id == id);
        if (existing is not null) _data.Remove(existing);
    }

    public bool IsDuplicate(string key, int id) =>
        _data.Any(x => x.Kode.Equals(key, StringComparison.OrdinalIgnoreCase) && x.Id != id);

    // Mengisi nama relasi untuk tampilan daftar.
    private MasterMataKuliah Isi(MasterMataKuliah x)
    {
        x.ProdiNama = _prodi.GetById(x.ProdiId ?? 0)?.Nama ?? "-";
        return x;
    }
}
