using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class DisputeRepository
    {
        private readonly string _connectionString;

        public DisputeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<Dispute>> GetAllAsync()
        {
            var sql = "SELECT * FROM dispute;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Dispute>(sql);
        }

        public async Task<Dispute?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM dispute WHERE dispute_id = @Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Dispute>(sql, new { Id = id });
        }

        public async Task<IEnumerable<Dispute>> GetByUserIdAsync(int userId)
        {
            var sql = "SELECT * FROM dispute WHERE user_id = @UserId;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Dispute>(sql, new { UserId = userId });
        }

        public async Task<IEnumerable<Dispute>> GetByBookingIdAsync(int bookingId)
        {
            var sql = "SELECT * FROM dispute WHERE booking_id = @BookingId;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Dispute>(sql, new { BookingId = bookingId });
        }

        public async Task<int> CreateAsync(Dispute dispute)
        {
            var sql = @"INSERT INTO dispute (dispute_id, issue_description, manager_decision, created_at, user_id, booking_id)
                        VALUES (@Dispute_Id, @Issue_Description, @Manager_Decision, @Created_At, @User_Id, @Booking_Id);";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, dispute);
        }

        public async Task<int> UpdateAsync(Dispute dispute)
        {
            var sql = @"UPDATE dispute
                        SET issue_description = @Issue_Description, manager_decision = @Manager_Decision,
                            created_at = @Created_At, user_id = @User_Id, booking_id = @Booking_Id
                        WHERE dispute_id = @Dispute_Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, dispute);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM dispute WHERE dispute_id = @Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
