using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var sql = "SELECT * FROM users;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<User>(sql);
            }
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM users WHERE user_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
            }
        }

        public async Task<int> CreateAsync(User user)
        {
            var sql = @"INSERT INTO users (user_id, first_name, last_name, email, phone, password, role)
                        VALUES (@User_Id, @First_Name, @Last_Name, @Email, @Phone, @Password, @Role);";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, user);
            }
        }

        public async Task<int> UpdateAsync(User user)
        {
            var sql = @"UPDATE users
                        SET first_name = @First_Name,
                            last_name  = @Last_Name,
                            email      = @Email,
                            phone      = @Phone,
                            password   = @Password,
                            role       = @Role
                        WHERE user_id  = @User_Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, user);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM users WHERE user_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
