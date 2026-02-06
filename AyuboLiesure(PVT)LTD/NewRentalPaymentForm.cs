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
using System.Data.SqlClient;

namespace AyuboLiesure_PVT_LTD
{
    public partial class NewRentalPaymentForm : Form
    {
        RentalPaymentClass clsRentalPayment = new RentalPaymentClass();
        

        SqlConnection con = new SqlConnection(@"Data Source=AHNAFF7;Initial Catalog=Ayubo_Leisure_PVT_LTD;Integrated Security=True");

        
        public NewRentalPaymentForm()
        {
            InitializeComponent();
        }

        private void NewRentalPaymentForm_Load(object sender, EventArgs e)
        {
            clsRentalPayment.loadPaymentTypeFK(paymentTypeComboBx);
            clsRentalPayment.paymentTypeID = paymentTypeComboBx.SelectedValue.ToString();
            timerDateTime.Start();
        }

        private void searchBtn_Click_1(object sender, EventArgs e)
        {
            paidAmountBx.Clear();
            paymentStatusPanel.BackColor = Color.Red;

            clsRentalPayment.loadPaymentTypeFK(paymentTypeComboBx);

            string rentalID = searchBx.Text;

            rentalIDBx.Text = rentalID;

            string sqlJoin = "SELECT * FROM Rental R JOIN Customer C ON R.Customer_ID = C.Customer_ID JOIN Vehicle V ON R.Vehicle_No = V.Vehicle_No JOIN Vehicle_Type VT ON V.Vehicle_Type_ID = VT.Vehicle_Type_ID JOIN Rent_Rate RR ON VT.Rate_ID = RR.Rate_ID JOIN Driver D ON R.Driver_ID = D.Driver_ID WHERE Rental_ID = "+ rentalID +"";

            SqlDataAdapter da = new SqlDataAdapter(sqlJoin, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if(dt.Rows.Count > 0)
            {
                // Vehicle

                vehicleNoLbl.Text = dt.Rows[0]["Vehicle_No"].ToString();
                vehicleModelLbl.Text = dt.Rows[0]["Name"].ToString();
                vehicleTypeIDLbl.Text = dt.Rows[0]["Vehicle_Type_ID"].ToString();
                vehicleTypeNameLbl.Text = dt.Rows[0]["Vehicle_Type_Name"].ToString();


                // Rent Rate

                rentRateIDLbl.Text = dt.Rows[0]["Rate_ID"].ToString();
                ratePerDayLbl.Text = dt.Rows[0]["Rate_per_Day"].ToString();
                ratePerWeekLbl.Text = dt.Rows[0]["Rate_per_Week"].ToString();
                ratePerMonthLbl.Text = dt.Rows[0]["Rate_per_Month"].ToString();


                // Driver

                driverIDLbl.Text = dt.Rows[0]["Driver_ID"].ToString();
                driverNameLbl.Text = dt.Rows[0]["D_Name"].ToString();
                driverContactNoLbl.Text = dt.Rows[0]["D_Contact_No"].ToString();
                driverAddressLbl.Text = dt.Rows[0]["D_Address"].ToString();
                chargePerDayLbl.Text = dt.Rows[0]["Charge_per_Day"].ToString();
                CustomerIDLbl.Text = dt.Rows[0]["Customer_ID"].ToString();


                // Customer

                CNameLbl.Text = dt.Rows[0]["Name"].ToString();
                CAddressLbl.Text = dt.Rows[0]["Address"].ToString();
                CcontactNoLbl.Text = dt.Rows[0]["Contact_No"].ToString();
                CLicensenoLbl.Text = dt.Rows[0]["License_No"].ToString();
                CLicenseExpDateLbl.Text = dt.Rows[0]["License_Exp_Date"].ToString();

                
                // Date

                startDateLbl.Text = dt.Rows[0]["Start_Date"].ToString();
                endDateLbl.Text = dt.Rows[0]["End_Date"].ToString();

                

                // Rental calculation


                DateTime endDate = Convert.ToDateTime(endDateLbl.Text);
                DateTime startDate = Convert.ToDateTime(startDateLbl.Text);

                clsRentalPayment.totalRentalDays = ((TimeSpan)(endDate - startDate)).Days;

                daysLbl.Text = clsRentalPayment.totalRentalDays.ToString();
                RDtotalDays.Text = clsRentalPayment.totalRentalDays.ToString();

                double driverChargePerDay = Convert.ToDouble(chargePerDayLbl.Text);
                
                driverAmountLbl.Text = (clsRentalPayment.totalRentalDays * driverChargePerDay).ToString();
                clsRentalPayment.totalDriverAmount = Convert.ToInt32(driverAmountLbl.Text);

                int tempDays = clsRentalPayment.totalRentalDays;
                int Days, Week, Month;

                clsRentalPayment.ratePerWeek = Convert.ToDouble(ratePerWeekLbl.Text);
                clsRentalPayment.ratePerMonth = Convert.ToDouble(ratePerMonthLbl.Text);
                clsRentalPayment.ratePerDay = Convert.ToDouble(ratePerDayLbl.Text);

                if (tempDays >= 30)
                {
                    Month = tempDays / 30;
                    TRmonthsLbl.Text = Month.ToString();
                    amountOfMonthsLbl.Text = (Month * clsRentalPayment.ratePerMonth).ToString();
                    clsRentalPayment.TamountofMonths = Convert.ToInt32(amountOfMonthsLbl.Text);
                    tempDays -= Month * 30;
                    
                }

                if(tempDays >= 7)
                {
                    Week = tempDays / 7;
                    TRweeksLbl.Text = Week.ToString();
                    amountOfWeeksLbl.Text = (Week * clsRentalPayment.ratePerWeek).ToString();
                    clsRentalPayment.TamountofWeeks = Convert.ToInt32(amountOfWeeksLbl.Text);
                    tempDays -= Week * 7;
                    
                }

                Days = tempDays;
                TRdaysLbl.Text = tempDays.ToString();
                amountOfDaysLbl.Text = (Days * clsRentalPayment.ratePerDay).ToString();
                clsRentalPayment.TamountofDays = Convert.ToInt32(amountOfDaysLbl.Text);

                clsRentalPayment.totalVehicleAmount = clsRentalPayment.TamountofDays + clsRentalPayment.TamountofWeeks + clsRentalPayment.TamountofMonths;
                vehicleAmountLbl.Text = clsRentalPayment.totalVehicleAmount.ToString();

                clsRentalPayment.totalAmount = (clsRentalPayment.totalVehicleAmount + clsRentalPayment.totalDriverAmount);
                totalAmountLbl.Text = clsRentalPayment.totalAmount.ToString();

                driverAmountBx.Text = clsRentalPayment.totalDriverAmount.ToString();
                vehicleAmountBx.Text = clsRentalPayment.totalVehicleAmount.ToString();
                TotalAmountBx.Text = totalAmountLbl.Text;

            }
            else
            {
                MessageBox.Show("Invalid Rental ID, Please Check the rental ID", "Incorrect ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }

        private void payBtn_Click(object sender, EventArgs e)
        {
            clsRentalPayment.paidAmount = Convert.ToInt32(paidAmountBx.Text);

            clsRentalPayment.payFunc();

        }

        private void driverAmountBx_TextChanged(object sender, EventArgs e)
        {
            clsRentalPayment.driverCharge = driverAmountBx.Text;
        }

        private void vehicleAmountBx_TextChanged(object sender, EventArgs e)
        {
            clsRentalPayment.vehicleCharge = vehicleAmountBx.Text;
        }

        private void TotalAmountBx_TextChanged(object sender, EventArgs e)
        {
            clsRentalPayment.totalAmount = Convert.ToInt32(TotalAmountBx.Text);
        }

        

        private void paymentTypeComboBx_SelectedIndexChanged(object sender, EventArgs e)
        {
            clsRentalPayment.paymentTypeID = paymentTypeComboBx.SelectedValue.ToString();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new DashboardForm().Show();
        }

        private void ratePerDayLbl_Click(object sender, EventArgs e)
        {

        }

        private void ratePerMonthLbl_Click(object sender, EventArgs e)
        {

        }

        private void ratePerWeekLbl_Click(object sender, EventArgs e)
        {
            
        }

        private void daysLbl_Click(object sender, EventArgs e)
        {

        }

        private void paidAmountBx_TextChanged(object sender, EventArgs e)
        {
            if(paidAmountBx.Text == "")
            {
                clsRentalPayment.paidAmount = 0;
            }
            else
            {
                clsRentalPayment.paidAmount = float.Parse(paidAmountBx.Text);
                if (clsRentalPayment.totalAmount <= clsRentalPayment.paidAmount)
                {
                    paymentStatusPanel.BackColor = Color.Lime;
                }
                else
                {
                    paymentStatusPanel.BackColor = Color.Red;
                }
            }
        }

        private void rentalIDBx_TextChanged(object sender, EventArgs e)
        {
            clsRentalPayment.rentalID = rentalIDBx.Text;
        }

        private void paidAmountBx_Click(object sender, EventArgs e)
        {
            paidAmountBx.Clear();
        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToLongTimeString();
            lblDate.Text = DateTime.Now.ToLongDateString();
        }
    }
}
