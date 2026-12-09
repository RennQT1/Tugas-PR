using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Fase 1: tabel turunan di memori; isinya selalu dibaca dari master (ikut berubah).
public class FakultasStaticRepository : IFakultasRepository
{
    private readonly IMasterFakultasRepository _master;
    private readonly List<Fakultas> _data;
    private int _nextId = 3;

    public FakultasStaticRepository(IMasterFakultasRepository master)
    {
        _master = master;
        _data = new List<Fakultas>
        {
            new Fakultas { Id = 1, MasterFakultasId = 1 },
            new Fakultas { Id = 2, MasterFakultasId = 2 },
        };
    }

    public IEnumerable<Fakultas> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public Fakultas? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public Fakultas? GetByMasterId(int masterId)
    {
        var item = _data.FirstOrDefault(x => x.MasterFakultasId == masterId);
        return item is null ? null : Isi(item);
    }

    public void Add(Fakultas item)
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
    private Fakultas Isi(Fakultas x)
    {
        var m = _master.GetById(x.MasterFakultasId ?? 0);
        if (m is null) return x;
        x.Kode = m.Kode;
        x.Nama = m.Nama;
        return x;
    }
}
