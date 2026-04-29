using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using BLL;

namespace ThreeTierArchitecture
{
    public partial class login : System.Web.UI.Page
    {
        BLLclass objb = new BLLclass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            objb.InsertData(username, password);
             Response.Write("Data Inserted Successfully");
        }
    }
}