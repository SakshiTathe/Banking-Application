using bankingapp.model.AccountSQLRepository;
using bankingapp.model.TransferRepo;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace bankingapp.model.FDRepository
{
    internal class FDQueries
    {
        private string connectionstring = "Data Source=SAKSHI\\SQLEXPRESS;Initial Catalog=bank_db;Integrated Security=True;Trust Server Certificate=True";
        public List<FDClass> getAllFD(DateTime stdate)
        {
            List<FDClass> arr = new List<FDClass>();
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "select * from FD where Start_Date=@Start_Date";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Start_Date", stdate);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            FDClass user = new FDClass()
                            {  
                                Account_No = reader.GetInt64(1),
                                Mode= reader.GetString(2),
                                rupees = reader.GetDecimal(3),
                                period = reader.GetInt16(4),
                                rate = reader.GetDecimal(5),
                                maturityDate = reader.GetDateTime(6),
                                maturityAmount = reader.GetDecimal(7),
                                startDate = reader.GetDateTime(8),
                            };
                            arr.Add(user);
                        }
                    }
                }
            }
            return arr;
        }
        public void insertFD(FDClass details)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "insert into FD values(@Account_No,@Rupees,@Period,@Mode,@Interest_rate,@Maturity_date,@Maturity_Amount,@Start_Date)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Account_No", details.Account_No);
                    cmd.Parameters.AddWithValue("@Mode", details.Mode);
                    cmd.Parameters.AddWithValue("@Rupees", details.rupees);
                    cmd.Parameters.AddWithValue("@Period", details.period);
                    cmd.Parameters.AddWithValue("@Interest_rate", details.rate);
                    cmd.Parameters.AddWithValue("@Maturity_date", details.maturityDate);
                    cmd.Parameters.AddWithValue("@Maturity_Amount", details.maturityAmount);
                    cmd.Parameters.AddWithValue("@Start_Date", details.startDate);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved Successfully");
                }
            }
        }
    }
}
