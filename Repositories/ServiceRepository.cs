using Dapper;
using Microsoft.Data.SqlClient;
using WhiteDay.Api.Models;

namespace WhiteDay.Api.Repositories
{
    public class ServiceRepository
    {
        private readonly string _connectionString;

        public ServiceRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");
        }

        public async Task<IEnumerable<Service>> GetAllAsync()
        {
            var sql = "SELECT * FROM service;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<Service>(sql);
            }
        }

        public async Task<Service?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM service WHERE service_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<Service>(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<Service>> GetByTypeAsync(int typeId)
        {
            var sql = "SELECT * FROM service WHERE t_id = @TypeId;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<Service>(sql, new { TypeId = typeId });
            }
        }

        public async Task<IEnumerable<Service>> GetByUserAsync(int userId)
        {
            var sql = "SELECT * FROM service WHERE user_id = @UserId;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAsync<Service>(sql, new { UserId = userId });
            }
        }

        public async Task<int> CreateAsync(Service service)
        {
            var sql = @"INSERT INTO service 
                        (service_id, s_name, description, media_files, contact_phone, contact_email,
                         price, city, location, avg_rating, review_count, user_id, t_id)
                        VALUES 
                        (@Service_Id, @S_Name, @Description, @Media_Files, @Contact_Phone, @Contact_Email,
                         @Price, @City, @Location, @Avg_Rating, @Review_Count, @User_Id, @T_Id);";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, service);
            }
        }

        public async Task<int> UpdateAsync(Service service)
        {
            var sql = @"UPDATE service
                        SET s_name        = @S_Name,
                            description   = @Description,
                            media_files   = @Media_Files,
                            contact_phone = @Contact_Phone,
                            contact_email = @Contact_Email,
                            price         = @Price,
                            city          = @City,
                            location      = @Location,
                            avg_rating    = @Avg_Rating,
                            review_count  = @Review_Count,
                            user_id       = @User_Id,
                            t_id          = @T_Id
                        WHERE service_id  = @Service_Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, service);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM service WHERE service_id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
