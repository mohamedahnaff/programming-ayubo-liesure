using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AyuboLiesure_PVT_LTD.AppClass;

namespace AyuboLiesure_PVT_LTD
{
    public partial class vehicleTypeForm : Form
    {
        VehicleTypeClass vehicleType = new VehicleTypeClass();

        public vehicleTypeForm()
        {
            InitializeComponent();
        }

        public void loadFK()
        {
            vehicleType.rateID = RateIdFKComboBox.SelectedValue.ToString();
        }

        private void vehicleTypeForm_Load(object sender, EventArgs e)
        {
            vehicleType.loadRentRateFK(RateIdFKComboBox);
            vehicleType.loadTableGridView = vehicleTypeLoadTable;
            vehicleType.view();
        }

        private void VehicleTypeBox_TextChanged(object sender, EventArgs e)
        {
            vehicleType.vehicleType = VehicleTypeBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            vehicleType.insert();
        }

        private void RateIdFKComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            vehicleType.rateID = RateIdFKComboBox.Text;
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            vehicleType.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            vehicleType.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            VehicleTypeBox.Clear();
        }

        private void vehicleTypeLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            vehicleType.vehicleTypeID = Convert.ToInt32(vehicleTypeLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            VehicleTypeBox.Text = vehicleTypeLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            RateIdFKComboBox.Text = vehicleTypeLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
