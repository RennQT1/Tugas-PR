using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class MahasiswaDapperRepository : IMahasiswaRepository
{
    private readonly IDbConnectionFactory _factory;

    public MahasiswaDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<Mahasiswa> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Mahasiswa>("SELECT id, npm, nama, jurusan, email FROM mahasiswa ORDER BY id").ToList();
    }

    public Mahasiswa? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Mahasiswa>(
            "SELECT id, npm, nama, jurusan, email FROM mahasiswa WHERE id = @id", new { id });
    }

    public void Add(Mahasiswa item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            "INSERT INTO mahasiswa (npm, nama, jurusan, email) VALUES (@Npm, @Nama, @Jurusan, @Email) RETURNING id", item);
    }

    public void Update(Mahasiswa item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            "UPDATE mahasiswa SET npm = @Npm, nama = @Nama, jurusan = @Jurusan, email = @Email WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM mahasiswa WHERE id = @id", new { id });
    }

    public bool IsDuplicate(string key, int id)
    {
        using var db = _factory.CreateConnection();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM mahasiswa WHERE LOWER(npm) = LOWER(@key) AND id <> @id)",
            new { key, id });
    }
}
