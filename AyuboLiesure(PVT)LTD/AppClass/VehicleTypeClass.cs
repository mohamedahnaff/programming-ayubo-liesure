using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class VehicleTypeClass : DBClass
    {
        public int vehicleTypeID { get; set; }
        public string vehicleType { get; set; }
        public string rateID { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Vehicle_Type VALUES ('"+ vehicleType + "', "+ rateID + ")";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Vehicle_Type SET Vehicle_Type_Name = '"+ vehicleType + "', Rate_ID = "+ rateID + " WHERE Vehicle_Type_ID = "+ vehicleTypeID + "";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Vehicle_Type WHERE Vehicle_Type_ID = "+ vehicleTypeID + "";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Vehicle_Type";
            loadDataFuncInGridview(sql, loadTableGridView);
        }

        public void loadRentRateFK(ComboBox comboBox)
        {
            string sql = "SELECT * FROM Rent_Rate";
            loadFKInfoInComboBox(sql, comboBox, "Rate_ID", "Rate_per_Day");
        }
    }
}
