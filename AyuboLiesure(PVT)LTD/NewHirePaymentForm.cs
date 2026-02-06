using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.SqlClient;

namespace AyuboLiesure_PVT_LTD
{
    public partial class NewHirePaymentForm : Form
    {

        SqlConnection con = new SqlConnection(@"Data Source=AHNAFF7;Initial Catalog=Ayubo_Leisure_PVT_LTD;Integrated Security=True");

        public int totalHireDays { get; set; }
        public int totalHours { get; set; }
        public float basicHireCharge { get; set; }
        public int maximumHours { get; set; }
        public int totalKM { get; set; }
        public int maximumKM { get; set; }
        public float extraHours { get; set; }
        public float extraKMs { get; set; }
        public float extraHourCharge { get; set; }
        public float extraKMCharge { get; set; }
        public float extraChargePerHour { get; set; }
        public float extraChargePerKM { get; set; }
        public float driverWaitingChargePerHour { get; set; }
        public float driverOverNightStayChargePerDay { get; set; }
        public float vehicleNightParkChargePerDay { get; set; }
        public float vehicleNightParkingCharge { get; set; }
        public float driverOverNightStayCharge { get; set; }
        public float driverWaitingCharge { get; set; }
        public float extraCharges { get; set; }
        public float totalHireAmount { get; set; }
        public float paidAmount { get; set; }
        public string payDate { get; set; }
        public string paymentTypeID { get; set; }
        public string hireID { get; set; }

