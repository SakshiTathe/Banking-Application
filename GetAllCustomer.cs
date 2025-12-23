using bankingapp.model.AccountSQLRepository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace bankingapp
{
    public partial class GetAllCustomer : Form
    {
        public GetAllCustomer()
        {
            InitializeComponent();
            bindGrids();
        }

        private void bindGrids()
        {

            dataGridView1.AutoGenerateColumns = false;
            AccountQueries repo = new AccountQueries();
            List<UserAccount> users=repo.getAllCustomers();
            dataGridView1.DataSource = users;
        }
    }
}
