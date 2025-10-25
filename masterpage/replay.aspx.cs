using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;

namespace masterpage
{
    public partial class replay : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "select admin_email from ADMIN where admin_id=" + Session["userid"] + "";
            SqlDataReader dr = obj.fn_reader(s);
            while (dr.Read())
            {
                txtFrom.Text = dr["admin_email"].ToString();
            }
            string z = "SELECT dbo.YOUSER.email FROM dbo.YOUSER INNER JOIN dbo.FEEDBACK ON dbo.YOUSER.user_id = dbo.FEEDBACK.user_id where dbo.FEEDBACK.user_id= " + Session["Fid"] + "";
            SqlDataReader dr1 = obj.fn_reader(z);
            while (dr1.Read())
            {
                txtTo.Text = dr1["email"].ToString();
            }

        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string s = "select admin_name from ADMIN where admin_id=" + Session["userid"] + "";
            string cv = obj.fn_scalar(s);
            string z = "SELECT dbo.YOUSER.name FROM dbo.YOUSER INNER JOIN dbo.FEEDBACK ON dbo.YOUSER.user_id = dbo.FEEDBACK.user_id where dbo.FEEDBACK.user_id=" + Session["Fid"] + "";
            string gh = obj.fn_scalar(z);

            SendEmail2(cv, txtFrom.Text, "oftk dbbf tzjs emdi", gh, txtTo.Text, txtSubject.Text, txtBody.Text);

        }
        public static void SendEmail2(string yourname, string yourGmailUserName, string yourGmailPassword, string tonaame, string toEmail, string subject, string body)

        {
            string to = toEmail; //To address    
            string from = yourGmailUserName; //From address    
            MailMessage message = new MailMessage(from, to);

            string mailbody = body;
            message.Subject = subject;
            message.Body = mailbody;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
            System.Net.NetworkCredential basicCredential1 = new
            System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
            client.EnableSsl = true;
            client.UseDefaultCredentials = true;
            client.Credentials = basicCredential1;
            try
            {
                client.Send(message);
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}