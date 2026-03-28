using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace cinemas_Kumari
{
    public partial class ViewMovies : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        void LoadMovies()
        {
            string connStr = "User Id=universe;Password=1111;Data Source=localhost:1521/XE";

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                string sql = "SELECT * FROM MOVIE";

                OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }
}