using SistemAkademik.Models;

namespace SistemAkademik.Repositories;

public interface IFakultasRepository
{
    IEnumerable<Fakultas> GetAll();
    Fakultas? GetById(int id);
    Fakultas? GetByMasterId(int masterId);

    void Add(Fakultas item);
    void Delete(int id);
}
