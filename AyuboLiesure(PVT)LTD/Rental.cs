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
    public partial class rentalForm : Form
    {
        RentalClass rental = new RentalClass();

        public rentalForm()
        {
            InitializeComponent();
        }

        public void loadFK()
        {
            rental.customerID = CustomerIDComboBox.SelectedValue.ToString();
            rental.driverID = DriverIDComboBox.SelectedValue.ToString();
            rental.vehicleNo = VehicleNoComboBox.SelectedValue.ToString();
        }

        private void rentalForm_Load(object sender, EventArgs e)
        {
            rental.loadCustomerFK(CustomerIDComboBox);
            rental.loadDriverFK(DriverIDComboBox);
            rental.loadVehicleFK(VehicleNoComboBox);
            rental.loadTableGridView = rentalLoadTable;
            rental.view();
        }


        private void StartDateBox_TextChanged(object sender, EventArgs e)
        {
            rental.startDate = StartDateBox.Text;
        }

        private void EndDateBox_TextChanged(object sender, EventArgs e)
        {
            rental.endDate = EndDateBox.Text;
        }

        private void CustomerIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            rental.customerID = CustomerIDComboBox.Text;
        }

        private void DriverIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            rental.driverID = DriverIDComboBox.Text;
        }

        private void VehicleNoComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            rental.vehicleNo = VehicleNoComboBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            rental.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            rental.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            rental.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            StartDateBox.Clear();
            EndDateBox.Clear();
        }

        private void rentalLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            rental.rentalID = Convert.ToInt32(rentalLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            showBookingDateLbl.Text = rentalLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            StartDateBox.Text = rentalLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            EndDateBox.Text = rentalLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new DashboardForm().Show();
        }

        private void showBookingDateLbl_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
