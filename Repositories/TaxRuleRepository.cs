using congestion.calculator.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace congestion.calculator.Repositories
{
    public class TaxRuleRepository : ITaxRuleRepository
    {
        private readonly string connectionString = "";
        public int GetTaxRuleAmountByTime(DateTime date)
        {
            string query = @"SELECT Amount FROM [dbo].[TaxRule] WHERE @CheckTime >= [FROM] AND @CheckTime <= [To]";

            TimeSpan checkTime = date.TimeOfDay;

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CheckTime", SqlDbType.Time).Value = checkTime;
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();

                return count;
            }
        }
    }
}
