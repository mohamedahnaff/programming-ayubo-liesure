using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class RentalPaymentClass : DBClass
    {

        SqlConnection con = new SqlConnection(@"Data Source=AHNAFF7;Initial Catalog=Ayubo_Leisure_PVT_LTD;Integrated Security=True");

        public double ratePerMonth { get; set; }
        public double ratePerWeek { get; set; }
        public double ratePerDay { get; set; }

        public int TamountofDays { get; set; }
        public int TamountofWeeks { get; set; }
        public int TamountofMonths { get; set; }
        public int totalDriverAmount { get; set; }
        public int totalVehicleAmount { get; set; }

        public string rentalID { get; set; }
        public string driverCharge { get; set; }
        public string vehicleCharge { get; set; }
        public int totalAmount { get; set; }
        public string payDate { get; set; }
        public string paymentTypeID { get; set; }

        public int totalRentalDays { get; set; }
        public float paidAmount { get; set; }

        
        public void payFunc()
        {
            try
            {
                if (totalAmount <= paidAmount)
                {
                    DateTime nowDate = DateTime.Now;

                    payDate = nowDate.ToString();


                    if (MessageBox.Show("Do you want to pay ?", "Bill Payment Confimation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string sql = "INSERT INTO Rental_Payment VALUES (" + driverCharge + ", " + vehicleCharge + ", '" + payDate + "', " + totalAmount + ", " + paymentTypeID + ", " + rentalID + ")";

                        con.Open();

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
                else
                {
                    MessageBox.Show("Please settle your full Amount...");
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
                        con.Close();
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

        public void loadPaymentTypeFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Payment_Type";
            loadFKInfoInComboBox(sql, comboBox, "Payment_Type_ID", "Payment_Type");
        }

    }
}
