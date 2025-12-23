using bankingapp.model.AccountSQLRepository;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace bankingapp.model.TransferRepo
{
    internal class TransferQueries
    {
        private string connectionstring = "Data Source=SAKSHI\\SQLEXPRESS;Initial Catalog=bank_db;Integrated Security=True;Trust Server Certificate=True";
        public void AddDeposite(Amount acc)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "insert into Deposit values(@AccountNo,@DipAmount,@Mode,@oldbalance,@Date)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Account_No", acc.Account_No);
                    cmd.Parameters.AddWithValue("@Date", acc.Date);
                    cmd.Parameters.AddWithValue("@oldbalance", acc.oldBalance);
                    cmd.Parameters.AddWithValue("@Mode", acc.Mode);
                    cmd.Parameters.AddWithValue("@DipAmount", acc.amoumt);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved Successfully");
                }
            }
        }
        public void withdraw(Amount acc)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "insert into Deposit values(@AccountNo,@DipAmount,@Mode,@oldbalance,@Date)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Account_No", acc.Account_No);
                    cmd.Parameters.AddWithValue("@Date", acc.Date);
                    cmd.Parameters.AddWithValue("@oldbalance", acc.oldBalance);
                    cmd.Parameters.AddWithValue("@Mode", acc.Mode);
                    cmd.Parameters.AddWithValue("@DipAmount", acc.amoumt);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved Successfully");
                }
            }
        }
        public void updateAmount(Int64 accNo,decimal newamount)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "update UserAccounts set balance=@balance where Account_No=@account_No)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Account_No", accNo);
                    cmd.Parameters.AddWithValue("@balance", newamount);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Updated Successfully");
                }
            }
        }
        public List<Amount> getDetails(Int64 accountnum)
        {
            List<Amount> arr = new List<Amount>();
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = @"select Account_No,Name,balance from UserAccounts where Account_No=@account_No";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@account_No", accountnum);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Amount account = new Amount()
                            {
                                Account_No = reader.GetInt64(0),
                                Name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                oldBalance= reader.IsDBNull(2) ? 0 : reader.GetDecimal(2)
                            };
                            arr.Add(account);
                        }
                    }
                }
            }
            return arr;
        }
        public void transfer(Transferto acc)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "insert into Transfer values(@Account_No,@Date,@Name,@balance,@ToTransfer)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Account_No", acc.Account_No);
                    cmd.Parameters.AddWithValue("@ToTransfer", acc.toAccount);
                    cmd.Parameters.AddWithValue("@Date", acc.Date);
                    cmd.Parameters.AddWithValue("@balance", acc.Tamount);
                    cmd.Parameters.AddWithValue("@Name", acc.Name);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved Successfully");
                }
            }
        }
    }
}
