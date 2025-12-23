using bankingapp.model.FDRepository;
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
    public partial class FDForm : Form
    {
        public FDForm()
        {
            InitializeComponent();
            datetxt.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }

        private void update_Click(object sender, EventArgs e)
        {
            var repo = new FDQueries();
            decimal principals = Convert.ToDecimal(principal.Text);
            int period = Convert.ToInt32(dayss.Text);
            decimal rateValue = Convert.ToDecimal(rate.Text);
            decimal interest = (principals * period * rateValue) / (100 * 12 * 30);

            FDClass adddepo = new FDClass()
            {
                Account_No = Convert.ToInt64(acctext.Text),
                Mode = mode.SelectedItem.ToString(),
                rupees = principals,
                period = period,
                rate = rateValue,
                startDate = DateTime.Parse(datetxt.Text),
                maturityDate = DateTime.Parse(datetxt.Text).AddDays(period),
                maturityAmount = principals + interest
            };
            repo.insertFD(adddepo);

        }
    }
}
