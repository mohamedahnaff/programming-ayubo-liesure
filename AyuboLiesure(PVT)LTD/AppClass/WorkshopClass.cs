using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class WorkshopClass : DBClass
    {
        public int workshopID { get; set; }
        public string workshopName { get; set; }
        public string address { get; set; }
        public string contactNo { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Workshop VALUES ('"+ workshopName + "', '"+ address + "', "+ contactNo + ")";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Workshop SET Name = '" + workshopName + "', Address = '"+ address + "', Contact_No = "+ contactNo + " WHERE Workshop_ID = "+ workshopID + "";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Workshop WHERE Workshop_ID = 1";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Workshop";
            loadDataFuncInGridview(sql, loadTableGridView);
        }
    }
}
