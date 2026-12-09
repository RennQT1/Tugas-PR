using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IMataKuliahRepository
{
    IEnumerable<MataKuliah> GetAll();
    MataKuliah? GetById(int id);
    void Add(MataKuliah item);
    void Update(MataKuliah item);
    void Delete(int id);

    // true jika Kode sudah dipakai data lain (id = 0 untuk data baru)
    bool IsDuplicate(string key, int id);
}
