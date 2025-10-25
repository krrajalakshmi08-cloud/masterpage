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
    public partial class WebForm1 : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                grid_view();
                grand_total();

            }
        }
        public void grid_view()
        {
            string p = "SELECT dbo.CART.cart_id, dbo.PRODUCT.name, dbo.PRODUCT.image, dbo.PRODUCT.price, dbo.CART.sub_total, dbo.CART.quantity FROM dbo.CART INNER JOIN dbo.PRODUCT ON dbo.CART.product_id = dbo.PRODUCT.product_id where dbo.CART.user_id=" + Session["userid"] + " and dbo.CART.cart_status=1";
            DataSet ds = obj.fn_adapter(p);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }
        public void grand_total()
        {
            string p = "select sum(sub_total) from CART where user_id=" + Session["userid"] + " and cart_status=1";
            string f = obj.fn_scalar(p);
            if (f == "")
                Label4.Text = "no products in cart";
            else
            {
                Label3.Text = f;
            }
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            grid_view();
        }
    

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string f = "delete from CART where cart_id=" + getid + "";
            int w = obj.fn_nonquery(f);
            grid_view();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            grid_view();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {

            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string f = "SELECT dbo.PRODUCT.price FROM dbo.CART INNER JOIN dbo.PRODUCT ON dbo.CART.product_id = dbo.PRODUCT.product_id";
            string a = obj.fn_scalar(f);
            int k = Convert.ToInt32(a);
            TextBox textqty = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];



            string d = "update CART set quantity=" + textqty.Text + " where cart_id=" + getid + "";


            int v = obj.fn_nonquery(d);

            string c = "select quantity from CART where cart_id=" + getid + "";
            string jj = obj.fn_scalar(c);
            int getsub = Convert.ToInt32(jj);
            string fg = "update CART set sub_total=" + getsub * k + "where cart_id=" + getid + "";
            int l = obj.fn_nonquery(fg);
            GridView1.EditIndex = -1;
            grid_view();
            grand_total();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string f = "select product_id from CART where user_id=" + Session["userid"] + " and cart_status=1";
            SqlDataReader dr = obj.fn_reader(f);
            List<string> pdlist = new List<string>();
            while (dr.Read())
            {
                pdlist.Add((dr["product_id"].ToString()));
            }
            foreach (string productid in pdlist)
            {
                string d = "select * from CART where product_id=" + productid + " and user_id=" + Session["userid"] + "";
                SqlDataReader dv = obj.fn_reader(d);
                string subtotal = "", qty = "";
                while (dv.Read())
                {
                    subtotal = (dv["sub_total"].ToString());
                    qty = (dv["quantity"].ToString());
                }
                string w = "insert into ORDERS values(" + Session["userid"] + "," + productid + ",'" + DateTime.Now.ToString("yyyy-MM-dd") + "'," + qty + ",'order'," + subtotal + ")";
                int i = obj.fn_nonquery(w);


                string k = "update CART set cart_status=0 where product_id=" + productid + "";
                int g = obj.fn_nonquery(k);
                string b = "select product_stock from PRODUCT where product_id=" + productid + "";
                string ni = obj.fn_scalar(b);
                int currentStock = Convert.ToInt32(ni);

                int orderedQty = Convert.ToInt32(qty);

                int updatedStock = currentStock - orderedQty;

                string up = "update PRODUCT set product_stock=" + updatedStock + " where product_id=" + productid;
                int kl = obj.fn_nonquery(up);

            }
            string a = "select sum(sub_total) from ORDERS where user_id=" + Session["userid"] + " and order_status='order'";
            string l = obj.fn_scalar(a);

            string q = "insert into BILL values(" + Session["userid"] + "," +l+ ",'" + DateTime.Now.ToString("yyyy-MM-dd").ToString() + "')";
            int t = obj.fn_nonquery(q);
            string gt = "select max(bill_id) from BILL where user_id=" + Session["userid"] + "";
            string h = obj.fn_scalar(gt);
            int aq = Convert.ToInt32(h);
            Session["billid"] = aq;
            if (t == 1)
            {
                grid_view();
                Response.Redirect("billpg.aspx");
                Label4.Text = "success";
            }
        }
    }
}