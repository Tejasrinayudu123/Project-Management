using BusinessLogic;
using PPM.UI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class RoleDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["database"].ConnectionString;
        private SqlDataAdapter adapt;
        RoleUI roleUI = new RoleUI();
        public void SaveRoleData()
        {
            
            SqlConnection cn = new SqlConnection(cs);
            cn.Open();
            Console.WriteLine("Connection established...!");
            Roles r = new Roles();
            r = roleUI.AddRole();
            string query = "insert into Role values(" + r.roleId + ",'" + r.roleName + "')";

            Console.WriteLine(query);
            SqlCommand cmd = new SqlCommand(query, cn);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine("( " + result + " row(s) affected)");
        }
        public void ReadRoleData()
        {
            using (SqlConnection cn = new SqlConnection(cs))
            {
                cn.Open();
                SqlCommand sqlCommand = new SqlCommand("SELECT * FROM Role", cn);
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Console.WriteLine("{0} {1}  \n", reader["RoleId"], reader["RoleName"]);

                    }
                }
                cn.Close();
            }

        }
        public void DeleteRoleById(int rid)
        {

            string query = "delete from Role where RoleId = " + rid + "";
            Console.WriteLine(query);
            SqlConnection cn = new SqlConnection(cs);
            cn.Open();
            Console.WriteLine("Connection established...!");
            SqlCommand cmd = new SqlCommand(query, cn);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result + "record deleted");
        }
    }

}

       

    
  
