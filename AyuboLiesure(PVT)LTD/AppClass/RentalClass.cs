using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class RentalClass : DBClass
    {
        public int rentalID { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        public string customerID { get; set; }
        public string driverID { get; set; }
        public string vehicleNo { get; set; }
        public DateTime nowDate { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            nowDate = DateTime.Now;
            string sql = "INSERT INTO Rental VALUES ('"+ nowDate + "', '"+ startDate + "', '"+ endDate + "', "+ customerID + ", "+ driverID + ", '"+ vehicleNo + "')";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            nowDate = DateTime.Now;
            string sql = "UPDATE Rental SET Booking_Date = '" + nowDate + "', Start_Date = '" + startDate + "', End_Date = '" + endDate + "', Customer_ID = " + customerID + ", Driver_ID = " + driverID + ", Vehicle_No = '" + vehicleNo + "' WHERE Rental_ID = "+ rentalID +"";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Rental WHERE Rental_ID = "+ rentalID +"";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Rental";
            loadDataFuncInGridview(sql, loadTableGridView);
        }


        public void loadCustomerFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Customer";
            loadFKInfoInComboBox(sql, comboBox, "Customer_ID", "Name");
        }
        public void loadDriverFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Driver";
            loadFKInfoInComboBox(sql, comboBox, "Driver_ID", "D_Name");
        }
        public void loadVehicleFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Vehicle";
            loadFKInfoInComboBox(sql, comboBox, "Vehicle_No", "Name");
        }
    }
}
