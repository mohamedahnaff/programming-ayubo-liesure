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
    public partial class VehiclePanelForm : Form
    {
        public VehiclePanelForm()
        {
            InitializeComponent();
        }

        private void vehicleTypeBtn_Click(object sender, EventArgs e)
        {
            new vehicleTypeForm().Show();
            this.Hide();
        }

        private void vehicleBtn_Click(object sender, EventArgs e)
        {
            new vehicleForm().Show();
            this.Hide();
        }

        private void workshopBtn_Click(object sender, EventArgs e)
        {
            new workshopForm().Show();
            this.Hide();
        }

        private void fuelTypeBtn_Click(object sender, EventArgs e)
        {
            new fuelTypeForm().Show();
            this.Hide();
        }
    }
}
