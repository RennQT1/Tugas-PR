using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class MasterMahasiswaDapperRepository : IMasterMahasiswaRepository
{
    private readonly IDbConnectionFactory _factory;

    public MasterMahasiswaDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<MasterMahasiswa> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<MasterMahasiswa>("SELECT m.id, m.npm, m.nama, m.email, m.prodi_id AS ProdiId, p.nama AS ProdiNama, f.nama AS FakultasNama FROM master_mahasiswa m JOIN master_prodi p ON p.id = m.prodi_id JOIN master_fakultas f ON f.id = p.fakultas_id ORDER BY m.id").ToList();
    }

    public MasterMahasiswa? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<MasterMahasiswa>(
            "SELECT m.id, m.npm, m.nama, m.email, m.prodi_id AS ProdiId, p.nama AS ProdiNama, f.nama AS FakultasNama FROM master_mahasiswa m JOIN master_prodi p ON p.id = m.prodi_id JOIN master_fakultas f ON f.id = p.fakultas_id WHERE m.id = @id", new { id });
    }

    public void Add(MasterMahasiswa item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO master_mahasiswa (npm, nama, email, prodi_id) VALUES (@Npm, @Nama, @Email, @ProdiId) RETURNING id", item);
    }

    public void Update(MasterMahasiswa item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            "UPDATE master_mahasiswa SET npm = @Npm, nama = @Nama, email = @Email, prodi_id = @ProdiId WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM master_mahasiswa WHERE id = @id", new { id });
    }

    public bool IsDuplicate(string key, int id)
    {
        using var db = _factory.CreateConnection();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM master_mahasiswa WHERE LOWER(npm) = LOWER(@key) AND id <> @id)",
            new { key, id });
    }
}
