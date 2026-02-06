using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class CustomerClass : DBClass
    {
        public int customerID { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string contactNo { get; set; }
        public string licenseNo { get; set; }
        public string licenseExpDate { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Customer VALUES ('"+ name +"', '"+ address +"', "+ contactNo +", '"+ licenseNo +"', '"+ licenseExpDate +"')";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }

        public void update()
        {
            string sql = "UPDATE Customer SET Name = '" + name + "', Address = '" + address + "', Contact_No = " + contactNo + ", License_No = '" + licenseNo + "', License_Exp_Date = '" + licenseExpDate + "' WHERE Customer_ID = " + customerID + "";
            if (executeQuery(sql, funcType.Update))
            {
                view();
            }
        }

        public void delete()
        {
            string sql = "DELETE Customer WHERE Customer_ID = "+ customerID +"";
            if (executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }

        public void view()
        {
            string sql = "SELECT * FROM Customer";
            loadDataFuncInGridview(sql, loadTableGridView);
        }
    }
}
