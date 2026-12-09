using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IMasterFakultasRepository
{
    IEnumerable<MasterFakultas> GetAll();
    MasterFakultas? GetById(int id);
    void Add(MasterFakultas item);
    void Update(MasterFakultas item);
    void Delete(int id);

    // true jika Kode sudah dipakai data lain (id = 0 untuk data baru)
    bool IsDuplicate(string key, int id);
}
