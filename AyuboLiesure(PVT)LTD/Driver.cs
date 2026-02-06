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
    public partial class DriverForm : Form
    {
        DriverClass driver = new DriverClass();

        public DriverForm()
        {
            InitializeComponent();
        }

        private void DriverForm_Load(object sender, EventArgs e)
        {
            driver.loadTableGridView = driverLoadTable;
            driver.view();
        }

        private void NameBox_TextChanged(object sender, EventArgs e)
        {
            driver.name = NameBox.Text;
        }

        private void AgeBox_TextChanged(object sender, EventArgs e)
        {
            driver.age = AgeBox.Text;
        }

        private void AddressBox_TextChanged(object sender, EventArgs e)
        {
            driver.address = AddressBox.Text;
        }

        private void ContactNoBox_TextChanged(object sender, EventArgs e)
        {
            driver.contactNo = ContactNoBox.Text;
        }

        private void LicenseNoBox_TextChanged(object sender, EventArgs e)
        {
            driver.licenseNo = LicenseNoBox.Text;
        }

        private void LicenseExpDateBox_TextChanged(object sender, EventArgs e)
        {
            driver.licenseExpDate = LicenseExpDateBox.Text;
        }

        private void OvernightChargeBox_TextChanged(object sender, EventArgs e)
        {
            driver.overnightCharge = OvernightChargeBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            driver.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            driver.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            driver.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            NameBox.Clear();
            AgeBox.Clear();
            AddressBox.Clear();
            ContactNoBox.Clear();
            LicenseNoBox.Clear();
            LicenseExpDateBox.Clear();
            OvernightChargeBox.Clear();
        }

        private void driverLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            driver.driverID = Convert.ToInt32(driverLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            NameBox.Text = driverLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            AgeBox.Text = driverLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            AddressBox.Text = driverLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
            ContactNoBox.Text = driverLoadTable.Rows[rowIndex].Cells[4].Value.ToString();
            LicenseNoBox.Text = driverLoadTable.Rows[rowIndex].Cells[5].Value.ToString();
            LicenseExpDateBox.Text = driverLoadTable.Rows[rowIndex].Cells[6].Value.ToString();
            chargePerDayBx.Text = driverLoadTable.Rows[rowIndex].Cells[7].Value.ToString();
            OvernightChargeBox.Text = driverLoadTable.Rows[rowIndex].Cells[8].Value.ToString();
            waitingChargeBx.Text = driverLoadTable.Rows[rowIndex].Cells[9].Value.ToString();
        }

        private void chargePerDayBx_TextChanged(object sender, EventArgs e)
        {
            driver.chargePerDay = chargePerDayBx.Text;
        }

        private void waitingChargeBx_TextChanged(object sender, EventArgs e)
        {
            driver.waitingCharge = waitingChargeBx.Text;
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
