using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace masterpage
{
    public partial class Addcategory : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string u = "~/img/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(u));
            string p = "insert into CATEGORY values('" + TextBox1.Text + "','" + u + "','" + TextBox2.Text + "','available')";
            int i =obj.fn_nonquery(p);
            if (i == 1)
            {
                Label4.Visible = true;
                Label4.Text = "category added successfully";
            }
            else
            {
                Label4.Text = "unable to add category";
            }
        }
    }
}