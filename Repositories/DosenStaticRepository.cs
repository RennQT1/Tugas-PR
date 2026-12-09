using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Fase 1: tabel turunan di memori; isinya selalu dibaca dari master (ikut berubah).
public class DosenStaticRepository : IDosenRepository
{
    private readonly IMasterDosenRepository _master;
    private readonly List<Dosen> _data;
    private int _nextId = 4;

    public DosenStaticRepository(IMasterDosenRepository master)
    {
        _master = master;
        _data = new List<Dosen>
        {
            new Dosen { Id = 1, MasterDosenId = 1 },
            new Dosen { Id = 2, MasterDosenId = 2 },
            new Dosen { Id = 3, MasterDosenId = 3 },
        };
    }

    public IEnumerable<Dosen> GetAll() => _data.OrderBy(x => x.Id).Select(Isi).ToList();

    public Dosen? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public Dosen? GetByMasterId(int masterId)
    {
        var item = _data.FirstOrDefault(x => x.MasterDosenId == masterId);
        return item is null ? null : Isi(item);
    }

    public Dosen? GetByNidn(string nidn) => GetAll().FirstOrDefault(x => x.Nidn == nidn);

    public void Add(Dosen item)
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
    private Dosen Isi(Dosen x)
    {
        var m = _master.GetById(x.MasterDosenId ?? 0);
        if (m is null) return x;
        x.Nidn = m.Nidn;
        x.Nama = m.Nama;
        x.Email = m.Email;
        x.ProdiNama = m.ProdiNama;
        x.FakultasNama = m.FakultasNama;
        x.MasterProdiId = m.ProdiId;
        return x;
    }
}
