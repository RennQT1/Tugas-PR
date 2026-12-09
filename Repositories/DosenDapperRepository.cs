using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Fase 2: tabel turunan di PostgreSQL; data master dibaca lewat JOIN (selalu terbaru).
public class DosenDapperRepository : IDosenRepository
{
    private readonly IDbConnectionFactory _factory;

    public DosenDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<Dosen> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Dosen>("SELECT d.id, d.master_dosen_id AS MasterDosenId, m.nidn, m.nama, m.email, m.prodi_id AS MasterProdiId, mp.nama AS ProdiNama, mf.nama AS FakultasNama FROM dosen d JOIN master_dosen m ON m.id = d.master_dosen_id JOIN master_prodi mp ON mp.id = m.prodi_id JOIN master_fakultas mf ON mf.id = mp.fakultas_id ORDER BY d.id").ToList();
    }

    public Dosen? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Dosen>(
            "SELECT d.id, d.master_dosen_id AS MasterDosenId, m.nidn, m.nama, m.email, m.prodi_id AS MasterProdiId, mp.nama AS ProdiNama, mf.nama AS FakultasNama FROM dosen d JOIN master_dosen m ON m.id = d.master_dosen_id JOIN master_prodi mp ON mp.id = m.prodi_id JOIN master_fakultas mf ON mf.id = mp.fakultas_id WHERE d.id = @id", new { id });
    }

    public Dosen? GetByMasterId(int masterId)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Dosen>(
            "SELECT d.id, d.master_dosen_id AS MasterDosenId, m.nidn, m.nama, m.email, m.prodi_id AS MasterProdiId, mp.nama AS ProdiNama, mf.nama AS FakultasNama FROM dosen d JOIN master_dosen m ON m.id = d.master_dosen_id JOIN master_prodi mp ON mp.id = m.prodi_id JOIN master_fakultas mf ON mf.id = mp.fakultas_id WHERE d.master_dosen_id = @masterId", new { masterId });
    }

    public Dosen? GetByNidn(string nidn)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Dosen>(
            "SELECT d.id, d.master_dosen_id AS MasterDosenId, m.nidn, m.nama, m.email, m.prodi_id AS MasterProdiId, mp.nama AS ProdiNama, mf.nama AS FakultasNama FROM dosen d JOIN master_dosen m ON m.id = d.master_dosen_id JOIN master_prodi mp ON mp.id = m.prodi_id JOIN master_fakultas mf ON mf.id = mp.fakultas_id WHERE m.nidn = @nidn",
            new { nidn });
    }

    public void Add(Dosen item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO dosen (master_dosen_id) VALUES (@MasterDosenId) RETURNING id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM dosen WHERE id = @id", new { id });
    }
}
