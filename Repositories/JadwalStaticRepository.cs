using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 1: data disimpan di List (memori), hilang saat aplikasi berhenti.
public class JadwalStaticRepository : IJadwalRepository
{
    private readonly IDosenRepository _dosen;
    private readonly IMasterMataKuliahRepository _matkul;
    private readonly IRuangRepository _ruang;

    private readonly List<Jadwal> _data = new();
    private int _nextId = 1;

    public JadwalStaticRepository(
        IDosenRepository dosen,
        IMasterMataKuliahRepository matkul,
        IRuangRepository ruang)
    {
        _dosen = dosen;
        _matkul = matkul;
        _ruang = ruang;
    }

    public IEnumerable<Jadwal> GetAll() => _data.OrderBy(x => x.WaktuMulai).Select(Isi).ToList();

    public Jadwal? GetById(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item is null ? null : Isi(item);
    }

    public void Add(Jadwal item)
    {
        item.Id = _nextId++;
        _data.Add(item);
    }

    public void Update(Jadwal item)
    {
        var existing = _data.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null) return;
        existing.DosenId = item.DosenId;
        existing.MataKuliahId = item.MataKuliahId;
        existing.RuangId = item.RuangId;
        existing.WaktuMulai = item.WaktuMulai;
        existing.WaktuSelesai = item.WaktuSelesai;
    }

    public void Delete(int id)
    {
        var existing = _data.FirstOrDefault(x => x.Id == id);
        if (existing is not null) _data.Remove(existing);
    }

    public IEnumerable<Jadwal> CariBentrok(int dosenId, int ruangId, DateTime mulai, DateTime selesai, int excludeId) =>
        GetAll().Where(j => j.Id != excludeId
                            && (j.DosenId == dosenId || j.RuangId == ruangId)
                            && j.WaktuMulai < selesai
                            && j.WaktuSelesai > mulai).ToList();

    // Mengisi nama dari tabel turunan/master untuk tampilan.
    private Jadwal Isi(Jadwal x)
    {
        var d = _dosen.GetById(x.DosenId ?? 0);
        x.DosenNama = d?.Nama;
        x.DosenNidn = d?.Nidn;
        x.MataKuliahNama = _matkul.GetById(x.MataKuliahId ?? 0)?.Nama;
        x.RuangNama = _ruang.GetById(x.RuangId ?? 0)?.Nama;
        return x;
    }
}
