using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IDosenRepository
{
    IEnumerable<Dosen> GetAll();
    Dosen? GetById(int id);
    Dosen? GetByMasterId(int masterId);
    Dosen? GetByNidn(string nidn);

    void Add(Dosen item);
    void Delete(int id);
}
