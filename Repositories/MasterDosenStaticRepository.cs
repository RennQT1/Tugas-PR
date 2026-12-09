using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class MasterDosenStaticRepository : IMasterDosenRepository
{
    private readonly IMasterProdiRepository _prodi;

    public MasterDosenStaticRepository(IMasterProdiRepository prodi) => _prodi = prodi;

    private readonly List<MasterDosen> _data = new()
    {
        new MasterDosen { Id = 1, Nidn = "0412038801", Nama = "Dr. Budi Santoso", Email = "budi.santoso@kampus.ac.id", ProdiId = 1 },
        new MasterDosen { Id = 2, Nidn = "0420058502", Nama = "Siti Rahmawati, M.Kom", Email = "siti.rahmawati@kampus.ac.id", ProdiId = 2 },
        new MasterDosen { Id = 3, Nidn = "0305079003", Nama = "Andi Wijaya, M.T.", Email = "andi.wijaya@kampus.ac.id", ProdiId = 1 },
    };

    private int _nextId = 4;

    public IEnumerable<MasterDosen> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public MasterDosen? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public void Add(MasterDosen item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(MasterDosen item)
    {
        var existing = _data.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null) return;
        existing.Nidn = item.Nidn;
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
        _data.Any(x => x.Nidn.Equals(key, StringComparison.OrdinalIgnoreCase) && x.Id != id);

    // Mengisi nama relasi untuk tampilan daftar.
    private MasterDosen Isi(MasterDosen x)
    {
        var p = _prodi.GetById(x.ProdiId ?? 0);
        x.ProdiNama = p?.Nama ?? "-";
        x.FakultasNama = p?.FakultasNama ?? "-";
        return x;
    }
}
