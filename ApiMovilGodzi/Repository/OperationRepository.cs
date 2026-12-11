using ApiMovilGodzi.Conexion;
using ApiMovilGodzi.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiMovilGodzi.Repository
{
    public class OperationRepository
    {
        private readonly ConnectionString _connectionString;
        public OperationRepository(ConnectionString connectionString) 
        {
            this._connectionString = connectionString;
        }

        public async Task<ResultProcedure> SincronizarListaPrecioAsync()
        {
            ResultProcedure result;
            using (var connection = new SqlConnection(_connectionString.Connection))
            {
                 result = await connection.QueryFirstAsync<ResultProcedure>("spGetListaPrecioFromDatabase",new {}, commandType: CommandType.StoredProcedure);
            }
            return result;
        }

        public async Task<ResultProcedure> SincronizarLineasAsync()
        {
            using (var connection = new SqlConnection(_connectionString.Connection))
            {
                return await connection.QueryFirstAsync<ResultProcedure>(
                    "spGetLineasFromDatabase",
                    new { },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<ResultProcedure> SincronizarClientesAsync(string IdDevice)
        {
            using (var connection = new SqlConnection(_connectionString.Connection))
            {
                return await connection.QueryFirstAsync<ResultProcedure>(
                    "spGetClientesFromDatabase",
                    new { IdDevice = IdDevice },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<ResultProcedure> SincronizarVendedoresAsync()
        {
            using (var connection = new SqlConnection(_connectionString.Connection))
            {
                return await connection.QueryFirstAsync<ResultProcedure>(
                    "spGetVendedoresFromDatabase",
                    new { },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<ResultProcedure> SincronizarModelosAsync()
        {
            using (var connection = new SqlConnection(_connectionString.Connection))
            {
                return await connection.QueryFirstAsync<ResultProcedure>(
                    "spGetModelosFromDatabase",
                    new { },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<ResultProcedure> SincronizarRemisionesAsync(DateTime date, string IdDevice)
        {
            using (var connection = new SqlConnection(_connectionString.Connection))
            {
                return await connection.QueryFirstAsync<ResultProcedure>(
                    "spGetRemisionesFromDatabase",
                    new {
                        FechaRemision = date,
                        IdDevice = IdDevice
                    },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<ResultProcedure> SincronizarInventarioAsync(DateTime date, string IdDevice)
        {
            using (var connection = new SqlConnection(_connectionString.Connection))
            {
                return await connection.QueryFirstAsync<ResultProcedure>(
                    "spGetInventarioFromDatabase",
                    new
                    {
                        Anio = date.Year.ToString("D4"),
                        Mes = date.Month.ToString("D2"),
                        IdDevice = IdDevice
                    },
                    commandType: CommandType.StoredProcedure);
            }
        }
    }
}
