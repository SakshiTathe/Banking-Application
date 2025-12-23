using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace bankingapp
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Updatesearch upsearch = new Updatesearch();
            upsearch.MdiParent = this;
            upsearch.Show();
        }

        private void newAccountToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            NewAccount newacc=new NewAccount();
            newacc.MdiParent = this;
            newacc.Show();
        }

        private void allCustomersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetAllCustomer getall= new GetAllCustomer();
            getall.MdiParent = this;
            getall.Show();
        }

        private void depositToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Diposite fix = new Diposite();
            fix.MdiParent = this;
            fix.Show();
        }

        private void widthdrawToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Withdraw draw = new Withdraw();
            draw.MdiParent = this;
            draw.Show();
        }

        private void transferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Transfer transfert = new Transfer();
            transfert.MdiParent = this;
            transfert.Show();
        }

        private void fDFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FDForm fdform = new FDForm();
            fdform.MdiParent = this;
            fdform.Show();
        }

        private void balanceSheetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BalanceSheet blsheet = new BalanceSheet();
            blsheet.MdiParent = this;
            blsheet.Show();
        }

        private void viewFDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewFD viewfd = new ViewFD();
            viewfd.MdiParent = this;
            viewfd.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePassword changepass = new ChangePassword();
            changepass.MdiParent = this;
            changepass.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
