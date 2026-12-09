using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IMasterDosenRepository
{
    IEnumerable<MasterDosen> GetAll();
    MasterDosen? GetById(int id);
    void Add(MasterDosen item);
    void Update(MasterDosen item);
    void Delete(int id);

    // true jika NIDN sudah dipakai data lain (id = 0 untuk data baru)
    bool IsDuplicate(string key, int id);
}
