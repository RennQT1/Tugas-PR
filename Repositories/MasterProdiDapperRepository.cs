using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class MasterProdiDapperRepository : IMasterProdiRepository
{
    private readonly IDbConnectionFactory _factory;

    public MasterProdiDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<MasterProdi> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<MasterProdi>("SELECT p.id, p.kode, p.nama, p.jenjang, p.fakultas_id AS FakultasId, f.nama AS FakultasNama FROM master_prodi p JOIN master_fakultas f ON f.id = p.fakultas_id ORDER BY p.id").ToList();
    }

    public MasterProdi? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<MasterProdi>(
            "SELECT p.id, p.kode, p.nama, p.jenjang, p.fakultas_id AS FakultasId, f.nama AS FakultasNama FROM master_prodi p JOIN master_fakultas f ON f.id = p.fakultas_id WHERE p.id = @id", new { id });
    }

    public void Add(MasterProdi item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO master_prodi (kode, nama, jenjang, fakultas_id) VALUES (@Kode, @Nama, @Jenjang, @FakultasId) RETURNING id", item);
    }

    public void Update(MasterProdi item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            "UPDATE master_prodi SET kode = @Kode, nama = @Nama, jenjang = @Jenjang, fakultas_id = @FakultasId WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM master_prodi WHERE id = @id", new { id });
    }

    public bool IsDuplicate(string key, int id)
    {
        using var db = _factory.CreateConnection();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM master_prodi WHERE LOWER(kode) = LOWER(@key) AND id <> @id)",
            new { key, id });
    }
}
