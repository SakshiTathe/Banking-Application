using System;
using System.Collections.Generic;
using System.Text;

namespace bankingapp.model.UserRepository
{
    internal class Employee
    {
        public string empName { get; set; } = "";
        public string Gender { get; set; } = "";
        public DateTime DOB { get; set; }
        public string PhoneNo { get; set; } = "";
        public string Address { get; set; } = "";
        public string userName { get; set; } = "";
        public string password { get; set; } = "";
    }
}