        public NewHirePaymentForm()
        {
            InitializeComponent();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            txtPaidAmount.Clear();
            paymentStatusPanel.BackColor = Color.Red;

            hireID = searchBx.Text;

            txtHireID.Text = hireID;

            string sqlJoin = "SELECT * FROM Hire H JOIN Customer C ON H.Customer_ID = C.Customer_ID JOIN Driver D ON H.Driver_ID = D.Driver_ID JOIN Vehicle V ON H.Vehicle_No = V.Vehicle_No JOIN Vehicle_Type VT ON V.Vehicle_Type_ID = VT.Vehicle_Type_ID JOIN Packages P ON H.Package_ID = P.Package_ID WHERE Hire_ID = " + hireID + "";
            
            SqlDataAdapter da = new SqlDataAdapter(sqlJoin, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if(dt.Rows.Count > 0)
            {
                vehicleNoLbl.Text = dt.Rows[0]["Vehicle_No"].ToString();
                vehicleModelLbl.Text = dt.Rows[0]["V_Name"].ToString();
                vehicleTypeIDLbl.Text = dt.Rows[0]["Vehicle_Type_ID"].ToString();
                vehicleTypeNameLbl.Text = dt.Rows[0]["Vehicle_Type_Name"].ToString();
                packageIDLbl.Text = dt.Rows[0]["Package_ID"].ToString();
                packageNameLbl.Text = dt.Rows[0]["Package_Name"].ToString();
                startTimeLbl.Text = dt.Rows[0]["Start_Time"].ToString();
                endTimeLbl.Text = dt.Rows[0]["End_Time"].ToString();
                driverIDLbl.Text = dt.Rows[0]["Driver_ID"].ToString();
                driverNameLbl.Text = dt.Rows[0]["D_Name"].ToString();
                driverContactNoLbl.Text = dt.Rows[0]["D_Contact_No"].ToString();
                driverAddressLbl.Text = dt.Rows[0]["D_Address"].ToString();
                startingKmLbl.Text = dt.Rows[0]["Starting_KM_Reading"].ToString();
                endingKmLbl.Text = dt.Rows[0]["Ending_KM_Reading"].ToString();
                CustomerIDLbl.Text = dt.Rows[0]["Customer_ID"].ToString();
                CNameLbl.Text = dt.Rows[0]["Name"].ToString();
                CAddressLbl.Text = dt.Rows[0]["Address"].ToString();
                CcontactNoLbl.Text = dt.Rows[0]["Contact_No"].ToString();
                CLicensenoLbl.Text = dt.Rows[0]["License_No"].ToString();
                CLicenseExpDateLbl.Text = dt.Rows[0]["License_Exp_Date"].ToString();
                startDateLbl.Text = dt.Rows[0]["Start_Date"].ToString();
                endDateLbl.Text = dt.Rows[0]["End_Date"].ToString();
                ECperHourLbl.Text = dt.Rows[0]["Extra_Charge_per_Hour"].ToString();
                ECperKmLbl.Text = dt.Rows[0]["Extra_Charge_per_KM"].ToString();
                driverWaitngChargeperHourLbl.Text = dt.Rows[0]["Waiting_Charge_per_Hour"].ToString();
                maximumHoursLbl.Text = dt.Rows[0]["Maximum_Hours"].ToString();
                maximumKmLbl.Text = dt.Rows[0]["Maximum_KM"].ToString();
                vehicleNightParkingChargePerDay.Text = dt.Rows[0]["Vehicle_Night_Park_Charge"].ToString();
                overnightStayChargePerDayLbl.Text = dt.Rows[0]["Overnight_Charge_per_Day"].ToString();

                basicHireChargeLbl.Text = dt.Rows[0]["Basic_Hire_Charge"].ToString();
                basicHireCharge = float.Parse(basicHireChargeLbl.Text);


                DateTime endDate = Convert.ToDateTime(endDateLbl.Text);
                DateTime startDate = Convert.ToDateTime(startDateLbl.Text);

                totalHireDays = ((TimeSpan)(endDate - startDate)).Days;
                HDtotalDays.Text = totalHireDays.ToString();

                DateTime endTime = Convert.ToDateTime(endTimeLbl.Text);
                DateTime startTime = Convert.ToDateTime(startTimeLbl.Text);

                totalHours = ((TimeSpan)(endTime - startTime)).Hours + (totalHireDays * 24);

                totalHoursLbl.Text = totalHours.ToString();


                int endKM = Convert.ToInt32(endingKmLbl.Text);
                int startKM = Convert.ToInt32(startingKmLbl.Text);

                totalKM = endKM - startKM;

                totalKmLbl.Text = totalKM.ToString();


                driverOverNightStayChargePerDay = float.Parse(overnightStayChargePerDayLbl.Text);
                DOverNIghtStayChargeLbl.Text = (totalHireDays * driverOverNightStayChargePerDay).ToString();
                driverOverNightStayCharge = int.Parse(DOverNIghtStayChargeLbl.Text);

                vehicleNightParkChargePerDay = float.Parse(vehicleNightParkingChargePerDay.Text);
                VNparkingChargeLbl.Text = (totalHireDays * vehicleNightParkChargePerDay).ToString();
                vehicleNightParkingCharge = int.Parse(VNparkingChargeLbl.Text);

            }

            // Hire Final Calculation with Additional Charges

            extraChargesFunc();

            finalHirePayment();

            if(totalHireDays > 1)
            {
                lblTour.Text = "Long Tour";
            }
            else
            {
                lblTour.Text = "Day Tour";
            }

        }

        // Extra hour Charge Calculation
        private void extraHourChargeCal()
        {
            extraHours = float.Parse(extraHoursLbl.Text);
            extraChargePerHour = float.Parse(ECperHourLbl.Text);
            extraHourChargeLbl.Text = (extraHours * extraChargePerHour).ToString();
            extraHourCharge = float.Parse(extraHourChargeLbl.Text);
            waitingChargeLbl.Text = (extraHours * driverWaitingChargePerHour).ToString();
            driverWaitingCharge = float.Parse(waitingChargeLbl.Text);

        }

        // Extra km Charge Calculation
        private void extraKMChargeCal()
        {
            extraKMs = float.Parse(extraKMLbl.Text);
            extraChargePerKM = float.Parse(ECperKmLbl.Text);
            extraKMChargeLbl.Text = (extraKMs * extraChargePerKM).ToString();
            extraKMCharge = float.Parse(extraKMChargeLbl.Text); 
        }

        private void ECperHourLbl_Click(object sender, EventArgs e)
        {

        }

        private void timerDatetime_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToLongTimeString();
            lblDate.Text = DateTime.Now.ToLongDateString();
        }

        private void NewHirePaymentForm_Load(object sender, EventArgs e)
        {
            timerDatetime.Start();
            loadPaymentTypeFK(cmbPaymentType);
            paymentTypeID = cmbPaymentType.SelectedValue.ToString();
        }


