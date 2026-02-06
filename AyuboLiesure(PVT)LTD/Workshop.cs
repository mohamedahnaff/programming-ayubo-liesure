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
    public partial class workshopForm : Form
    {
        WorkshopClass workshop = new WorkshopClass();

        public workshopForm()
        {
            InitializeComponent();
        }

        private void workshopForm_Load(object sender, EventArgs e)
        {
            workshop.loadTableGridView = workshopLoadTable;
            workshop.view();
        }

        private void WorkshopNameBox_TextChanged(object sender, EventArgs e)
        {
            workshop.workshopName = WorkshopNameBox.Text;
        }

        private void AddressBox_TextChanged(object sender, EventArgs e)
        {
            workshop.address = AddressBox.Text;
        }

        private void ContactNoBox_TextChanged(object sender, EventArgs e)
        {
            workshop.contactNo = ContactNoBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            workshop.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            workshop.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            workshop.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            WorkshopNameBox.Clear();
            AddressBox.Clear();
            ContactNoBox.Clear();
        }

        private void workshopLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            workshop.workshopID = Convert.ToInt32(workshopLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            WorkshopNameBox.Text = workshopLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            AddressBox.Text = workshopLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            ContactNoBox.Text = workshopLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
