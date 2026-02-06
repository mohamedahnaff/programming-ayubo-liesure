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
    public partial class customerForm : Form
    {
        CustomerClass customer = new CustomerClass();
        public customerForm()
        {
            InitializeComponent();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            customer.loadTableGridView = customerLoadTable;
            customer.view();
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            customer.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            customer.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            customer.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            NameBox.Clear();
            AddressBox.Clear();
            ContactNoBox.Clear();
            LicenseNoBox.Clear();
            LicenseExpDateBox.Clear();
        }

        private void customerLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            customer.customerID = Convert.ToInt32(customerLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            NameBox.Text = customerLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            AddressBox.Text = customerLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            ContactNoBox.Text = customerLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
            LicenseNoBox.Text = customerLoadTable.Rows[rowIndex].Cells[4].Value.ToString();
            LicenseExpDateBox.Text = customerLoadTable.Rows[rowIndex].Cells[5].Value.ToString();
        }

        private void NameBox_TextChanged(object sender, EventArgs e)
        {
            customer.name = NameBox.Text;
        }

        private void AddressBox_TextChanged(object sender, EventArgs e)
        {
            customer.address = AddressBox.Text;
        }

        private void ContactNoBox_TextChanged(object sender, EventArgs e)
        {
            customer.contactNo = ContactNoBox.Text;
        }

        private void LicenseNoBox_TextChanged(object sender, EventArgs e)
        {
            customer.licenseNo = LicenseNoBox.Text;
        }

        private void LicenseExpDateBox_TextChanged(object sender, EventArgs e)
        {
            customer.licenseExpDate = LicenseExpDateBox.Text;
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new DashboardForm().Show();
        }

        private void exitBtn_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
