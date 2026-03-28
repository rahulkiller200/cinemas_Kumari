using System;
using Oracle.ManagedDataAccess.Client;

namespace cinemas_Kumari
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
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

                    if (dr.Read())
                    {
                        Session["user"] = txtUsername.Text;
                        Response.Redirect("ViewMovies.aspx");
                    }
                    else
                    {
                        lblMsg.Text = "Invalid Login!";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = ex.Message;
            }
        }
    }
}