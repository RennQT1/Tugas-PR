using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Fase 2: tabel turunan di PostgreSQL; data master dibaca lewat JOIN (selalu terbaru).
public class FakultasDapperRepository : IFakultasRepository
{
    private readonly IDbConnectionFactory _factory;

    public FakultasDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<Fakultas> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Fakultas>("SELECT f.id, f.master_fakultas_id AS MasterFakultasId, m.kode, m.nama FROM fakultas f JOIN master_fakultas m ON m.id = f.master_fakultas_id ORDER BY f.id").ToList();
    }

    public Fakultas? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Fakultas>(
            "SELECT f.id, f.master_fakultas_id AS MasterFakultasId, m.kode, m.nama FROM fakultas f JOIN master_fakultas m ON m.id = f.master_fakultas_id WHERE f.id = @id", new { id });
    }

    public Fakultas? GetByMasterId(int masterId)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Fakultas>(
            "SELECT f.id, f.master_fakultas_id AS MasterFakultasId, m.kode, m.nama FROM fakultas f JOIN master_fakultas m ON m.id = f.master_fakultas_id WHERE f.master_fakultas_id = @masterId", new { masterId });
    }

    public void Add(Fakultas item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO fakultas (master_fakultas_id) VALUES (@MasterFakultasId) RETURNING id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM fakultas WHERE id = @id", new { id });
    }
}
