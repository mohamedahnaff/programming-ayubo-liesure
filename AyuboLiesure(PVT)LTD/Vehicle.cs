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
    public partial class vehicleForm : Form
    {
        VehicleClass vehicle = new VehicleClass();

        public vehicleForm()
        {
            InitializeComponent();
        }

        public void loadFK()
        {
            vehicle.fuelTypeID = FuelTypeIDComboBox.SelectedValue.ToString();
            vehicle.vehicleTypeID = VehicleTypeIDComboBox.SelectedValue.ToString();
            vehicle.workshopID = WorkshopIDComboBox.SelectedValue.ToString();
        }

        private void vehicleForm_Load(object sender, EventArgs e)
        {
            vehicle.loadFuelTypeFK(FuelTypeIDComboBox);
            vehicle.loadVehicleTypeFK(VehicleTypeIDComboBox);
            vehicle.loadWorkshopFK(WorkshopIDComboBox);
            vehicle.loadTableGridView = vehicleLoadTable;
            vehicle.view();
        }


        private void VehicleNoBox_TextChanged(object sender, EventArgs e)
        {
            vehicle.vehicleNo = VehicleNoBox.Text;
        }

        private void VehicleNameBox_TextChanged(object sender, EventArgs e)
        {
            vehicle.vehicleName = VehicleNameBox.Text;
        }

        private void SeatsBox_TextChanged(object sender, EventArgs e)
        {
            vehicle.seats = SeatsBox.Text;
        }

        private void InsuranceNoBox_TextChanged(object sender, EventArgs e)
        {
            vehicle.insuranceNo = InsuranceNoBox.Text;
        }

        private void InsuranceExpDateBox_TextChanged(object sender, EventArgs e)
        {
            vehicle.insuranceExpDate = InsuranceExpDateBox.Text;
        }

        private void LicenseNoBox_TextChanged(object sender, EventArgs e)
        {
            vehicle.licenseNo = LicenseNoBox.Text;
        }

        private void LicenseExpDateBox_TextChanged(object sender, EventArgs e)
        {
            vehicle.licenseExpDate = LicenseExpDateBox.Text;
        }

        private void FuelTypeIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            vehicle.fuelTypeID = FuelTypeIDComboBox.Text;
        }

        private void VehicleTypeIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            vehicle.vehicleTypeID = VehicleTypeIDComboBox.Text;
        }

        private void WorkshopIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            vehicle.workshopID = WorkshopIDComboBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            vehicle.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            vehicle.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            vehicle.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            VehicleNoBox.Clear();
            VehicleNameBox.Clear();
            SeatsBox.Clear();
            InsuranceNoBox.Clear();
            InsuranceExpDateBox.Clear();
            LicenseNoBox.Clear();
            LicenseExpDateBox.Clear();
        }

        private void vehicleLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            VehicleNoBox.Text = vehicleLoadTable.Rows[rowIndex].Cells[0].Value.ToString();
            VehicleNameBox.Text = vehicleLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            SeatsBox.Text = vehicleLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            InsuranceNoBox.Text = vehicleLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
            InsuranceExpDateBox.Text = vehicleLoadTable.Rows[rowIndex].Cells[4].Value.ToString();
            LicenseNoBox.Text = vehicleLoadTable.Rows[rowIndex].Cells[5].Value.ToString();
            LicenseExpDateBox.Text = vehicleLoadTable.Rows[rowIndex].Cells[6].Value.ToString();
            vehicleNightParkChargePerDay.Text = vehicleLoadTable.Rows[rowIndex].Cells[7].Value.ToString();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new DashboardForm().Show();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void vehicleNightParkChargePerDay_TextChanged(object sender, EventArgs e)
        {
            vehicle.vehicleNightParkingChargeperDay = vehicleNightParkChargePerDay.Text;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
