using bankingapp.model;
using bankingapp.model.AccountSQLRepository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace bankingapp
{
    public partial class NewAccount : Form
    {
        string gender = string.Empty;
        string m_status = string.Empty;
        long no;
        byte[] picturesave;
        Dictionary<string, List<string>> statesdist= States.stateDistricts;
        public NewAccount()
        {
            InitializeComponent();
            loadAccount();
            loadDate();
        }
        private void loadDate()
        {
            datecu.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }

        private void loadAccount()
        {
            var repo = new AccountQueries();
            int no = repo.GetNextAccountNumber();
            acctext.Text = no.ToString();

        }

        private void state_SelectedIndexChanged(object sender, EventArgs e)
        {
            String selectedSate = state.SelectedItem.ToString();
            if (statesdist.ContainsKey(selectedSate))
            {
                dist.DataSource = statesdist[selectedSate];
            }
        }

        private void NewAccount_Load(object sender, EventArgs e)
        {
            state.DataSource = new List<string>(statesdist.Keys);
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (male.Checked)
                gender = male.Text;
            else if (female.Checked)
                gender = female.Text;
            else if (other.Checked)
                gender = other.Text;
            string m_status = groupBox1.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked) ?.Text;
            UserAccount account = new UserAccount()
            {
                Account_No =Convert.ToInt64(acctext.Text),
                Name = nametxt.Text,
                DOB=DateTime.Parse(dob.Text),
                Address = address.Text,
                PhoneNo=phonetxt.Text,
                Balance=Convert.ToDecimal(balance.Value),
                State=state.Text,
                District=dist.Text,
                Gender=gender,
                MaritalStatus=m_status,
                Mother_Name=mother.Text,
                Father_Name=father.Text,
                Date=DateTime.Parse(datecu.Text),
                Picture=picturesave,
            };
            var repo = new AccountQueries();
            repo.createAccount(account);
        }

        private void photoup_Click(object sender, EventArgs e)
        {
            OpenFileDialog imgs = new OpenFileDialog();
            imgs.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (imgs.ShowDialog() == DialogResult.OK)
            {
                Image ig = Image.FromFile(imgs.FileName);
                profile.Image = ig;

                MemoryStream ms = new MemoryStream();
                ig.Save(ms, ig.RawFormat);
                picturesave=ms.ToArray();
            }
        }
    }
}
