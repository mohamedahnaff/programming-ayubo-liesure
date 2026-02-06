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
    public partial class rentRateForm : Form
    {
        RentRateClass rentRate = new RentRateClass();
        public rentRateForm()
        {
            InitializeComponent();
        }

        private void rentRateForm_Load(object sender, EventArgs e)
        {
            rentRate.loadTableGridView = rentRateLoadTable;
            rentRate.view();
        }
        private void RateDayBox_TextChanged(object sender, EventArgs e)
        {
            rentRate.rentRatePerDay = RateDayBox.Text;
        }

        private void RateWeekBox_TextChanged(object sender, EventArgs e)
        {
            rentRate.rentRatePerWeek = RateWeekBox.Text;
        }

        private void RateMonthBox_TextChanged(object sender, EventArgs e)
        {
            rentRate.rentRatePerMonth = RateMonthBox.Text;
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            rentRate.insert();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            rentRate.update();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            rentRate.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            RateDayBox.Clear();
            RateWeekBox.Clear();
            RateMonthBox.Clear();
        }

        private void rentRateLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            rentRate.rentRateID = Convert.ToInt32(rentRateLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            RateDayBox.Text = rentRateLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
            RateWeekBox.Text = rentRateLoadTable.Rows[rowIndex].Cells[2].Value.ToString();
            RateMonthBox.Text = rentRateLoadTable.Rows[rowIndex].Cells[3].Value.ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
