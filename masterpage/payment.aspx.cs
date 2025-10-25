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
    public partial class jaba : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                grandtotal();
              
            }
        }
        public void grandtotal()
        {
            string j = "select sum(sub_total) from ORDERS where user_id=" + Session["userid"] + "and order_status='order'";
            string sd = obj.fn_scalar(j);
            txtPayAmount.Text = sd;
         
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string kl = "insert into ACCOUNTS values(" + Session["userid"] + ",'" + ddlAccType.SelectedItem.Text + "','" + txtAccNumber.Text + "','" + txtBalance.Text + "')";
            int i = obj.fn_nonquery(kl);
            if (i == 1)
            {
                pnlPayment.Visible = true;
                pnlAccount.Visible = false;
            }
            else
            {
                pnlAccount.Visible = true;
                pnlPayment.Visible = false;
            }


        }

        protected void btnPay_Click(object sender, EventArgs e)
        {
            bal2.ServiceClient obj3 = new bal2.ServiceClient();
            string o = obj3.balancheck(txtAccNumber.Text);
            int r = Convert.ToInt32(txtPayAmount.Text);
            int n = Convert.ToInt32(o);
            if (n < r)
            {
                lblPayStatus.Text = "insufficent balance";
            }
            else
            {
                string f = "select product_id from ORDERS where user_id=" + Session["userid"] + "and order_status='order'";
                SqlDataReader dr = obj.fn_reader(f);
                List<string> pdlist = new List<string>();
                while (dr.Read())
                {
                    pdlist.Add((dr["product_id"].ToString()));
                }
                foreach (string productid in pdlist)
                {
                    string d = "select * from ORDERS where product_id=" + productid + "and user_id=" + Session["userid"] + "";
                    SqlDataReader dv = obj.fn_reader(d);
                    string qty = "";
                    while (dv.Read())
                    {

                        qty = (dv["quantity"].ToString());
                    }
                    string vb = "update ORDERS set order_status='payed' where user_id=" + Session["userid"] + "and product_id=" + productid + "";
                    int i = obj.fn_nonquery(vb);


                    string b = "select product_stock from PRODUCT where product_id=" + productid + "";
                    string ni = obj.fn_scalar(b);
                    int oldStock = Convert.ToInt32(ni);

                    int orderedQty = Convert.ToInt32(qty);

                    int updatedStock = oldStock - orderedQty;

                    string up = "update PRODUCT set product_stock=" + updatedStock + " where product_id=" + productid;
                    int aw = obj.fn_nonquery(up);

                }
                string df = "select balance_amount from ACCOUNTS where user_id=" + Session["userid"] + "and acc_no='" + txtAccNumber.Text + "'";
                string gh = obj.fn_scalar(df);
                int jk = Convert.ToInt32(gh);
                int kl = Convert.ToInt32(txtPayAmount.Text);
                int ds = jk - kl;



                int uid = Convert.ToInt32(Session["userid"]);
                int j = obj3.amountreduce(txtAccNumber.Text, uid, ds);
                lblPayStatus.Text = "payed";
            }
        }


        protected void txtAccNumber_TextChanged(object sender, EventArgs e)
        {
            string p = "select count(acc_no) from ACCOUNTS where user_id=" + Session["userid"] + "and acc_no=" + txtAccNumber.Text + "";
            string f = obj.fn_scalar(p);
            int r = Convert.ToInt32(f);
            if (r == 1)
            {
                pnlPayment.Visible = true;
                pnlAccount.Visible = false;

            }
            else
            {
                pnlAccount.Visible = true;
                pnlPayment.Visible = false;
            }
        }
    }
}