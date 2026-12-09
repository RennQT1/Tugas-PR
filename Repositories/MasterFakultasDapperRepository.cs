using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class MasterFakultasDapperRepository : IMasterFakultasRepository
{
    private readonly IDbConnectionFactory _factory;

    public MasterFakultasDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<MasterFakultas> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<MasterFakultas>("SELECT id, kode, nama FROM master_fakultas ORDER BY id").ToList();
    }

    public MasterFakultas? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<MasterFakultas>(
            "SELECT id, kode, nama FROM master_fakultas WHERE id = @id", new { id });
    }

    public void Add(MasterFakultas item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO master_fakultas (kode, nama) VALUES (@Kode, @Nama) RETURNING id", item);
    }

    public void Update(MasterFakultas item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            "UPDATE master_fakultas SET kode = @Kode, nama = @Nama WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM master_fakultas WHERE id = @id", new { id });
    }

    public bool IsDuplicate(string key, int id)
    {
        using var db = _factory.CreateConnection();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM master_fakultas WHERE LOWER(kode) = LOWER(@key) AND id <> @id)",
            new { key, id });
    }
}
