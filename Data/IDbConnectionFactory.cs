using System.Data;
using Npgsql;

namespace SistemAkademik.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}

// Membuat koneksi baru ke PostgreSQL untuk setiap pemakaian.
// Dapper membuka koneksi otomatis saat query dijalankan.
public class NpgsqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public NpgsqlConnectionFactory(string connectionString) => _connectionString = connectionString;

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
