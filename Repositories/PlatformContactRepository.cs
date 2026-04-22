using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class PlatformContactRepository
    {
        private readonly string _connectionString;

        public PlatformContactRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<PlatformContact>> GetAllAsync()
        {
            var sql = "SELECT * FROM platform_contact;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<PlatformContact>(sql);
            }
        }

        public async Task<PlatformContact?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM platform_contact WHERE contact_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<PlatformContact>(sql, new { Id = id });
            }
        }

        public async Task<int> CreateAsync(PlatformContact contact)
        {
            var sql = @"INSERT INTO platform_contact (contact_id, platform_name, phone, email)
                        VALUES (@Contact_Id, @Platform_Name, @Phone, @Email);";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, contact);
            }
        }

        public async Task<int> UpdateAsync(PlatformContact contact)
        {
            var sql = @"UPDATE platform_contact
                        SET platform_name = @Platform_Name,
                            phone         = @Phone,
                            email         = @Email
                        WHERE contact_id  = @Contact_Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, contact);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM platform_contact WHERE contact_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
