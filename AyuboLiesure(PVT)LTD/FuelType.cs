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
    public partial class fuelTypeForm : Form
    {
        FuelTypeClass fuelType = new FuelTypeClass();
        public fuelTypeForm()
        {
            InitializeComponent();
        }



        private void fuelTypeForm_Load(object sender, EventArgs e)
        {
            fuelType.loadTableGridView = fuelTypeLoadTable;
            fuelType.view();
        }

        private void fuelTypeBox_TextChanged(object sender, EventArgs e)
        {
            fuelType.fuelType = fuelTypeBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            fuelType.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            fuelType.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            fuelType.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            fuelTypeBox.Clear();
        }

        private void fuelTypeLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            fuelType.fuelTypeID = Convert.ToInt32(fuelTypeLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            fuelTypeBox.Text = fuelTypeLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
