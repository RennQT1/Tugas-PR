using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class MasterRuangStaticRepository : IMasterRuangRepository
{

    private readonly List<MasterRuang> _data = new()
    {
        new MasterRuang { Id = 1, Kode = "R101", Nama = "Ruang 101", Kapasitas = 40 },
        new MasterRuang { Id = 2, Kode = "R102", Nama = "Ruang 102", Kapasitas = 40 },
        new MasterRuang { Id = 3, Kode = "LAB1", Nama = "Laboratorium Komputer 1", Kapasitas = 30 },
    };

    private int _nextId = 4;

    public IEnumerable<MasterRuang> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public MasterRuang? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public void Add(MasterRuang item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(MasterRuang item)
    {
        var existing = _data.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null) return;
        existing.Kode = item.Kode;
        existing.Nama = item.Nama;
        existing.Kapasitas = item.Kapasitas;
    }

    public void Delete(int id)
    {
        var existing = _data.FirstOrDefault(x => x.Id == id);
        if (existing is not null) _data.Remove(existing);
    }

    public bool IsDuplicate(string key, int id) =>
        _data.Any(x => x.Kode.Equals(key, StringComparison.OrdinalIgnoreCase) && x.Id != id);

    // Mengisi nama relasi untuk tampilan daftar.
    private MasterRuang Isi(MasterRuang x)
    {

        return x;
    }
}
