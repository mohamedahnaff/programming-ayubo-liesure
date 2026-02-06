using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class RentRateClass : DBClass
    {
        public int rentRateID { get; set; }
        public string rentRatePerDay { get; set; }
        public string rentRatePerWeek { get; set; }
        public string rentRatePerMonth { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Rent_Rate VALUES ("+ rentRatePerDay + ", "+ rentRatePerWeek + ", "+ rentRatePerMonth + ")";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Rent_Rate SET Rate_per_Day = "+ rentRatePerDay + ", Rate_per_Week = "+ rentRatePerWeek + ", Rate_per_Month = "+ rentRatePerMonth + " WHERE Rate_ID = "+ rentRateID + "";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Rent_Rate WHERE Rate_ID = "+ rentRateID + "";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Rent_Rate";
            loadDataFuncInGridview(sql, loadTableGridView);
        }
    }
}
