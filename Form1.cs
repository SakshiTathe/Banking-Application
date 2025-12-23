using bankingapp.model.Repository;

namespace bankingapp
{
    public partial class loginform : Form
    {
        public loginform()
        {
            InitializeComponent();
        }

        private void login_Click(object sender, EventArgs e)
        {
            var repo = new Queries();

            if (utxt.Text != string.Empty || ptext.Text!= string.Empty) {
                var user1=repo.getUser(utxt.Text);
                if (user1.Count>0) {
                    var users = user1[0];
                    if (users.password.Equals(ptext.Text))
                    {
                        Menu m1=new Menu();
                        m1.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Password");
                    }

                }
                else
                {
                    MessageBox.Show("Null Value");
                }
            }
            else
            {
                MessageBox.Show("please enter username and password");
            }
        }
    }
}
