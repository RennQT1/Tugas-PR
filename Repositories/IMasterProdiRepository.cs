using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IMasterProdiRepository
{
    IEnumerable<MasterProdi> GetAll();
    MasterProdi? GetById(int id);
    void Add(MasterProdi item);
    void Update(MasterProdi item);
    void Delete(int id);

    // true jika Kode sudah dipakai data lain (id = 0 untuk data baru)
    bool IsDuplicate(string key, int id);
}
