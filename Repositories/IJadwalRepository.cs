using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IJadwalRepository
{
    IEnumerable<Jadwal> GetAll();
    Jadwal? GetById(int id);
    void Add(Jadwal item);
    void Update(Jadwal item);
    void Delete(int id);

    // Jadwal lain yang beririsan waktu dan memakai dosen atau ruang yang sama.
    IEnumerable<Jadwal> CariBentrok(int dosenId, int ruangId, DateTime mulai, DateTime selesai, int excludeId);
}
