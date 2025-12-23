using Azure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Status;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace bankingapp.model.AccountSQLRepository
{
    internal class AccountQueries
    {
        private string connectionstring ="Data Source=SAKSHI\\SQLEXPRESS;Initial Catalog=bank_db;Integrated Security=True;Trust Server Certificate=True";
        public int GetNextAccountNumber(){
             int nextNo = 0;
             using (SqlConnection conn = new SqlConnection(connectionstring)){
                    conn.Open();
                    string query = "SELECT ISNULL(MAX(Account_No), 100000) + 1 FROM UserAccounts";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            object result = cmd.ExecuteScalar();
                            nextNo = Convert.ToInt32(result);
                        }
              }
            return nextNo;
        }
        public void createAccount(UserAccount acc)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "insert into UserAccounts values(@Account_No,@Name,@DOB,@PhoneNo,@Address,@District,@State,@Picture,@Gender,@Maritial_status,@Mother_Name,@Father_Name,@balance,@CreatedDate)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Account_No", acc.Account_No);
                    cmd.Parameters.AddWithValue("@Name", acc.Name);
                    cmd.Parameters.AddWithValue("@DOB", acc.DOB);
                    cmd.Parameters.AddWithValue("@PhoneNo", acc.PhoneNo);
                    cmd.Parameters.AddWithValue("@Address", acc.Address);
                    cmd.Parameters.AddWithValue("@District", acc.District);
                    cmd.Parameters.AddWithValue("@State", acc.State);
                    cmd.Parameters.AddWithValue("@Picture", acc.Picture);
                    cmd.Parameters.AddWithValue("@Gender", acc.Gender);
                    cmd.Parameters.AddWithValue("@Maritial_status", acc.MaritalStatus);
                    cmd.Parameters.AddWithValue("@Mother_Name", acc.Mother_Name);
                    cmd.Parameters.AddWithValue("@Father_Name", acc.Father_Name);
                    cmd.Parameters.AddWithValue("@balance", acc.Balance);
                    cmd.Parameters.AddWithValue("@CreatedDate", acc.Date);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved Successfully");
                }
            }
        }
        public List<UserAccount> getAllCustomers()
        {
            List<UserAccount> arr = new List<UserAccount>();
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = @"select Account_No,Name,DOB,PhoneNo,Address,balance from UserAccounts";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UserAccount account = new UserAccount()
                            {
                                Account_No = reader.GetInt64(0),
                                Name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                DOB = reader.IsDBNull(2) ? DateTime.MinValue: reader.GetDateTime(2),
                                PhoneNo = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                Address = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Balance = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5)
                            };
                            arr.Add(account);
                        }
                    }
                }
            }
            return arr;
        }
        public List<UserAccount> getOneCustomers(Int64 account)
        {
            List<UserAccount> arr = new List<UserAccount>();
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "select * from UserAccounts where Account_No=@account_No";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@account_No", account);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UserAccount user = new UserAccount()
                            {
                                Account_No = reader.GetInt64(0),
                                Name =  reader.GetString(1),
                                DOB =  reader.GetDateTime(2),
                                PhoneNo =  reader.GetString(3),
                                Address = reader.GetString(4),
                                District = reader.GetString(5),
                                State = reader.GetString(6),
                                Picture = (byte[])reader["Picture"],
                                Gender = (string)reader[8],
                                MaritalStatus = reader.GetString(9),
                                Father_Name = reader.GetString(11),
                                Mother_Name = reader.GetString(10),
                                Balance =  reader.GetDecimal(12),
                                Date = reader.GetDateTime(13),
                            };
                            arr.Add(user);
                        }
                    }
                }
            }
            return arr;
        }
        public void DeleteAcc(Int64 acc)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "delete from UserAccounts where Account_No=@account_No";
                using (SqlCommand cmd = new SqlCommand(query, conn)) 
                {
                    cmd.Parameters.AddWithValue("@Account_No", acc);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void updateAcc(UserAccount acc)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "update UserAccounts Name=@Name,PhoneNo=@PhoneNo,Address=@Address,District=@District,State=@State,Picture=@Picture" +
                    ",Gender=@Gender,Maritial_status=@Maritial_status,Mother_Name=@Mother_Name,Father_Name=@Father_Name where Account_No=@account_No";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", acc.Name);
                    cmd.Parameters.AddWithValue("@Account_No", acc.Account_No);
                    cmd.Parameters.AddWithValue("@PhoneNo", acc.PhoneNo);
                    cmd.Parameters.AddWithValue("@Address", acc.Address);
                    cmd.Parameters.AddWithValue("@District", acc.District);
                    cmd.Parameters.AddWithValue("@State", acc.State);
                    cmd.Parameters.AddWithValue("@Picture", acc.Picture);
                    cmd.Parameters.AddWithValue("@Gender", acc.Gender);
                    cmd.Parameters.AddWithValue("@Maritial_status", acc.MaritalStatus);
                    cmd.Parameters.AddWithValue("@Mother_Name", acc.Mother_Name);
                    cmd.Parameters.AddWithValue("@Father_Name", acc.Father_Name);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved Successfully");
                }
            }
        }
    }
}
