using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class BookingRepository
    {
        private readonly string _connectionString;

        public BookingRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        // ── Existing: Booking Summary (join query) ──────────────────
        public async Task<IEnumerable<CustomerBookingSummary>> GetBookingSummariesAsync()
        {
            var sql = @"
                SELECT
                    CONCAT(u.first_name,' ',u.last_name)       AS customer_name,
                    u.phone                                    AS customer_phone,
                    u.email                                    AS customer_email,
                    b.booking_id,
                    b.status,
                    b.booking_date,
                    b.delivery_date,
                    b.total_amount,
                    STRING_AGG(s.s_name, ' | ')                AS services_booked
                FROM users            u
                JOIN booking          b  ON u.user_id     = b.user_id
                JOIN booking_includes bi ON b.booking_id  = bi.booking_id
                JOIN service          s  ON bi.service_id = s.service_id
                GROUP BY
                    u.first_name, u.last_name, u.phone, u.email,
                    b.booking_id, b.status,
                    b.booking_date, b.delivery_date, b.total_amount
                ORDER BY b.booking_date;";

            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<CustomerBookingSummary>(sql);
        }

        // ── CRUD ────────────────────────────────────────────────────
        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            var sql = "SELECT * FROM booking;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Booking>(sql);
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM booking WHERE booking_id = @Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Booking>(sql, new { Id = id });
        }

        public async Task<IEnumerable<Booking>> GetByUserIdAsync(int userId)
        {
            var sql = "SELECT * FROM booking WHERE user_id = @UserId;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Booking>(sql, new { UserId = userId });
        }

        public async Task<int> CreateAsync(Booking booking)
        {
            var sql = @"INSERT INTO booking (booking_id, status, booking_date, delivery_date, total_amount, user_id)
                        VALUES (@Booking_Id, @Status, @Booking_Date, @Delivery_Date, @Total_Amount, @User_Id);";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, booking);
        }

        public async Task<int> UpdateAsync(Booking booking)
        {
            var sql = @"UPDATE booking
                        SET status = @Status, booking_date = @Booking_Date, delivery_date = @Delivery_Date,
                            total_amount = @Total_Amount, user_id = @User_Id
                        WHERE booking_id = @Booking_Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, booking);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM booking WHERE booking_id = @Id;";
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}