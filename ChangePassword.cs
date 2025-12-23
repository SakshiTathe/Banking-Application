using bankingapp.model;
using bankingapp.model.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace bankingapp
{
    public partial class ChangePassword : Form
    {
        public ChangePassword()
        {
            InitializeComponent();
        }

        private void passchange_Click(object sender, EventArgs e)
        {
            if (oldpass.Text != string.Empty || newpass.Text != string.Empty ||retype.Text!=string.Empty) {
                var repo = new Queries();
                List<Logincl> user=repo.getUser(uname.Text);
                Logincl newpassword = new Logincl()
                {
                    username = uname.Text,
                    password=newpass.Text
                };
                if (user != null)
                {
                    repo.changePass(newpassword);
                    MessageBox.Show("Password changed successfully");
                }
                else
                {
                    MessageBox.Show("Password Incorrect");
                }
            }
        }
    }
}
