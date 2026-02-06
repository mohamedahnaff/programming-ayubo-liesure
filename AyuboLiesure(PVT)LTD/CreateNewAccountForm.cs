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
    public partial class CreateNewAccountForm : Form
    {

        SqlConnection conn = new SqlConnection(@"Data Source=AHNAFF7;Initial Catalog=Ayubo_Leisure_PVT_LTD;Integrated Security=True");

        public string username { get; set; }
        public string password { get; set; }
        public string confirmPassword { get; set; }

        public CreateNewAccountForm()
        {
            InitializeComponent();
        }

        private void CreateNewAccountForm_Load(object sender, EventArgs e)
        {

        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new LoginPageForm().Show();
        }

        private void createAccBtn_Click(object sender, EventArgs e)
        {
            if(password == confirmPassword)
            {
                try
                {
                    string sql = "INSERT INTO Create_New_Acc VALUES ('" + username + "', '" + password + "')";

                    conn.Open();

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    int rowsCount = cmd.ExecuteNonQuery();
                    if (rowsCount > 0)
                    {
                        MessageBox.Show("Account created successfully...");
                        this.Close();
                        new LoginPageForm().Show();
                    }
                    else
                    {
                        MessageBox.Show("Contact with your IT Department!");
                        usernameBox.Clear();
                        passwordBox.Clear();
                        confirmPasswordBx.Clear();
                    }

                    conn.Close();
                }
                catch(SqlException sqlEx)
                {
                    MessageBox.Show(sqlEx.Message);
                    usernameBox.Clear();
                    passwordBox.Clear();
                    confirmPasswordBx.Clear();
                    usernameBox.Focus();
                }
            }
            else
            {
                MessageBox.Show("Not matched password with confirm password.");
                passwordBox.Clear();
                confirmPasswordBx.Clear();
                passwordBox.Focus();
            }
        }

        private void usernameBox_TextChanged(object sender, EventArgs e)
        {
            username = usernameBox.Text;
        }

        private void passwordBox_TextChanged(object sender, EventArgs e)
        {
            password = passwordBox.Text;
        }

        private void confirmPasswordBx_TextChanged(object sender, EventArgs e)
        {
            confirmPassword = confirmPasswordBx.Text;
        }
    }
}
