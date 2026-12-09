using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class MasterProdiStaticRepository : IMasterProdiRepository
{
    private readonly IMasterFakultasRepository _fakultas;

    public MasterProdiStaticRepository(IMasterFakultasRepository fakultas) => _fakultas = fakultas;

    private readonly List<MasterProdi> _data = new()
    {
        new MasterProdi { Id = 1, Kode = "IF", Nama = "Teknik Informatika", Jenjang = "S1", FakultasId = 1 },
        new MasterProdi { Id = 2, Kode = "SI", Nama = "Sistem Informasi", Jenjang = "S1", FakultasId = 1 },
        new MasterProdi { Id = 3, Kode = "MJ", Nama = "Manajemen", Jenjang = "S1", FakultasId = 2 },
    };

    private int _nextId = 4;

    public IEnumerable<MasterProdi> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public MasterProdi? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public void Add(MasterProdi item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(MasterProdi item)
    {
        var existing = _data.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null) return;
        existing.Kode = item.Kode;
        existing.Nama = item.Nama;
        existing.Jenjang = item.Jenjang;
        existing.FakultasId = item.FakultasId;
    }

    public void Delete(int id)
    {
        var existing = _data.FirstOrDefault(x => x.Id == id);
        if (existing is not null) _data.Remove(existing);
    }

    public bool IsDuplicate(string key, int id) =>
        _data.Any(x => x.Kode.Equals(key, StringComparison.OrdinalIgnoreCase) && x.Id != id);

    // Mengisi nama relasi untuk tampilan daftar.
    private MasterProdi Isi(MasterProdi x)
    {
        x.FakultasNama = _fakultas.GetById(x.FakultasId ?? 0)?.Nama ?? "-";
        return x;
    }
}
