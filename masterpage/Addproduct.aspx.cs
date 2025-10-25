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
    public partial class Addproduct : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string g = "select category_id,category_name from CATEGORY";
                DataSet ds = obj.fn_adapter(g);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "category_name";
                DropDownList1.DataValueField = "category_id";
                DropDownList1.DataBind();
            }
        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            string u = "~/img/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(u));
            string p = "insert into PRODUCT values(" + DropDownList1.SelectedItem.Value + ",'"+TextBox1.Text+"','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + u + "','" + TextBox5.Text + "','available')";
            int i = obj.fn_nonquery(p);
            if (i == 1)
            {
                Label8.Visible = true;
                Label8.Text = "product added successfully";
            }
            else
            {
                Label8.Text = "unable to add product";
            }
        }
    }
}