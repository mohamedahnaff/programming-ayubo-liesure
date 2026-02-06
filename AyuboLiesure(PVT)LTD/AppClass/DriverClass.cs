using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class DriverClass : DBClass
    {
        public int driverID { get; set; }
        public string name { get; set; }
        public string age { get; set; }
        public string address { get; set; }
        public string contactNo { get; set; }
        public string licenseNo { get; set; }
        public string licenseExpDate { get; set; }
        public string chargePerDay { get; set; }
        public string overnightCharge { get; set; }
        public string waitingCharge { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Driver VALUES ('"+ name + "', "+ age + ", '"+ address + "', "+ contactNo + ", '"+ licenseNo + "', '"+ licenseExpDate + "', '" + chargePerDay + "', '" + overnightCharge + "', '" + waitingCharge + "')";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Driver SET Name = '" + name + "', Age = " + age + ", Address = '" + address + "', Contact_No = " + contactNo + ", License_No = '" + licenseNo + "', License_Exp_Date = '" + licenseExpDate + "', Charge_per_Day =  '" + chargePerDay + "', Overnight_Charge_per_Day = '" + overnightCharge + "', Waiting_Charge_per_Day = '" + waitingCharge + "' WHERE Driver_ID = " + driverID + "";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Driver WHERE Driver_ID = "+ driverID +"";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Driver";
            loadDataFuncInGridview(sql, loadTableGridView);
        }
    }
}
