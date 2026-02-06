using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class PackageClass : DBClass
    {
        public int packageID { get; set; }
        public string packageName { get; set; }
        public string maximumKM { get; set; }
        public string basicHireCharge { get; set; }
        public string vehicleNightParkCharge { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Packages VALUES ('"+ packageName + "', "+ maximumKM + ", " + basicHireCharge + ", " + vehicleNightParkCharge + ")";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Packages SET Package_Name = '"+ packageName + "', Maximum_KM = "+ maximumKM + ", Basic_Hire_Charge = '" + basicHireCharge + "', Vehicle_Night_Park_Charge = '" + vehicleNightParkCharge + "' WHERE Package_ID = " + packageID + "";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Packages WHERE Package_ID = "+ packageID + "";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Packages";
            loadDataFuncInGridview(sql, loadTableGridView);
        }
    }

    
}
