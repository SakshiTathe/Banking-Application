using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace bankingapp.model.Repository
{
    internal class Queries
    {
        private readonly string connectionstring = "Data Source=SAKSHI\\SQLEXPRESS;Initial Catalog=bank_db;Integrated Security=True;Trust Server Certificate=True";
        public List<Logincl> getUser(String username){
            var admin = new List<Logincl>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionstring))
                {
                    conn.Open();
                    string query1 = "SELECT * FROM Admintable where username=@username";
                    using (SqlCommand cmd = new SqlCommand(query1, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);  
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read()) { 
                                Logincl logincl = new Logincl();
                                logincl.username = username;
                                logincl.password = reader.GetString(2);
                                admin.Add(logincl);
                            }
                        }                        
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception" + ex.ToString());
            }
            return admin;
        }
        public List<Logincl> changePass(Logincl users)
        {
            var admin = new List<Logincl>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionstring))
                {
                    conn.Open();
                    string query1 = "update Admintable set password=@password where username=@username";
                    using (SqlCommand cmd = new SqlCommand(query1, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", users.username);
                        cmd.Parameters.AddWithValue("@password", users.password);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception" + ex.ToString());
            }
            return admin;
        }

    }
}
