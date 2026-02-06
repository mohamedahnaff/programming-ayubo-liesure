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
    public partial class hirePaymentForm : Form
    {
        HirePaymentClass hirePayment = new HirePaymentClass();

        public hirePaymentForm()
        {
            InitializeComponent();
        }

        public void loadFK()
        {
            hirePayment.paymentTypeID = PaymentTypeIDComboBox.SelectedValue.ToString();
        }

        private void hirePaymentForm_Load(object sender, EventArgs e)
        {
            hirePayment.loadPaymentTypeFK(PaymentTypeIDComboBox);
            hirePayment.loadTableGridView = hirePaymentLoadTable;
            hirePayment.view();
        }

        private void hirePaymentLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            hirePayment.hirePaymentID = Convert.ToInt32(hirePaymentLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            BasicHireChargeBox.Text = hirePaymentLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            ExtraHourChargeBox.Text = hirePaymentLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            ExtraKMChargeBox.Text = hirePaymentLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
            WaitingChargBox.Text = hirePaymentLoadTable.Rows[rowIndex].Cells[4].Value.ToString();
            VehicleNightParkChargeBox.Text = hirePaymentLoadTable.Rows[rowIndex].Cells[5].Value.ToString();
            OvernightStayChargeBox.Text = hirePaymentLoadTable.Rows[rowIndex].Cells[6].Value.ToString();
            TotalAmountBox.Text = hirePaymentLoadTable.Rows[rowIndex].Cells[7].Value.ToString();
        }

        private void deleteBtn_Click_1(object sender, EventArgs e)
        {
            loadFK();
            hirePayment.delete();
        }

        private void updateBtn_Click_1(object sender, EventArgs e)
        {
            loadFK();
            hirePayment.update();
        }

        private void insertBtn_Click_1(object sender, EventArgs e)
        {
            loadFK();
            hirePayment.insert();
        }

        private void clearBtn_Click_1(object sender, EventArgs e)
        {
            BasicHireChargeBox.Clear();
            ExtraHourChargeBox.Clear();
            ExtraKMChargeBox.Clear();
            WaitingChargBox.Clear();
            VehicleNightParkChargeBox.Clear();
            OvernightStayChargeBox.Clear();
            TotalAmountBox.Clear();
        }

        private void PaymentTypeIDComboBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            hirePayment.paymentTypeID = PaymentTypeIDComboBox.Text;
        }

        private void TotalAmountBox_TextChanged_1(object sender, EventArgs e)
        {
            hirePayment.totalAmount = TotalAmountBox.Text;
        }

        private void BasicHireChargeBox_TextChanged_1(object sender, EventArgs e)
        {
            hirePayment.basicHireCharge = BasicHireChargeBox.Text;
        }

        private void ExtraHourChargeBox_TextChanged_1(object sender, EventArgs e)
        {
            hirePayment.extraHourCharge = ExtraHourChargeBox.Text;
        }

        private void ExtraKMChargeBox_TextChanged_1(object sender, EventArgs e)
        {
            hirePayment.extraKMCharge = ExtraKMChargeBox.Text;
        }

        private void WaitingChargBox_TextChanged_1(object sender, EventArgs e)
        {
            hirePayment.waitingCharge = WaitingChargBox.Text;
        }

        private void VehicleNightParkChargeBox_TextChanged_1(object sender, EventArgs e)
        {
            hirePayment.vehicleNightParkCharge = VehicleNightParkChargeBox.Text;
        }

        private void OvernightStayChargeBox_TextChanged_1(object sender, EventArgs e)
        {
            hirePayment.overnightStayCharge = OvernightStayChargeBox.Text;
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new DashboardForm().Show();
        }
    }
}
