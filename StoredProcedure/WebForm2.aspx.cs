using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace StoredProcedure
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "sp_login";

            cmd.Parameters.AddWithValue("@una", TextBox1.Text);
            cmd.Parameters.AddWithValue("@pw", TextBox2.Text);

            string id = obj.Scalar(cmd);
            if(id=="1")
            {
                SqlCommand cmd1 = new SqlCommand();
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.CommandText = "sp_GetId";

                cmd1.Parameters.AddWithValue("@una", TextBox1.Text);
                cmd1.Parameters.AddWithValue("@pw", TextBox2.Text);
                string uid = obj.Scalar(cmd1);
                Session["uid"] = uid;
                Response.Redirect("Profileview.aspx");
            }
            else
            {
                Label1.Text = "Invalid";
            }
        }
    }
}