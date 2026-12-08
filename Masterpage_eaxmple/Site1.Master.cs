using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Masterpage_eaxmple
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] != null)
            {
                lblWelcome.Text = "Welcome, " + Session["user"].ToString();
                btnLogout.Visible = true;
            }   
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // clear the Remember Me cookie
            HttpCookie c = new HttpCookie("RememberUser");
            c.Expires = DateTime.Now.AddDays(-1);
            Response.Cookies.Add(c);

            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}