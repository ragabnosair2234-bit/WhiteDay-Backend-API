using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class ServiceTypeRepository
    {
        private readonly string _connectionString;

        public ServiceTypeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<ServiceType>> GetAllAsync()
        {
            var sql = "SELECT * FROM service_type;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<ServiceType>(sql);
            }
        }

        public async Task<ServiceType?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM service_type WHERE t_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<ServiceType>(sql, new { Id = id });
            }
        }

        public async Task<int> CreateAsync(ServiceType serviceType)
        {
            var sql = @"INSERT INTO service_type (t_id, service_name)
                        VALUES (@T_Id, @Service_Name);";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, serviceType);
            }
        }

        public async Task<int> UpdateAsync(ServiceType serviceType)
        {
            var sql = @"UPDATE service_type
                        SET service_name = @Service_Name
                        WHERE t_id       = @T_Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, serviceType);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM service_type WHERE t_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
