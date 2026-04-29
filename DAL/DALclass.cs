using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace DAL
{
    public class DALclass
    {
        public int InsertData(string username, string password)
        {
            int i = 0;
            SqlConnection con = new SqlConnection("Data Source=ASHOK\\SQLEXPRESS;Initial Catalog=loginpage;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into  login values ('" + username + "', '" + password + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();
            return i;
        }
    }
}
