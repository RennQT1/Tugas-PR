using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Fase 2: tabel turunan di PostgreSQL; data master dibaca lewat JOIN (selalu terbaru).
public class ProdiDapperRepository : IProdiRepository
{
    private readonly IDbConnectionFactory _factory;

    public ProdiDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<Prodi> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Prodi>("SELECT p.id, p.master_prodi_id AS MasterProdiId, m.kode, m.nama, m.jenjang, m.fakultas_id AS MasterFakultasId, mf.nama AS FakultasNama FROM prodi p JOIN master_prodi m ON m.id = p.master_prodi_id JOIN master_fakultas mf ON mf.id = m.fakultas_id ORDER BY p.id").ToList();
    }

    public Prodi? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Prodi>(
            "SELECT p.id, p.master_prodi_id AS MasterProdiId, m.kode, m.nama, m.jenjang, m.fakultas_id AS MasterFakultasId, mf.nama AS FakultasNama FROM prodi p JOIN master_prodi m ON m.id = p.master_prodi_id JOIN master_fakultas mf ON mf.id = m.fakultas_id WHERE p.id = @id", new { id });
    }

    public Prodi? GetByMasterId(int masterId)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Prodi>(
            "SELECT p.id, p.master_prodi_id AS MasterProdiId, m.kode, m.nama, m.jenjang, m.fakultas_id AS MasterFakultasId, mf.nama AS FakultasNama FROM prodi p JOIN master_prodi m ON m.id = p.master_prodi_id JOIN master_fakultas mf ON mf.id = m.fakultas_id WHERE p.master_prodi_id = @masterId", new { masterId });
    }

    public void Add(Prodi item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO prodi (master_prodi_id) VALUES (@MasterProdiId) RETURNING id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM prodi WHERE id = @id", new { id });
    }
}
