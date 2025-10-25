using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace masterpage
{
    public partial class feedback : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string h = "insert into FEEDBACK values(" + Session["userid"] + ",'" + txtFeedback.Text + "','nill',1)";
            int i = obj.fn_nonquery(h);
            if(i==1)
            {
                Label1.Visible= true;
            }
            else
            {
                Label1.Visible = false;
            }
        }
    }
}