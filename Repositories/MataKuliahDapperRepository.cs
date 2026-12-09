using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class MataKuliahDapperRepository : IMataKuliahRepository
{
    private readonly IDbConnectionFactory _factory;

    public MataKuliahDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<MataKuliah> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<MataKuliah>("SELECT id, kode, nama, sks FROM mata_kuliah ORDER BY id").ToList();
    }

    public MataKuliah? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<MataKuliah>(
            "SELECT id, kode, nama, sks FROM mata_kuliah WHERE id = @id", new { id });
    }

    public void Add(MataKuliah item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO mata_kuliah (kode, nama, sks) VALUES (@Kode, @Nama, @Sks) RETURNING id", item);
    }

    public void Update(MataKuliah item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            "UPDATE mata_kuliah SET kode = @Kode, nama = @Nama, sks = @Sks WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM mata_kuliah WHERE id = @id", new { id });
    }

    public bool IsDuplicate(string key, int id)
    {
        using var db = _factory.CreateConnection();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM mata_kuliah WHERE LOWER(kode) = LOWER(@key) AND id <> @id)",
            new { key, id });
    }
}
