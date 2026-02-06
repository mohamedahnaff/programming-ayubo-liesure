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
    public partial class hireForm : Form
    {
        HireClass hire = new HireClass();

        public hireForm()
        {
            InitializeComponent();
        }

        public void loadFK()
        {
            hire.customerID = CustomerIDComboBox.SelectedValue.ToString();
            hire.packageID = PackageIDComboBox.SelectedValue.ToString();
            hire.driverID = DriverIDComboBox.SelectedValue.ToString();
            hire.vehicleNo = VehicleNoComboBox.SelectedValue.ToString();
        }

        private void hireForm_Load(object sender, EventArgs e)
        {
            hire.loadCustomerFK(CustomerIDComboBox);
            hire.loadPackageFK(PackageIDComboBox);
            hire.loadDriverFK(DriverIDComboBox);
            hire.loadVehicleFK(VehicleNoComboBox);
            hire.loadTableGridView = HireLoadTable;
            hire.view();
        }

        private void StartingKMReadBox_TextChanged(object sender, EventArgs e)
        {
            hire.startingKMReading = StartingKMReadBox.Text;
        }

        private void EndingKMReadBox_TextChanged(object sender, EventArgs e)
        {

            hire.endingKMReading = EndingKMReadBox.Text;
        }

        private void MaximumHoursBox_TextChanged(object sender, EventArgs e)
        {

            hire.maximumHours = MaximumHoursBox.Text;
        }

        private void StartDateBox_TextChanged(object sender, EventArgs e)
        {

            hire.startDate = StartDateBox.Text;
        }

        private void EndDateBox_TextChanged(object sender, EventArgs e)
        {

            hire.endDate = EndDateBox.Text;
        }

        private void StartTimeBox_TextChanged(object sender, EventArgs e)
        {

            hire.startTime = StartTimeBox.Text;
        }

        private void EndTimeBox_TextChanged(object sender, EventArgs e)
        {

            hire.endTime = EndTimeBox.Text;
        }

        private void ExtraChargrPerHourBox_TextChanged(object sender, EventArgs e)
        {

            hire.extraChargePerHour = ExtraChargrPerHourBox.Text;
        }

        private void ExtraChargePerKMBox_TextChanged(object sender, EventArgs e)
        {

            hire.extraChargePerKM = ExtraChargePerKMBox.Text;
        }

        private void CustomerIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            hire.customerID = CustomerIDComboBox.Text;
        }

        private void PackageIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            hire.packageID = PackageIDComboBox.Text;
        }

        private void DriverIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            hire.driverID = DriverIDComboBox.Text;
        }

        private void VehicleNoComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            hire.vehicleNo = VehicleNoComboBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            hire.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            hire.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            hire.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            StartingKMReadBox.Clear();
            EndingKMReadBox.Clear();
            MaximumHoursBox.Clear();
            StartDateBox.Clear();
            EndDateBox.Clear();
            StartTimeBox.Clear();
            EndTimeBox.Clear();
            ExtraChargrPerHourBox.Clear();
            ExtraChargePerKMBox.Clear();
        }

        private void HireLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            hire.hireID = Convert.ToInt32(HireLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            StartingKMReadBox.Text = HireLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            EndingKMReadBox.Text = HireLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            MaximumHoursBox.Text = HireLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
            StartDateBox.Text = HireLoadTable.Rows[rowIndex].Cells[4].Value.ToString();
            EndDateBox.Text = HireLoadTable.Rows[rowIndex].Cells[5].Value.ToString();
            StartTimeBox.Text = HireLoadTable.Rows[rowIndex].Cells[6].Value.ToString();
            EndTimeBox.Text = HireLoadTable.Rows[rowIndex].Cells[7].Value.ToString();
            ExtraChargrPerHourBox.Text = HireLoadTable.Rows[rowIndex].Cells[8].Value.ToString();
            ExtraChargePerKMBox.Text = HireLoadTable.Rows[rowIndex].Cells[9].Value.ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
