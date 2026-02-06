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
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }


        private void customerBtn_Click(object sender, EventArgs e)
        {
            new customerForm().Show();
        }

        private void driverBtn_Click(object sender, EventArgs e)
        {
            new DriverForm().Show();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }

        private void hireBtn_Click(object sender, EventArgs e)
        {
            loadFormPanel(new HirePanelForm(), formLoadPanel);
        }

        private void rentalBtn_Click(object sender, EventArgs e)
        {
            loadFormPanel(new RentalPanelForm(), formLoadPanel);
        }

        private void vehicleBtn_Click(object sender, EventArgs e)
        {
            loadFormPanel(new VehiclePanelForm(), formLoadPanel);
        }

        private void loadFormPanel(Form form, Panel panel)
        {
            panel.Controls.Clear();

            form.TopLevel = false;
            form.AutoScroll = true;
            panel.Controls.Add(form);
            FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.Show();
        }

    }
}
