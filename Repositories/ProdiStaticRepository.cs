using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Fase 1: tabel turunan di memori; isinya selalu dibaca dari master (ikut berubah).
public class ProdiStaticRepository : IProdiRepository
{
    private readonly IMasterProdiRepository _master;
    private readonly List<Prodi> _data;
    private int _nextId = 4;

    public ProdiStaticRepository(IMasterProdiRepository master)
    {
        _master = master;
        _data = new List<Prodi>
        {
            new Prodi { Id = 1, MasterProdiId = 1 },
            new Prodi { Id = 2, MasterProdiId = 2 },
            new Prodi { Id = 3, MasterProdiId = 3 },
        };
    }

    public IEnumerable<Prodi> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public Prodi? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public Prodi? GetByMasterId(int masterId)
    {
        var item = _data.FirstOrDefault(x => x.MasterProdiId == masterId);
        return item is null ? null : Isi(item);
    }

    public void Add(Prodi item)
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
    private Prodi Isi(Prodi x)
    {
        var m = _master.GetById(x.MasterProdiId ?? 0);
        if (m is null) return x;
        x.Kode = m.Kode;
        x.Nama = m.Nama;
        x.Jenjang = m.Jenjang;
        x.FakultasNama = m.FakultasNama;
        x.MasterFakultasId = m.FakultasId;
        return x;
    }
}