        // Final Hire Calculation
        private void finalHirePayment()
        {
            extraCharges = (extraHourCharge + extraKMCharge + vehicleNightParkingCharge + driverOverNightStayCharge + driverWaitingCharge);
            totalHireAmount = extraCharges + basicHireCharge;

            txtBasicHire.Text = basicHireCharge.ToString();
            txtTotalAmount.Text = totalHireAmount.ToString();
            txtExtraCharges.Text = extraCharges.ToString();

        }

        private void extraChargesFunc()
        {
            // Extra hours charge Calculation

            maximumHours = Convert.ToInt32(maximumHoursLbl.Text);
            maximumKM = Convert.ToInt32(maximumKmLbl.Text);

            if (maximumHours < totalHours)
            {
                extraHoursLbl.ForeColor = Color.Red;
                extraHoursLbl.Text = (totalHours - maximumHours).ToString();
                driverWaitingChargePerHour = float.Parse(driverWaitngChargeperHourLbl.Text);
                extraHourChargeCal();

            }
            else
            {
                extraHoursLbl.ForeColor = Color.Lime;
                extraHoursLbl.Text = "0";
                extraHourChargeCal();
            }



            // Extra KM charge Calculation

            if(maximumKM < totalKM)
            {
                extraKMLbl.ForeColor = Color.Red;
                extraKMLbl.Text = (totalKM - maximumKM).ToString();
                extraKMChargeCal();
            }
            else
            {
                extraKMLbl.ForeColor = Color.Lime;
                extraKMLbl.Text = "0";
                extraKMChargeCal();
            }


        }

        private void txtPaidAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtPaidAmount.Text == "")
            {
                paidAmount = 0;
            }
            else
            {
                paidAmount = Convert.ToInt32(txtPaidAmount.Text);
                if (totalHireAmount <= paidAmount)
                {
                    paymentStatusPanel.BackColor = Color.Lime;
                }
                else
                {
                    paymentStatusPanel.BackColor = Color.Red;
                }
            }
        }
        private void loadFKInfoInComboBox(string sql, ComboBox comboBox, string idColumnName, string nameColumnName)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox.DataSource = dt;
                comboBox.DisplayMember = nameColumnName;
                comboBox.ValueMember = idColumnName;
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show(sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void loadPaymentTypeFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Payment_Type";
            loadFKInfoInComboBox(sql, comboBox, "Payment_Type_ID", "Payment_Type");
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            paidAmount = int.Parse(txtPaidAmount.Text);

            try
            {
                if (paidAmount >= totalHireAmount)
                {
                    DateTime nowDate = DateTime.Now;

                    payDate = nowDate.ToString();

                    if (MessageBox.Show("Do you want to pay ?", "Bill Payment Confimation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string sql = "INSERT INTO Hire_Payment VALUES (" + extraHourCharge + ", " + extraKMCharge + ", " + driverWaitingCharge + ", " + vehicleNightParkingCharge + ", " + driverOverNightStayCharge + ", " + totalHireAmount + ", '" + payDate + "', " + paymentTypeID + ", " + hireID + ")";

                        con.Open();

                        // Console.WriteLine(sql);

                        SqlCommand cmd = new SqlCommand(sql, con);
                        int rowsCount = cmd.ExecuteNonQuery();
                        if (rowsCount > 0)
                        {
                            MessageBox.Show("Payment Successful.");
                            con.Close();
                        }
                        else
                        {
                            MessageBox.Show("Contact with your IT Department!");
                        }
                    }
                }
            }
            catch (SqlException sqEx)
            {
                switch (sqEx.Number)
                {
                    case 2627:
                    case 547:
                    case 2601:
                        MessageBox.Show("Payment already paid. Thank you.");
                        break;

                    default:
                        MessageBox.Show(sqEx.Message);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            paymentTypeID = cmbPaymentType.SelectedValue.ToString();
            // Console.WriteLine(paymentTypeID);
        }

        private void txtHireID_TextChanged(object sender, EventArgs e)
        {
            hireID = txtHireID.Text;
        }

        private void txtPaidAmount_Click(object sender, EventArgs e)
        {
            txtPaidAmount.Clear();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new DashboardForm().Show();
        }
    }
}
