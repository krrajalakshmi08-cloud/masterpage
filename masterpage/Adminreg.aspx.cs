using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace masterpage
{
    public partial class Adminreg : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }



        protected void btnRegister_Click(object sender, EventArgs e)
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

            string ins = "insert into ADMIN values(" + regid + ",'" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "')";
            int i = obj.fn_nonquery(ins);
            if (i == 1)
            {
                string inslogin = "insert into LOGIN values(" + regid + ",'" + TextBox4.Text + "','" + TextBox5.Text + "','admin')";
                int j = obj.fn_nonquery(inslogin);
                if (i == 1 && j == 1)
                {
                    Label6.Text = "Successfully Registered";
                }
                else
                {
                    Label6.Text = "Invalid Entry";
                }
            }
        }
    }
}