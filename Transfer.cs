using bankingapp.model.FDRepository;
using bankingapp.model.TransferRepo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace bankingapp
{
    public partial class Transfer : Form
    {
        public Transfer()
        {
            InitializeComponent();
            datetxt.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }


        private void update_Click(object sender, EventArgs e)
        {
            var repo = new TransferQueries();
            decimal currenta = Convert.ToDecimal(currentbalance.Text);
            decimal amount = Convert.ToDecimal(balance.Value);
            if (currenta > amount)
            {
                Transferto adddepo = new Transferto()
                {
                    Account_No = Convert.ToInt64(acctext.Text),
                    toAccount = Convert.ToInt64(Daccount.Text),
                    Name = nametxt.Text,
                    Tamount = amount,
                    Date = DateTime.Parse(datetxt.Text),
                };
                repo.updateAmount(Convert.ToInt64(acctext.Text), currenta - amount);
                repo.transfer(adddepo);
            }
            else {
                MessageBox.Show("Current balance is less");
            }

        }

        private void detail_Click(object sender, EventArgs e)
        {
            var repo = new TransferQueries();
            List<Amount> amounts = repo.getDetails(Convert.ToInt64(acctext.Text));
            nametxt.Text = amounts[0].Name.ToString();
            currentbalance.Text = amounts[0].amoumt.ToString();
        }
    }
}
