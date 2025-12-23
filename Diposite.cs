using bankingapp.model.TransferRepo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace bankingapp
{
    public partial class Diposite : Form
    {
        public Diposite()
        {
            InitializeComponent();
            loadDate();
        }
        private void loadDate()
        {
            datecu.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }

        private void save_Click(object sender, EventArgs e)
        {
            var repo = new TransferQueries();
            decimal oldbal = Convert.ToDecimal(oldbalance.Text);
            decimal am = Convert.ToDecimal(amounts.Text);
            Amount adddepo = new Amount()
            {
                Account_No = Convert.ToInt64(acctext.Text),
                Date = DateTime.Parse(datecu.Text),
                oldBalance = oldbal,
                Mode = mode.SelectedItem.ToString(),
                amoumt = am
            };
            repo.AddDeposite(adddepo);
            repo.updateAmount(Convert.ToInt64(acctext.Text),oldbal+am);
        }

        private void detail_Click(object sender, EventArgs e)
        {
            var repo =new TransferQueries();
            List<Amount> amounts = repo.getDetails(Convert.ToInt64(acctext.Text));
            nametxt.Text= amounts[0].Name.ToString();
            oldbalance.Text = amounts[0].amoumt.ToString();
        }
    }
}
