using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD
{
    public partial class AdminConfirmationForm : Form
    {

        public string adminUsername { get; set; }
        public string adminPassword{ get; set; }

        public AdminConfirmationForm()
        {
            InitializeComponent();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new LoginPageForm().Show();
        }

        private void usernameBox_TextChanged(object sender, EventArgs e)
        {
            adminUsername = usernameBox.Text;
        }

        private void passwordBox_TextChanged(object sender, EventArgs e)
        {
            adminPassword = passwordBox.Text;
        }

        private void createNewAccBtn_Click(object sender, EventArgs e)
        {
            if(adminUsername == "Admin" && adminPassword == "Admin123")
            {
                this.Close();
                new CreateNewAccountForm().Show();
            }
            else
            {
                MessageBox.Show("You are not Admin or Check the username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
