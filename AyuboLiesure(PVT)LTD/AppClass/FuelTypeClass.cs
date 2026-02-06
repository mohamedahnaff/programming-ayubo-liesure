using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class FuelTypeClass : DBClass
    {
        public int fuelTypeID { get; set; }
        public string fuelType { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Fuel_Type VALUES ('"+ fuelType +"')";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Fuel_Type SET Type = '"+ fuelType + "' WHERE Fuel_Type_ID = "+ fuelTypeID + "";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Fuel_Type WHERE Fuel_Type_ID = "+ fuelTypeID + "";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Fuel_Type";
            loadDataFuncInGridview(sql, loadTableGridView);
        }
    }

}
