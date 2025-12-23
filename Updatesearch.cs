using bankingapp.model;
using bankingapp.model.AccountSQLRepository;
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
    public partial class Updatesearch : Form
    {
        public Updatesearch()
        {
            InitializeComponent();
        }
        string gender = string.Empty;
        string m_status = string.Empty;
        Dictionary<string, List<string>> statesdist = States.stateDistricts;
        byte[] picturesave;
        private void AddItem(string field, string value)
        {
            ListViewItem item = new ListViewItem(field);
            item.SubItems.Add(value);
            listView1.Items.Add(item);
        }
        private void state_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedSate = state.SelectedItem.ToString();
            if (statesdist.ContainsKey(selectedSate))
            {
                dist.DataSource = statesdist[selectedSate];
            }
        }

        private void NewAccount_Load(object sender, EventArgs e)
        {
            state.DataSource = new List<string>(statesdist.Keys);
        }
        private void details_Click(object sender, EventArgs e)
        {
            var read = new AccountQueries();
            List<UserAccount> li = read.getOneCustomers(Convert.ToInt64(acctext.Text));
            listView1.Items.Clear();

            if (li.Count > 0)
            {
                var x = li[0];

                AddItem("Account Number", x.Account_No.ToString());
                AddItem("Customer Name", x.Name);
                AddItem("Phone", x.PhoneNo);
                AddItem("Address", x.Address);
                AddItem("District", x.District);
                AddItem("State", x.State);
                AddItem("Gender", x.Gender);
                AddItem("MaritalStatus", x.MaritalStatus);
                AddItem("Mother_Name", x.Mother_Name);
                AddItem("Father_Name", x.Father_Name);
                AddItem("Balance", x.Balance.ToString());
                AddItem("Created AT", x.Date.ToString());
                AddItem("Date of Birth", x.DOB.ToString());

                if (x.Picture != null)
                {
                    using (MemoryStream ms = new MemoryStream(x.Picture))
                    {
                        profile.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    profile.Image = null;
                }
            }


        }

        private void delete_Click(object sender, EventArgs e)
        {
            var repo = new AccountQueries();
            DialogResult dr = MessageBox.Show(
                "Do you really want to delete this account?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                repo.DeleteAcc(Convert.ToInt64(acctext.Text));
                MessageBox.Show("User Deleted Successfully");
            }
        }

        private void updatebt_Click(object sender, EventArgs e)
        {
            if (male.Checked)
                gender = male.Text;
            else if (female.Checked)
                gender = female.Text;
            else if (other.Checked)
                gender = other.Text;
            string m_status = groupBox1.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked)?.Text;
            UserAccount account = new UserAccount()
            {
                Account_No = Convert.ToInt64(acctext.Text),
                Name = nametxt.Text,
                Address = address.Text,
                PhoneNo = phonetxt.Text,
                State = state.Text,
                District = dist.Text,
                Gender = gender,
                MaritalStatus = m_status,
                Mother_Name = mother.Text,
                Father_Name = father.Text,
                Picture = picturesave,
            };
            var repo = new AccountQueries();
            repo.updateAcc(account);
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
                picturesave = ms.ToArray();
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            var read = new AccountQueries();
            List<UserAccount> li = read.getOneCustomers(Convert.ToInt64(acctext.Text));
            nametxt.Text = li[0].Name;
            datedob.Text = Convert.ToString(li[0].DOB);
            phonetxt.Text = li[0].PhoneNo;
            address.Text = li[0].Address;
            dist.Text = li[0].District;
            state.Text = li[0].State;
            father.Text = li[0].Father_Name;
            mother.Text = li[0].Mother_Name;
            string status = li[0].MaritalStatus;
            foreach (RadioButton rb in groupBox1.Controls.OfType<RadioButton>())
            {
                if (rb.Text == status)
                {
                    rb.Checked = true;
                    break;
                }
            }
        }
    }
}
