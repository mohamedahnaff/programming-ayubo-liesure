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
    public partial class HirePanelForm : Form
    {
        public HirePanelForm()
        {
            InitializeComponent();
        }

        private void hireBtn_Click(object sender, EventArgs e)
        {
            new hireForm().Show();
            this.Hide();
        }

        private void hirePaymentBtn_Click(object sender, EventArgs e)
        {
            new hirePaymentForm().Show();
            this.Hide();
        }

        private void packagesBtn_Click(object sender, EventArgs e)
        {
            new PackagesForm().Show();
            this.Hide();
        }

        private void paymentTypeBtn_Click(object sender, EventArgs e)
        {
            new PaymentTypeForm().Show();
            this.Hide();
        }
    }
}
