using ApiMovilGodzi.Conexion;
using ApiMovilGodzi.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace ApiMovilGodzi.Repository;

public class ConstanteRepository
{
    private readonly ConnectionString _connectionString;
    public ConstanteRepository(ConnectionString connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<Constante>> GetActivosAsync()
    {
        using var connection = new SqlConnection(_connectionString.Connection);
        const string sql = @"
            SELECT idConstante, codigoConstante, descripcion, valor,
                   validoDesde, ValidoHasta, activo
            FROM Constantes
            WHERE activo = 1";
        return await connection.QueryAsync<Constante>(sql);
    }
}
