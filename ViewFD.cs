using bankingapp.model.FDRepository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace bankingapp
{
    public partial class ViewFD : Form
    {
        public ViewFD()
        {
            InitializeComponent();
        }

        private void show_Click(object sender, EventArgs e)
        {
            string cdate=dateTimePicker1.Value.ToString("MM/dd/yyyy");
            MessageBox.Show(cdate);
            var repo = new FDQueries();
            List<FDClass> data = repo.getAllFD(DateTime.Parse(cdate));
            dataGridView1.DataSource= data;
        }
    }
}
