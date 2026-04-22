using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class BookingIncludesRepository
    {
        private readonly string _connectionString;

        public BookingIncludesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<BookingIncludes>> GetAllAsync()
        {
            var sql = "SELECT * FROM booking_includes;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<BookingIncludes>(sql);
            }
        }

        public async Task<IEnumerable<BookingIncludes>> GetByBookingIdAsync(int bookingId)
        {
            var sql = "SELECT * FROM booking_includes WHERE booking_id = @BookingId;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<BookingIncludes>(sql, new { BookingId = bookingId });
            }
        }

        public async Task<BookingIncludes?> GetByCompositeKeyAsync(int bookingId, int serviceId)
        {
            var sql = @"SELECT * FROM booking_includes 
                        WHERE booking_id = @BookingId AND service_id = @ServiceId;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<BookingIncludes>(sql,
                    new { BookingId = bookingId, ServiceId = serviceId });
            }
        }

        public async Task<int> CreateAsync(BookingIncludes item)
        {
            var sql = @"INSERT INTO booking_includes (booking_id, service_id, quantity, unit_price)
                        VALUES (@Booking_Id, @Service_Id, @Quantity, @Unit_Price);";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, item);
            }
        }

        public async Task<int> UpdateAsync(BookingIncludes item)
        {
            var sql = @"UPDATE booking_includes
                        SET quantity   = @Quantity,
                            unit_price = @Unit_Price
                        WHERE booking_id = @Booking_Id AND service_id = @Service_Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, item);
            }
        }

        public async Task<int> DeleteAsync(int bookingId, int serviceId)
        {
            var sql = @"DELETE FROM booking_includes 
                        WHERE booking_id = @BookingId AND service_id = @ServiceId;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql,
                    new { BookingId = bookingId, ServiceId = serviceId });
            }
        }
    }
}
