using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Cinemas_kumari
{
    public partial class Show_Details : System.Web.UI.Page
    {
        protected TextBox txtPassword;
        protected TextBox txtUsername;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnShhow(object sender, EventArgs e)
        {
            try
            {
                string connStr = "User Id=universe;Password=1111;Data Source=localhost:1521/XE";

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();

                    string sql = "SELECT * FROM LOGIN_USERS WHERE USERNAME=:u AND USER_PASSWORD=:p";

                    OracleCommand cmd = new OracleCommand(sql, conn);
                    cmd.Parameters.Add(":u", txtUsername.Text);
                    cmd.Parameters.Add(":p", txtPassword.Text);

                    OracleDataReader dr = cmd.ExecuteReader();
                }
            } catch { }
        }
    }
}
