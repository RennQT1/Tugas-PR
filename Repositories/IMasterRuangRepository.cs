using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IMasterRuangRepository
{
    IEnumerable<MasterRuang> GetAll();
    MasterRuang? GetById(int id);
    void Add(MasterRuang item);
    void Update(MasterRuang item);
    void Delete(int id);

    // true jika Kode sudah dipakai data lain (id = 0 untuk data baru)
    bool IsDuplicate(string key, int id);
}
