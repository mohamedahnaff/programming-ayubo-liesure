using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class HireClass : DBClass
    {
        public int hireID { get; set; }
        public string startingKMReading { get; set; }
        public string endingKMReading { get; set; }
        public string maximumHours { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string extraChargePerHour { get; set; }
        public string extraChargePerKM { get; set; }
        public string customerID { get; set; }
        public string packageID { get; set; }
        public string driverID { get; set; }
        public string vehicleNo { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Hire VALUES ("+ startingKMReading + ", "+ endingKMReading + ", "+ maximumHours + ", '"+ startDate + "', '"+ endDate +"', '"+ startTime +"', '"+ endTime +"', '"+ extraChargePerHour + "', '"+ extraChargePerKM + "', "+ customerID + ", "+ packageID + ", "+ driverID + ", '"+ vehicleNo + "')";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Hire SET Starting_KM_Reading = " + startingKMReading + ", Ending_KM_Reading = " + endingKMReading + ", Maximum_Hours = " + maximumHours + ", Start_Date = '" + startDate + "', End_Date = '" + endDate + "', Start_Time = '" + startTime + "', End_Time = '" + endTime + "', Extra_Charge_per_Hour = " + extraChargePerHour + ", Extra_Charge_per_KM = " + extraChargePerKM + ", Customer_ID = " + customerID + ", Package_ID = " + packageID + ", Driver_ID = " + driverID + ", Vehicle_No = '" + vehicleNo + "' WHERE Hire_ID = "+ hireID +"";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Hire WHERE Hire_ID = "+ hireID +"";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Hire";
            loadDataFuncInGridview(sql, loadTableGridView);
        }


        public void loadCustomerFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Customer";
            loadFKInfoInComboBox(sql, comboBox, "Customer_ID", "Name");
        }
        public void loadPackageFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Packages";
            loadFKInfoInComboBox(sql, comboBox, "Package_ID", "Package_Name");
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
