using System.Data;
using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Repository
{
    public class RatingDL : IRatingDL
    {
        private const string ConnectionStringName = "Shop";
        private const int UnlimitedLength = -1;
        private const string InsertRatingQuery =
            "INSERT INTO RATING(HOST, METHOD, PATH, REFERER, USER_AGENT, RECORD_DATE) " +
            "VALUES (@Host, @Method, @Path, @Referer, @User_Agent, @Record_Date)";

        private readonly string _connectionString;

        public RatingDL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is missing.");
        }

        public async Task<int> SaveRating(Rating rating)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(InsertRatingQuery, connection);

            // The sizes match the columns, so longer values are cut instead of failing the insert.
            command.Parameters.Add("@Host", SqlDbType.NVarChar, 50).Value = ToDbValue(rating.Host);
            command.Parameters.Add("@Method", SqlDbType.NVarChar, 10).Value = ToDbValue(rating.Method);
            command.Parameters.Add("@Path", SqlDbType.NVarChar, 50).Value = ToDbValue(rating.Path);
            command.Parameters.Add("@Referer", SqlDbType.NVarChar, 100).Value = ToDbValue(rating.Referer);
            command.Parameters.Add("@User_Agent", SqlDbType.NVarChar, UnlimitedLength).Value = ToDbValue(rating.UserAgent);
            command.Parameters.Add("@Record_Date", SqlDbType.DateTime).Value = ToDbValue(rating.RecordDate);

            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }

        private static object ToDbValue(object? value)
        {
            return value ?? DBNull.Value;
        }
    }
}
