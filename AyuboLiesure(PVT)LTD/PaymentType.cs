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
    public partial class PaymentTypeForm : Form
    {
        PaymentTypeClass paymentType = new PaymentTypeClass();
        public PaymentTypeForm()
        {
            InitializeComponent();
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            paymentType.insert();
        }

        private void paymenTypeLoadTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
                        
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void PaymentTypeForm_Load(object sender, EventArgs e)
        {
            paymentType.loadTableGridView = paymenTypeLoadTable;
            paymentType.view();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            paymentType.update();
        }

        private void paymenTypeLoadTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            paymentType.id = Convert.ToInt32(paymenTypeLoadTable.Rows[rowIndex].Cells[0].Value.ToString());
            paymentTypeBox.Text = paymenTypeLoadTable.Rows[rowIndex].Cells[1].Value.ToString();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            paymentType.delete();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            paymentTypeBox.Clear();
        }

        private void paymentTypeBox_TextChanged(object sender, EventArgs e)
        {
            paymentType.paymentType = paymentTypeBox.Text;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
