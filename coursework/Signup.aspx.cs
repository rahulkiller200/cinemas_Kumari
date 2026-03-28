using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI;

namespace cinemas_Kumari
{
    public partial class Signup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {
            string connStr = "Data Source=localhost:1521/XE;User ID=universe;Password=1111";

            OracleConnection conn = new OracleConnection(connStr);

            try
            {
                conn.Open();

                string query = "INSERT INTO LOGIN_USERS VALUES (:id,:username,:password)";

                OracleCommand cmd = new OracleCommand(query, conn);

                cmd.Parameters.Add(":uid", OracleDbType.Varchar2).Value = txtUserId.Text;
                cmd.Parameters.Add(":uname", OracleDbType.Varchar2).Value = txtUsername.Text;
                cmd.Parameters.Add(":pass", OracleDbType.Varchar2).Value = txtPassword.Text;

                cmd.ExecuteNonQuery();

                lblMsg.Text = "Signup Successful!";
            }
            catch (Exception ex)
            {
                lblMsg.Text = ex.Message;
            }
            finally
            {
                conn.Close();
            }
        }
    }
}