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
    public partial class PackagesForm : Form
    {
        PackageClass packages = new PackageClass();
        public PackagesForm()
        {
            InitializeComponent();
        }

        private void PackagesForm_Load(object sender, EventArgs e)
        {
            packages.loadTableGridView = packageLoadTable;
            packages.view();
        }

        private void packageNameBox_TextChanged(object sender, EventArgs e)
        {
            packages.packageName = packageNameBox.Text;
        }

        private void maximumKmBox_TextChanged(object sender, EventArgs e)
        {
            packages.maximumKM = maximumKmBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            packages.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            packages.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            packages.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            packageNameBox.Clear();
            maximumKmBox.Clear();
        }

        private void packageLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            packages.packageID = Convert.ToInt32(packageLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            packageNameBox.Text = packageLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            maximumKmBox.Text = packageLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            basicHireChargeBx.Text = packageLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new DashboardForm().Show();
        }

        private void basicHireChargeBx_TextChanged(object sender, EventArgs e)
        {
            packages.basicHireCharge = basicHireChargeBx.Text;
        }

        private void vehicleNightParkCharge_TextChanged(object sender, EventArgs e)
        {
            packages.vehicleNightParkCharge = vehicleNightParkCharge.Text;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
