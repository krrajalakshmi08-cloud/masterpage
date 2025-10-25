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
    public partial class billpg : System.Web.UI.Page
    {

        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

            grandtotal();
            string f = "SELECT dbo.BILL.user_id, dbo.BILL.bill_id, dbo.BILL.grand_total, dbo.BILL.bill_date, dbo.YOUSER.user_id AS Expr1, dbo.YOUSER.name, dbo.YOUSER.email, dbo.YOUSER.phone, dbo.YOUSER.address FROM dbo.BILL INNER JOIN dbo.YOUSER ON dbo.BILL.user_id = dbo.YOUSER.user_id where dbo.bill.user_id=" + Session["userid"] + "and dbo.bill.bill_id=" + Session["billid"] + "";
            SqlDataReader dr = obj.fn_reader(f);
            if (dr.Read())
            {
                Label1.Text = dr["name"].ToString();
                Label3.Text = dr["address"].ToString();
                Label4.Text = dr["phone"].ToString();
              
                Label2.Text = dr["email"].ToString();

            }
            string j = "SELECT dbo.ORDERS.quantity, dbo.ORDERS.sub_total, dbo.PRODUCT.name, dbo.PRODUCT.price FROM dbo.ORDERS INNER JOIN dbo.PRODUCT ON dbo.ORDERS.product_id = dbo.PRODUCT.product_id  where dbo.ORDERS.user_id=" + Session["userid"] + "and dbo.ORDERS.order_status='order'";
            DataSet ds = obj.fn_adapter(j);
            gridview1.DataSource = ds;
            gridview1.DataBind();
        }
        public void grandtotal() 
        {
            string j = "select sum(sub_total) from ORDERS where user_id=" + Session["userid"] + "and order_status='order'";
            string sd = obj.fn_scalar(j);
            Label5.Text = sd;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("payment.aspx");
        }
    }
}