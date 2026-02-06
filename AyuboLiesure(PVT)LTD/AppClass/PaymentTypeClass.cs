using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AyuboLiesure_PVT_LTD.ComClass;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.AppClass
{
    internal class PaymentTypeClass : DBClass
    {
        public int id { get; set; }
        public string paymentType { get; set; }
        public DataGridView loadTableGridView { get; set; }

        public void insert()
        {
            string sql = "INSERT INTO Payment_Type VALUES ('" + paymentType + "')";
            if(executeQuery(sql, funcType.Insert))
            {
                view();
            }
        }
        public void update()
        {
            string sql = "UPDATE Payment_Type SET Payment_Type = '" + paymentType + "' WHERE Payment_Type_ID = '" + id + "'";
            if(executeQuery(sql, funcType.Update))
            {
                view();
            }
        }
        public void delete()
        {
            string sql = "DELETE Payment_Type WHERE Payment_Type_ID = " + id + "";
            if(executeQuery(sql, funcType.Delete))
            {
                view();
            }
        }
        public void view()
        {
            string sql = "SELECT * FROM Payment_Type";
            loadDataFuncInGridview(sql, loadTableGridView);  
        }
    }
}
