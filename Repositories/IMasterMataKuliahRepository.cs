using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IMasterMataKuliahRepository
{
    IEnumerable<MasterMataKuliah> GetAll();
    MasterMataKuliah? GetById(int id);
    void Add(MasterMataKuliah item);
    void Update(MasterMataKuliah item);
    void Delete(int id);

    // true jika Kode sudah dipakai data lain (id = 0 untuk data baru)
    bool IsDuplicate(string key, int id);
}
