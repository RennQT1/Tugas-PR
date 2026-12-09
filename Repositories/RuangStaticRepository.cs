using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Fase 1: tabel turunan di memori; isinya selalu dibaca dari master (ikut berubah).
public class RuangStaticRepository : IRuangRepository
{
    private readonly IMasterRuangRepository _master;
    private readonly List<Ruang> _data;
    private int _nextId = 4;

    public RuangStaticRepository(IMasterRuangRepository master)
    {
        _master = master;
        _data = new List<Ruang>
        {
            new Ruang { Id = 1, MasterRuangId = 1 },
            new Ruang { Id = 2, MasterRuangId = 2 },
            new Ruang { Id = 3, MasterRuangId = 3 },
        };
    }

    public IEnumerable<Ruang> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public Ruang? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public Ruang? GetByMasterId(int masterId)
    {
        var item = _data.FirstOrDefault(x => x.MasterRuangId == masterId);
        return item is null ? null : Isi(item);
    }

    public void Add(Ruang item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Delete(int id)
    {
        var existing = _data.FirstOrDefault(x => x.Id == id);
        if (existing is not null) _data.Remove(existing);
    }

    // Menyalin data terbaru dari master.
    private Ruang Isi(Ruang x)
    {
        var m = _master.GetById(x.MasterRuangId ?? 0);
        if (m is null) return x;
        x.Kode = m.Kode;
        x.Nama = m.Nama;
        x.Kapasitas = m.Kapasitas;
        return x;
    }
}
