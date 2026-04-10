using Microsoft.Data.SqlClient;
using WinFormsApp1.PL;

namespace WinFormsApp1
{
    public partial class Login : Form
    {

        private const string ADMIN_USERNAME = "admin";
        private const string ADMIN_PASSWORD = "1234";
        public Login()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim(); 

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                label1.Text = "Please enter username and password!";
                label1.ForeColor = Color.Red;
                return;
            }

            if (username == ADMIN_USERNAME && password == ADMIN_PASSWORD)
            {
                dashboard dash = new dashboard();
                dash.Show();
                this.Hide(); 
            }
            else
            {
                label1.Text = "Wrong username or password!";
                label1.ForeColor = Color.Red;
                textBox2.Clear();
                textBox2.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
    
}

    