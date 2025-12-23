using System;
using System.Collections.Generic;
using System.Text;

namespace bankingapp.model.TransferRepo
{
    internal class Transferto
    {
        public long Account_No { get; set; }
        public long toAccount { get; set; }
        public decimal Tamount { get; set; }
        public string Name { get; set; } = "";
        public DateTime Date { get; set; }
    }
}
