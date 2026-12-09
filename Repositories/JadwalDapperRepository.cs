using Dapper;
using SistemAkademik.Data;
using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

// Implementasi Fase 2: data disimpan di PostgreSQL lewat Dapper.
public class JadwalDapperRepository : IJadwalRepository
{
    private const string SelectDasar = @"
        SELECT j.id,
               j.dosen_id        AS DosenId,
               j.mata_kuliah_id  AS MataKuliahId,
               j.ruang_id        AS RuangId,
               j.waktu_mulai     AS WaktuMulai,
               j.waktu_selesai   AS WaktuSelesai,
               md.nama           AS DosenNama,
               md.nidn           AS DosenNidn,
               mk.nama           AS MataKuliahNama,
               mr.nama           AS RuangNama
        FROM jadwal j
        JOIN dosen d              ON d.id  = j.dosen_id
        JOIN master_dosen md      ON md.id = d.master_dosen_id
        JOIN master_mata_kuliah mk ON mk.id = j.mata_kuliah_id
        JOIN ruang r              ON r.id  = j.ruang_id
        JOIN master_ruang mr      ON mr.id = r.master_ruang_id";

    private readonly IDbConnectionFactory _factory;

    public JadwalDapperRepository(IDbConnectionFactory factory) => _factory = factory;

    public IEnumerable<Jadwal> GetAll()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Jadwal>(SelectDasar + " ORDER BY j.waktu_mulai").ToList();
    }

    public Jadwal? GetById(int id)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingleOrDefault<Jadwal>(SelectDasar + " WHERE j.id = @id", new { id });
    }

    public void Add(Jadwal item)
    {
        using var db = _factory.CreateConnection();
        item.Id = db.ExecuteScalar<int>(
            @"INSERT INTO jadwal (dosen_id, mata_kuliah_id, ruang_id, waktu_mulai, waktu_selesai)
              VALUES (@DosenId, @MataKuliahId, @RuangId, @WaktuMulai, @WaktuSelesai)
              RETURNING id", item);
    }

    public void Update(Jadwal item)
    {
        using var db = _factory.CreateConnection();
        db.Execute(
            @"UPDATE jadwal
              SET dosen_id = @DosenId, mata_kuliah_id = @MataKuliahId, ruang_id = @RuangId,
                  waktu_mulai = @WaktuMulai, waktu_selesai = @WaktuSelesai
              WHERE id = @Id", item);
    }

    public void Delete(int id)
    {
        using var db = _factory.CreateConnection();
        db.Execute("DELETE FROM jadwal WHERE id = @id", new { id });
    }

    public IEnumerable<Jadwal> CariBentrok(int dosenId, int ruangId, DateTime mulai, DateTime selesai, int excludeId)
    {
        using var db = _factory.CreateConnection();
        return db.Query<Jadwal>(
            SelectDasar + @"
            WHERE j.id <> @excludeId
              AND (j.dosen_id = @dosenId OR j.ruang_id = @ruangId)
              AND j.waktu_mulai < @selesai
              AND j.waktu_selesai > @mulai
            ORDER BY j.waktu_mulai",
            new { excludeId, dosenId, ruangId, mulai, selesai }).ToList();
    }
}
