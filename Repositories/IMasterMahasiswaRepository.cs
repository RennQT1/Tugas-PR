using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IMasterMahasiswaRepository
{
    IEnumerable<MasterMahasiswa> GetAll();
    MasterMahasiswa? GetById(int id);
    void Add(MasterMahasiswa item);
    void Update(MasterMahasiswa item);
    void Delete(int id);

    // true jika NPM sudah dipakai data lain (id = 0 untuk data baru)
    bool IsDuplicate(string key, int id);
}
