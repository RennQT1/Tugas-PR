using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class MasterMataKuliahDapperRepository : IMasterMataKuliahRepository
{
    private readonly IDbConnectionFactory _factory;

    public MasterMataKuliahDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<MasterMataKuliah> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<MasterMataKuliah>("SELECT m.id, m.kode, m.nama, m.sks, m.prodi_id AS ProdiId, p.nama AS ProdiNama FROM master_mata_kuliah m JOIN master_prodi p ON p.id = m.prodi_id ORDER BY m.id").ToList();
    }

    public MasterMataKuliah? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<MasterMataKuliah>(
            "SELECT m.id, m.kode, m.nama, m.sks, m.prodi_id AS ProdiId, p.nama AS ProdiNama FROM master_mata_kuliah m JOIN master_prodi p ON p.id = m.prodi_id WHERE m.id = @id", new { id });
    }

    public void Add(MasterMataKuliah item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO master_mata_kuliah (kode, nama, sks, prodi_id) VALUES (@Kode, @Nama, @Sks, @ProdiId) RETURNING id", item);
    }

    public void Update(MasterMataKuliah item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            "UPDATE master_mata_kuliah SET kode = @Kode, nama = @Nama, sks = @Sks, prodi_id = @ProdiId WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM master_mata_kuliah WHERE id = @id", new { id });
    }

    public bool IsDuplicate(string key, int id)
    {
        using var db = _factory.CreateConnection();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM master_mata_kuliah WHERE LOWER(kode) = LOWER(@key) AND id <> @id)",
            new { key, id });
    }
}
