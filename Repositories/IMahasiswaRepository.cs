using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IMahasiswaRepository
{
    IEnumerable<Mahasiswa> GetAll();
    Mahasiswa? GetById(int id);
    void Add(Mahasiswa item);
    void Update(Mahasiswa item);
    void Delete(int id);

    // true jika NPM sudah dipakai data lain (id = 0 untuk data baru)
    bool IsDuplicate(string key, int id);
}
