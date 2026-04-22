using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class ServiceDetailRepository
    {
        private readonly string _connectionString;

        public ServiceDetailRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<ServiceDetail>> GetAllAsync()
        {
            var sql = "SELECT * FROM service_detail;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<ServiceDetail>(sql);
            }
        }

        public async Task<ServiceDetail?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM service_detail WHERE detail_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<ServiceDetail>(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<ServiceDetail>> GetByServiceIdAsync(int serviceId)
        {
            var sql = "SELECT * FROM service_detail WHERE service_id = @ServiceId;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<ServiceDetail>(sql, new { ServiceId = serviceId });
            }
        }

        public async Task<int> CreateAsync(ServiceDetail detail)
        {
            var sql = @"INSERT INTO service_detail (detail_id, service_id, detail_key, detail_val)
                        VALUES (@Detail_Id, @Service_Id, @Detail_Key, @Detail_Val);";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, detail);
            }
        }

        public async Task<int> UpdateAsync(ServiceDetail detail)
        {
            var sql = @"UPDATE service_detail
                        SET service_id = @Service_Id,
                            detail_key = @Detail_Key,
                            detail_val = @Detail_Val
                        WHERE detail_id = @Detail_Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, detail);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM service_detail WHERE detail_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
