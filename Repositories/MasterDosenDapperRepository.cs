using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class MasterDosenDapperRepository : IMasterDosenRepository
{
    private readonly IDbConnectionFactory _factory;

    public MasterDosenDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<MasterDosen> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<MasterDosen>("SELECT d.id, d.nidn, d.nama, d.email, d.prodi_id AS ProdiId, p.nama AS ProdiNama, f.nama AS FakultasNama FROM master_dosen d JOIN master_prodi p ON p.id = d.prodi_id JOIN master_fakultas f ON f.id = p.fakultas_id ORDER BY d.id").ToList();
    }

    public MasterDosen? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<MasterDosen>(
            "SELECT d.id, d.nidn, d.nama, d.email, d.prodi_id AS ProdiId, p.nama AS ProdiNama, f.nama AS FakultasNama FROM master_dosen d JOIN master_prodi p ON p.id = d.prodi_id JOIN master_fakultas f ON f.id = p.fakultas_id WHERE d.id = @id", new { id });
    }

    public void Add(MasterDosen item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO master_dosen (nidn, nama, email, prodi_id) VALUES (@Nidn, @Nama, @Email, @ProdiId) RETURNING id", item);
    }

    public void Update(MasterDosen item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            "UPDATE master_dosen SET nidn = @Nidn, nama = @Nama, email = @Email, prodi_id = @ProdiId WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM master_dosen WHERE id = @id", new { id });
    }

    public bool IsDuplicate(string key, int id)
    {
        using var db = _factory.CreateConnection();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM master_dosen WHERE LOWER(nidn) = LOWER(@key) AND id <> @id)",
            new { key, id });
    }
}
