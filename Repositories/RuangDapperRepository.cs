using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Fase 2: tabel turunan di PostgreSQL; data master dibaca lewat JOIN (selalu terbaru).
public class RuangDapperRepository : IRuangRepository
{
    private readonly IDbConnectionFactory _factory;

    public RuangDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<Ruang> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Ruang>("SELECT r.id, r.master_ruang_id AS MasterRuangId, m.kode, m.nama, m.kapasitas FROM ruang r JOIN master_ruang m ON m.id = r.master_ruang_id ORDER BY r.id").ToList();
    }

    public Ruang? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Ruang>(
            "SELECT r.id, r.master_ruang_id AS MasterRuangId, m.kode, m.nama, m.kapasitas FROM ruang r JOIN master_ruang m ON m.id = r.master_ruang_id WHERE r.id = @id", new { id });
    }

    public Ruang? GetByMasterId(int masterId)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Ruang>(
            "SELECT r.id, r.master_ruang_id AS MasterRuangId, m.kode, m.nama, m.kapasitas FROM ruang r JOIN master_ruang m ON m.id = r.master_ruang_id WHERE r.master_ruang_id = @masterId", new { masterId });
    }

    public void Add(Ruang item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO ruang (master_ruang_id) VALUES (@MasterRuangId) RETURNING id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM ruang WHERE id = @id", new { id });
    }
}
