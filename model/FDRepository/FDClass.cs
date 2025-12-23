using System;
using System.Collections.Generic;
using System.Text;

namespace bankingapp.model.FDRepository
{
    internal class FDClass
    {
        public long Account_No { get; set; }
        public string Mode { get; set; } = "";
        public decimal rupees { get; set; }
        public int period { get; set; }
        public decimal rate { get; set; }
        public DateTime maturityDate { get; set; }
        public decimal maturityAmount { get; set; }
        public DateTime startDate { get; set; }
    }
}
