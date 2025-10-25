using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace masterpage
{
    public partial class Usereg : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string w = "select state_id,state_name from STATE";
                DataSet ds = obj.fn_adapter(w);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "state_name";
                DropDownList1.DataValueField = "state_id";
                DropDownList1.DataBind();
            }
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string p = "select district_id,district_name from DISTRICT where state_id=" + DropDownList1.SelectedValue + "";
            DataSet ds = obj.fn_adapter(p);
            DropDownList2.DataSource = ds;
            DropDownList2.DataTextField = "district_name";
            DropDownList2.DataValueField = "district_id";
            DropDownList2.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select max(reg_id) from LOGIN";
            string maxregid = obj.fn_scalar(sel);
            int regid = 0;
            if (maxregid == "")
            {
                regid = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                regid = newregid + 1;
            }

            string ins = "insert into YOUSER values(" + regid + "," + DropDownList1.SelectedValue + "," + DropDownList2.SelectedValue + ",'" + TextBox1.Text + "'," + TextBox2.Text + ",'" + TextBox3.Text + "'," + TextBox4.Text + ",'" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "','available')";
            int i = obj.fn_nonquery(ins);
            if (i == 1)
            {
                string inslogin = "insert into LOGIN values(" + regid + ",'" + TextBox8.Text + "','" + TextBox9.Text + "','user')";
                int j = obj.fn_nonquery(inslogin);
                if (i == 1 && j == 1)
                {
                    Label12.Text = "Successfully Registered";
                }
                else
                {
                    Label12.Text = "Invalid Entry";
                }
            }
        }
    }
}
    