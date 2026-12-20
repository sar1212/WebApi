using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace Repository
{
    public class RatingDL : IRatingDL
    {
        private readonly string _connectionString;

        public RatingDL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Shop")!;
        }

        public async Task<int> SaveRating(Rating rating)
        {
            string query = "INSERT INTO RATING(HOST, METHOD, PATH, REFERER, USER_AGENT, RECORD_DATE) " +
         "VALUES (@Host, @Method, @Path, @Referer, @User_Agent, @Record_Date)";

            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.Add("@Host", SqlDbType.NVarChar, 50).Value = (object?)rating.Host ?? DBNull.Value;
                cmd.Parameters.Add("@Method", SqlDbType.NVarChar, 10).Value = (object?)rating.Method ?? DBNull.Value;
                cmd.Parameters.Add("@Path", SqlDbType.NVarChar, 50).Value = (object?)rating.Path ?? DBNull.Value;
                cmd.Parameters.Add("@Referer", SqlDbType.NVarChar, 100).Value = (object?)rating.Referer ?? DBNull.Value;
                cmd.Parameters.Add("@User_Agent", SqlDbType.NVarChar, -1).Value = (object?)rating.UserAgent ?? DBNull.Value;
                cmd.Parameters.Add("@Record_Date", SqlDbType.DateTime).Value = rating.RecordDate;

                await cn.OpenAsync();
                int rowsAffected = await cmd.ExecuteNonQueryAsync();

                return rowsAffected;
            }
        }   
    }
}
