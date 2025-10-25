using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace masterpage
{
    public partial class viefeedback : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string f = "SELECT dbo.YOUSER.user_id, dbo.YOUSER.name, dbo.FEEDBACK.feedback, dbo.FEEDBACK.Id FROM dbo.YOUSER INNER JOIN dbo.FEEDBACK ON dbo.YOUSER.user_id = dbo.FEEDBACK.user_id";
                DataSet ds = obj.fn_adapter(f);
                gridview1.DataSource = ds;
                gridview1.DataBind();
            }
        }

        protected void LinkButton1_Command1(object sender, CommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["Fid"] = getid;
            Response.Redirect("replay.aspx");
        }
    }
}