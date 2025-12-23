using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace bankingapp.model.AccountSQLRepository
{
    internal class UserAccount
    {
        public long Account_No { get; set; }
        public string Name { get; set; } = "";
        public string PhoneNo { get; set; } = "";
        public string Address { get; set; } = "";
        public string District { get; set; } = "";
        public string State { get; set; } = "";
        public string Gender { get; set; } = "";
        public string MaritalStatus { get; set; } = "";
        public string Mother_Name { get; set; } = "";
        public string Father_Name { get; set; } = "";
        public decimal Balance { get; set; }
        public DateTime Date { get; set; }
        public DateTime DOB { get; set; }
        public byte[] Picture { get; set; }
    }
}
