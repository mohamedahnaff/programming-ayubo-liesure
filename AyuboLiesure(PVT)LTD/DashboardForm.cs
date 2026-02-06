using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace AyuboLiesure_PVT_LTD
{
    public partial class DashboardForm : Form
    {

        public List<string> colorList = new List<string>()
        {
            "#264653",
            "#283618",
            "#606c38",
            "#023e8a",
            "#d90429",
            "#390099",
            "#9b2226",
            "#99582a",
            "#02c39a",
            "#0f4c5c",
            "#00a6fb",
            "#d1105a",
            "#cc5803"
        };

        public static Color primaryColor { get; set; }
        public static Color secondaryColor { get; set; }

        public static Color changeColorBrightness(Color color, double correctionFactor)
        {
            double red = color.R;
            double green = color.G;
            double blue = color.B;

            if(correctionFactor < 0)
            {
                correctionFactor = 1 + correctionFactor;
                red *= correctionFactor;
                green *= correctionFactor;
                blue *= correctionFactor;
            }
            else
            {
                red = (255 - red) * correctionFactor + red;
                green = (255 - green) * correctionFactor + green;
                blue = (255 - blue) * correctionFactor + blue;
            }
            return Color.FromArgb(color.A, (byte)red, (byte)green, (byte)blue);
        }

        private Button currentButton;
        private Random random;
        private int tempIndex;
        private Form activeForm;

        bool sidebarExpand;
        bool rentalCollapse;
        bool hireCollapse;
        bool vehicleCollapse;

        public DashboardForm()
        {
            InitializeComponent();
            random = new Random();
            //this.Text = string.Empty;
            //this.ControlBox = false;
            //this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        // Methods
        private Color selectThemeColor()
        {
            int index = random.Next(colorList.Count);
            while(tempIndex == index)
            {
                index = random.Next(colorList.Count);
            }
            tempIndex = index;
            string color = colorList[index];
            return ColorTranslator.FromHtml(color);
        }

        private void openChildForm(Form childForm, object btnSender)
        {
            if(activeForm != null)
            {
                activeForm.Close();
            }
            activateBtn(btnSender);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.loadFormPanel.Controls.Add(childForm);
            this.loadFormPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            titleLbl.Text = childForm.Text;

        }

        private void activateBtn(object btnSender)
        {
            if(btnSender != null)
            {
                if(currentButton != (Button)btnSender)
                {
                    disableBtn();
                    Color color = selectThemeColor();
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = color;
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    titleBarPanel.BackColor = color;
                    menuPanel.BackColor = changeColorBrightness(color, -0.2);
                    primaryColor = color;
                    secondaryColor = changeColorBrightness(color, -0.2);
                }
            }
        }

        private void disableBtn()
        {
            foreach(Control previousBtn in sidebar.Controls)
            {
                if(previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(34, 34, 59);
                    previousBtn.ForeColor = Color.White;
                    previousBtn.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }


        private void menuPicBtn_Click(object sender, EventArgs e)
        {
            sidebarTimer.Start();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void customerBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new customerForm(), sender);
        }

        private void driverBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new DriverForm(), sender);
        }

        private void rentalBtn_Click(object sender, EventArgs e)
        {
            activateBtn(sender);
            rentalTimer.Start();            
        }

        private void hireBtn_Click(object sender, EventArgs e)
        {
            activateBtn(sender);
            hireTimer.Start();
        }

        private void vehicleBtn_Click(object sender, EventArgs e)
        {
            activateBtn(sender);
            vehicleTimer.Start();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            timerDateTime.Start();
        }

        private void sidebarTimer_Tick_1(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                sidebar.Width -= 10;
                if(sidebar.Width == sidebar.MinimumSize.Width)
                {
                    sidebarExpand = false;
                    sidebarTimer.Stop();
                }
            }
            else
            {
                sidebar.Width += 10;
                if(sidebar.Width == sidebar.MaximumSize.Width)
                {
                    sidebarExpand = true;
                    sidebarTimer.Stop();
                }
            }
        }

        private void rentalPaymentBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new NewRentalPaymentForm().Show();
        }

        private void rentalTimer_Tick(object sender, EventArgs e)
        {
            if (rentalCollapse)
            {
                rentalContainer.Height += 10;
                if(rentalContainer.Height == rentalContainer.MaximumSize.Height)
                {
                    rentalCollapse = false;
                    rentalTimer.Stop();
                }
            }
            else
            {
                rentalContainer.Height -= 10;
                if(rentalContainer.Height == rentalContainer.MinimumSize.Height)
                {
                    rentalCollapse = true;
                    rentalTimer.Stop();
                }
            }
        }

        private void newRentalBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new rentalForm(), sender);
        }

        private void newHireBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new hireForm(), sender);
        }

        private void hirePaymentBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new NewHirePaymentForm().Show(); 
        }

        private void hirePackagesBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new PackagesForm(), sender);
        }

        private void hireTimer_Tick(object sender, EventArgs e)
        {
            if (hireCollapse)
            {
                hireContainer.Height += 10;
                if (hireContainer.Height == hireContainer.MaximumSize.Height)
                {
                    hireCollapse = false;
                    hireTimer.Stop();
                }
            }
            else
            {
                hireContainer.Height -= 10;
                if (hireContainer.Height == hireContainer.MinimumSize.Height)
                {
                    hireCollapse = true;
                    hireTimer.Stop();
                }
            }
        }

        private void paymenttypeBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new PaymentTypeForm(), sender);
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            activateBtn(sender);
            this.Hide();
            new LoginPageForm().Show();
        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToLongTimeString();
            lblDate.Text = DateTime.Now.ToLongDateString();
        }

        private void btnWorkshop_Click(object sender, EventArgs e)
        {
            openChildForm(new workshopForm(), sender);
        }

        private void titleBarPanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void btnVehicle_Click(object sender, EventArgs e)
        {
            openChildForm(new vehicleForm(), sender);
        }

        private void btnVehicleType_Click(object sender, EventArgs e)
        {
            openChildForm(new vehicleTypeForm(), sender);
        }

        private void btnRentRatebtn_Click(object sender, EventArgs e)
        {
            openChildForm(new rentRateForm(), sender);
        }

        private void btnFuelType_Click(object sender, EventArgs e)
        {
            openChildForm(new fuelTypeForm(), sender);
        }

        private void vehicleTimer_Tick(object sender, EventArgs e)
        {
            if (vehicleCollapse)
            {
                vehicleContainer.Height += 10;
                if (vehicleContainer.Height == vehicleContainer.MaximumSize.Height)
                {
                    vehicleCollapse = false;
                    vehicleTimer.Stop();
                }
            }
            else
            {
                vehicleContainer.Height -= 10;
                if (vehicleContainer.Height == vehicleContainer.MinimumSize.Height)
                {
                    vehicleCollapse = true;
                    vehicleTimer.Stop();
                }
            }
        }
    }
}
