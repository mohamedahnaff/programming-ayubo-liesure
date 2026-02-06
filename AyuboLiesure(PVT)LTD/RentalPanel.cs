using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD
{
    public partial class RentalPanelForm : Form
    {
        public RentalPanelForm()
        {
            InitializeComponent();
        }

        private void rentalBtn_Click(object sender, EventArgs e)
        {
            new rentalForm().Show();
            this.Hide();
        }

        private void rentalPaymentBtn_Click(object sender, EventArgs e)
        {
            new rentalPaymentForm().Show();
            this.Hide();
        }

        private void rentRateBtn_Click(object sender, EventArgs e)
        {
            new rentRateForm().Show();
            this.Hide();
        }

        private void paymentTypeBtn_Click(object sender, EventArgs e)
        {
            new PaymentTypeForm().Show();
            this.Hide();
        }
    }
}
