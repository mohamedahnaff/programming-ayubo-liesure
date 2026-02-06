using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{  

    internal class VehicleClass : DBClass
    {
        public string vehicleNo { get; set; }
        public string vehicleName { get; set; }
        public string seats { get; set; }
        public string insuranceNo { get; set; }
        public string insuranceExpDate { get; set; }
        public string licenseNo { get; set; }
        public string licenseExpDate { get; set; }
        public string fuelTypeID { get; set; }
        public string vehicleTypeID { get; set; }
        public string workshopID { get; set; }
        public string vehicleNightParkingChargeperDay { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Vehicle VALUES ('"+ vehicleNo + "', '"+ vehicleName + "', "+ seats + ", '"+ insuranceNo + "', '"+ insuranceExpDate + "', '"+ licenseNo + "', '"+ licenseExpDate + "', '" + vehicleNightParkingChargeperDay + "', " + fuelTypeID +", "+ vehicleTypeID +", "+ workshopID +")";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Vehicle SET Vehicle_No = '" + vehicleNo + "', V_Name = '" + vehicleName + "', Seats = " + seats + ", Insurance_No = '" + insuranceNo + "', Insurance_Exp_Date = '" + insuranceExpDate + "', License_No = '" + licenseNo + "', License_Exp_Date = '" + licenseExpDate + "', Vehicle_Night_ParkChargeper_Day = '" + vehicleNightParkingChargeperDay + "', Fuel_Type_ID = " + fuelTypeID + ", Vehicle_Type_ID = " + vehicleTypeID + ", Workshop_ID = " + workshopID + " WHERE Vehicle_No = '"+ vehicleNo +"'";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Vehicle WHERE Vehicle_No = '"+ vehicleNo +"'";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Vehicle";
            loadDataFuncInGridview(sql, loadTableGridView);            
        }

        public void loadFuelTypeFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Fuel_Type";
            loadFKInfoInComboBox(sql, comboBox, "Fuel_Type_ID", "Type");
        }
        public void loadVehicleTypeFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Vehicle_Type";
            loadFKInfoInComboBox(sql, comboBox, "Vehicle_Type_ID", "Vehicle_Type_Name");
        }
        public void loadWorkshopFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Workshop";
            loadFKInfoInComboBox(sql, comboBox, "Workshop_ID", "Name");
        }

    }
}
