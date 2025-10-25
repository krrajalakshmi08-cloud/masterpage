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
    public partial class prodctdetail : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sel = "select * from PRODUCT where product_id='" + Session["prdid"] + "'";
                SqlDataReader dr = obj.fn_reader(sel);
                while (dr.Read())
                {

                    Image1.ImageUrl = dr["image"].ToString();


                    Label1.Text = dr["name"].ToString();
                    Label2.Text = dr["description"].ToString();
                    Label3.Text = " ₹" + dr["price"].ToString();
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int qty;
            string p = TextBox1.Text;
            if (p == "")
            {
                qty = 0;
                TextBox1.Text = Convert.ToString(qty);
            }
            else
            {
                int newqty = Convert.ToInt32(TextBox1.Text);
                qty = newqty + 1;
                TextBox1.Text = Convert.ToString(qty);

            }

            
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int qty;
            string p = TextBox1.Text;
            if (p == "")
            {
                qty = 0;
                TextBox1.Text = Convert.ToString(qty);
            }

            else
            {

                int newqty = Convert.ToInt32(TextBox1.Text);
                qty = newqty - 1;
                TextBox1.Text = Convert.ToString(qty);

            }

            
        }

        protected void AddToCartButton_Click(object sender, EventArgs e)
        {
            int qty = Convert.ToInt32(TextBox1.Text);
            string price = "select price from  PRODUCT where product_id='" + Session["prdid"] + "'";
            string p = obj.fn_scalar(price);
            decimal subtot = 0;
            subtot += Convert.ToInt32(qty) * Convert.ToDecimal(p);

            string addcart = "insert into CART values(" + Session["userid"] + "," + Session["prdid"] + "," + qty + "," + subtot + ",1)";
            int i = obj.fn_nonquery(addcart);
            if(i==1)
            {
                Label5.Text = "added";
                Label5.Visible = true;
            }
        }

        protected void ContinueButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("viewcart.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserHome.aspx");
        }
    }
}