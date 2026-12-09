using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IRuangRepository
{
    IEnumerable<Ruang> GetAll();
    Ruang? GetById(int id);
    Ruang? GetByMasterId(int masterId);

    void Add(Ruang item);
    void Delete(int id);
}
