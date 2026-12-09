using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class MasterFakultasStaticRepository : IMasterFakultasRepository
{

    private readonly List<MasterFakultas> _data = new()
    {
        new MasterFakultas { Id = 1, Kode = "FTI", Nama = "Fakultas Teknologi Industri" },
        new MasterFakultas { Id = 2, Kode = "FEB", Nama = "Fakultas Ekonomi dan Bisnis" },
    };

    private int _nextId = 3;

    public IEnumerable<MasterFakultas> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public MasterFakultas? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public void Add(MasterFakultas item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(MasterFakultas item)
    {
        var existing = _data.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null) return;
        existing.Kode = item.Kode;
        existing.Nama = item.Nama;
    }

    public void Delete(int id)
    {
        var existing = _data.FirstOrDefault(x => x.Id == id);
        if (existing is not null) _data.Remove(existing);
    }

    public bool IsDuplicate(string key, int id) =>
        _data.Any(x => x.Kode.Equals(key, StringComparison.OrdinalIgnoreCase) && x.Id != id);

    // Mengisi nama relasi untuk tampilan daftar.
    private MasterFakultas Isi(MasterFakultas x)
    {

        return x;
    }
}
