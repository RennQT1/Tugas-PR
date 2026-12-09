using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IProdiRepository
{
    IEnumerable<Prodi> GetAll();
    Prodi? GetById(int id);
    Prodi? GetByMasterId(int masterId);

    void Add(Prodi item);
    void Delete(int id);
}
