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
    public partial class rentalPaymentForm : Form
    {
        RentalPaymentClass rentalPayment = new RentalPaymentClass();

        public rentalPaymentForm()
        {
            InitializeComponent();
        }

        public void loadFK()
        {
            rentalPayment.paymentTypeID = PaymentTypeIDComboBox.SelectedValue.ToString();
        }

        private void rentalPaymentForm_Load(object sender, EventArgs e)
        {
            rentalPayment.loadPaymentTypeFK(PaymentTypeIDComboBox);
            rentalPayment.loadTableGridView = rentalPaymentLoadTable;
            rentalPayment.view();
        }

        private void DriverChargeBox_TextChanged(object sender, EventArgs e)
        {
            rentalPayment.driverCharge = DriverChargeBox.Text;
        }

        private void VehicleChargeBox_TextChanged(object sender, EventArgs e)
        {
            rentalPayment.vehicleCharge = VehicleChargeBox.Text;
        }

        private void BasicRentalChargeBox_TextChanged(object sender, EventArgs e)
        {
            rentalPayment.basicRentalCharge = BasicRentalChargeBox.Text;
        }

        private void PayDateBox_TextChanged(object sender, EventArgs e)
        {
            rentalPayment.payDate = PayDateBox.Text;
        }

        private void TotalAmountBox_TextChanged(object sender, EventArgs e)
        {
            rentalPayment.totalAmount = TotalAmountBox.Text;
        }

        private void PaymentTypeIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            rentalPayment.paymentTypeID = PaymentTypeIDComboBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            rentalPayment.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            rentalPayment.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            loadFK();
            rentalPayment.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            DriverChargeBox.Clear();
            VehicleChargeBox.Clear();
            BasicRentalChargeBox.Clear();
            PayDateBox.Clear();
            TotalAmountBox.Clear();
        }

        private void rentalPaymentLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            rentalPayment.rentalPaymentID = Convert.ToInt32(rentalPaymentLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            DriverChargeBox.Text = rentalPaymentLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            VehicleChargeBox.Text = rentalPaymentLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            BasicRentalChargeBox.Text = rentalPaymentLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
            PayDateBox.Text = rentalPaymentLoadTable.Rows[rowIndex].Cells[4].Value.ToString();
            TotalAmountBox.Text = rentalPaymentLoadTable.Rows[rowIndex].Cells[5].Value.ToString();
        }


        private void searchBtn_Click(object sender, EventArgs e)
        {

        }
    }
}
