using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class MasterRuangDapperRepository : IMasterRuangRepository
{
    private readonly IDbConnectionFactory _factory;

    public MasterRuangDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<MasterRuang> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<MasterRuang>("SELECT id, kode, nama, kapasitas FROM master_ruang ORDER BY id").ToList();
    }

    public MasterRuang? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<MasterRuang>(
            "SELECT id, kode, nama, kapasitas FROM master_ruang WHERE id = @id", new { id });
    }

    public void Add(MasterRuang item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO master_ruang (kode, nama, kapasitas) VALUES (@Kode, @Nama, @Kapasitas) RETURNING id", item);
    }

    public void Update(MasterRuang item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            "UPDATE master_ruang SET kode = @Kode, nama = @Nama, kapasitas = @Kapasitas WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM master_ruang WHERE id = @id", new { id });
    }

    public bool IsDuplicate(string key, int id)
    {
        using var db = _factory.CreateConnection();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM master_ruang WHERE LOWER(kode) = LOWER(@key) AND id <> @id)",
            new { key, id });
    }
}
