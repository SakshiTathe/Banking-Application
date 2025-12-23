using System;
using System.Collections.Generic;
using System.Text;

namespace bankingapp.model.TransferRepo
{
    internal class Amount
    {
        public long Account_No { get; set; }
        public decimal oldBalance { get; set; }
        public string Mode { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal amoumt { get; set; }
        public DateTime Date { get; set; }
    }
}
