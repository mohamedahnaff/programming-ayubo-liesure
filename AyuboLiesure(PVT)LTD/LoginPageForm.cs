using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.SqlClient;

namespace AyuboLiesure_PVT_LTD
{
    public partial class LoginPageForm : Form
    {

        SqlConnection con = new SqlConnection(@"Data Source=AHNAFF7;Initial Catalog=Ayubo_Leisure_PVT_LTD;Integrated Security=True");

        public LoginPageForm()
        {
            InitializeComponent();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string selQuery = "SELECT * FROM Create_New_Acc WHERE Username = '"+ usernameBox.Text +"' AND Password = '"+ passwordBox.Text +"'";
            SqlDataAdapter da = new SqlDataAdapter(selQuery, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if(usernameBox.Text == "Admin" && passwordBox.Text == "Admin123")
            {
                new DashboardForm().Show();
                this.Hide();
            }
            else if(dt.Rows.Count > 0)
            {
                new DashboardForm().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password, try again...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                usernameBox.Clear();
                passwordBox.Clear();
                usernameBox.Focus();
                usernameBox.BackColor = Color.White;
                usernamePanel.BackColor = Color.White;
                passwordBox.BackColor = SystemColors.Control;
                passwordPanel.BackColor = SystemColors.Control;
            }
        }

        private void usernameBox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void usernameBox_Click(object sender, EventArgs e)
        {
            usernameBox.BackColor = Color.White;
            usernamePanel.BackColor = Color.White;
            passwordBox.BackColor = SystemColors.Control;
            passwordPanel.BackColor = SystemColors.Control;
        }

        private void passwordBox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void passwordBox_Click(object sender, EventArgs e)
        {
            usernameBox.BackColor = SystemColors.Control;
            usernamePanel.BackColor = SystemColors.Control;
            passwordBox.BackColor = Color.White;
            passwordPanel.BackColor = Color.White;
        }

        private void pictureBox3_MouseDown(object sender, MouseEventArgs e)
        {
            passwordBox.UseSystemPasswordChar = false;
        }

        private void pictureBox3_MouseUp(object sender, MouseEventArgs e)
        {
            passwordBox.UseSystemPasswordChar = true;
        }

        private void LoginPageForm_Load(object sender, EventArgs e)
        {
            usernameBox.Focus();
        }

        private void createNewAccBtn_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Admin can only create new new Account, Are you Admin?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                new AdminConfirmationForm().Show();
            }
            else
            {

            }
            
        }
    }
}
