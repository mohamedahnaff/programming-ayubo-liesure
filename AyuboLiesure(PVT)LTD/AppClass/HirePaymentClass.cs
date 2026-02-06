using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class HirePaymentClass : DBClass
    {
        public int hirePaymentID { get; set; }
        public string basicHireCharge { get; set; }
        public string extraHourCharge { get; set; }
        public string extraKMCharge { get; set; }
        public string waitingCharge { get; set; }
        public string vehicleNightParkCharge { get; set; }
        public string overnightStayCharge { get; set; }
        public string totalAmount { get; set; }
        public string paymentTypeID { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Hire_Payment VALUES ("+ basicHireCharge + ", " + extraHourCharge + ", " + extraKMCharge + ", " + waitingCharge + ", " + vehicleNightParkCharge + ", " + overnightStayCharge + ", " + totalAmount + ", " + paymentTypeID + ")";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Hire_Payment SET Basic_Hire_Charge = " + basicHireCharge + ", Extra_Hour_Charge = " + extraHourCharge + ", Extra_KM_Charge = " + extraKMCharge + ", Waiting_Charge = " + waitingCharge + ", Vehicle_Night_Parking_Charge = " + vehicleNightParkCharge + ", Overnight_Stay_Charge = " + overnightStayCharge + ", Total_Amount = " + totalAmount + ", Payment_Type_ID = " + paymentTypeID + " WHERE Hire_Payment_ID = " + hirePaymentID + "";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Hire_Payment WHERE Hire_Payment_ID = "+ hirePaymentID +"";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Hire_Payment";
            loadDataFuncInGridview(sql, loadTableGridView);
        }

        public void loadPaymentTypeFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Payment_Type";
            loadFKInfoInComboBox(sql, comboBox, "Payment_Type_ID", "Payment_Type");
        }
    }
}
