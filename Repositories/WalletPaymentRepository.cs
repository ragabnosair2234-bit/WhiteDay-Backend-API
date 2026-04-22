using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class WalletPaymentRepository
    {
        private readonly string _connectionString;

        public WalletPaymentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<WalletPayment>> GetAllAsync()
        {
            var sql = "SELECT * FROM wallet_payment;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<WalletPayment>(sql);
            }
        }

        public async Task<WalletPayment?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM wallet_payment WHERE transaction_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<WalletPayment>(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<WalletPayment>> GetByUserIdAsync(int userId)
        {
            var sql = "SELECT * FROM wallet_payment WHERE user_id = @UserId;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<WalletPayment>(sql, new { UserId = userId });
            }
        }

        public async Task<IEnumerable<WalletPayment>> GetByBookingIdAsync(int bookingId)
        {
            var sql = "SELECT * FROM wallet_payment WHERE booking_id = @BookingId;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<WalletPayment>(sql, new { BookingId = bookingId });
            }
        }

        public async Task<int> CreateAsync(WalletPayment payment)
        {
            var sql = @"INSERT INTO wallet_payment 
                        (transaction_id, payment_method, amount, commission, balance_after,
                         payment_date, booking_id, user_id)
                        VALUES 
                        (@Transaction_Id, @Payment_Method, @Amount, @Commission, @Balance_After,
                         @Payment_Date, @Booking_Id, @User_Id);";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, payment);
            }
        }

        public async Task<int> UpdateAsync(WalletPayment payment)
        {
            var sql = @"UPDATE wallet_payment
                        SET payment_method = @Payment_Method,
                            amount         = @Amount,
                            commission     = @Commission,
                            balance_after  = @Balance_After,
                            payment_date   = @Payment_Date,
                            booking_id     = @Booking_Id,
                            user_id        = @User_Id
                        WHERE transaction_id = @Transaction_Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, payment);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM wallet_payment WHERE transaction_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
