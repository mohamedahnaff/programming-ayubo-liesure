using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AyuboLiesure_PVT_LTD.ComClass
{
    enum funcType
    {
        Insert,
        Update,
        Delete
    }

    internal class DBClass
    {
        SqlConnection con = new SqlConnection(@"Data Source=AHNAFF7;Initial Catalog=Ayubo_Leisure_PVT_LTD;Integrated Security=True");

        public bool executeQuery(string sql, funcType FuncType)
        {
            bool functionRunStatus = false;
            string Message = "";
            bool functionStatus = false;

            try
            {
                if (FuncType == funcType.Update)
                {
                    if (MessageBox.Show("Do you want to update ? ", "Update Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        functionRunStatus = true;
                        Message = "Updated Successfully...";
                    }

                }
                else if (FuncType == funcType.Delete)
                {
                    if (MessageBox.Show("Do you want to delete ? ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        functionRunStatus = true;
                        Message = "Deleted Successfully...";
                    }

                }
                else if (FuncType == funcType.Insert)
                {
                    functionRunStatus = true;
                    Message = "Data Inserted Successfully...";
                }

                if (functionRunStatus)
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(sql, con);
                    int rowsCount = cmd.ExecuteNonQuery();
                    if (rowsCount > 0)
                    {
                        MessageBox.Show(Message);
                        functionStatus = true;
                    }
                    else
                    {
                        MessageBox.Show("Contact with your IT Department!");
                    }

                    
                }
            }

            catch (SqlException sqlEx)
            {
                MessageBox.Show(sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            con.Close();

            return functionStatus;
        }

        public void loadDataFuncInGridview(string sql, DataGridView LoadTable)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                LoadTable.DataSource = dt;
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show(sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void loadFKInfoInComboBox(string sql, ComboBox comboBox, string idColumnName, string nameColumnName)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox.DataSource = dt;
                comboBox.DisplayMember = nameColumnName;
                comboBox.ValueMember = idColumnName;
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show(sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

    }
}
