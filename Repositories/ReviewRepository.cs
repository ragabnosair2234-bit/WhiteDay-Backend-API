using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class ReviewRepository
    {
        private readonly string _connectionString;

        public ReviewRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            var sql = "SELECT * FROM review;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Review>(sql);
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM review WHERE review_id = @Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Review>(sql, new { Id = id });
        }

        public async Task<IEnumerable<Review>> GetByServiceIdAsync(int serviceId)
        {
            var sql = "SELECT * FROM review WHERE service_id = @ServiceId;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Review>(sql, new { ServiceId = serviceId });
        }

        public async Task<IEnumerable<Review>> GetByUserIdAsync(int userId)
        {
            var sql = "SELECT * FROM review WHERE user_id = @UserId;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Review>(sql, new { UserId = userId });
        }

        public async Task<int> CreateAsync(Review review)
        {
            var sql = @"INSERT INTO review (review_id, rate_star, comment, created_at, user_id, service_id)
                        VALUES (@Review_Id, @Rate_Star, @Comment, @Created_At, @User_Id, @Service_Id);";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, review);
        }

        public async Task<int> UpdateAsync(Review review)
        {
            var sql = @"UPDATE review
                        SET rate_star = @Rate_Star, comment = @Comment, created_at = @Created_At,
                            user_id = @User_Id, service_id = @Service_Id
                        WHERE review_id = @Review_Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, review);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM review WHERE review_id = @Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
