using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Masterpage_eaxmple
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HttpCookie ck = Request.Cookies["RememberUser"];

                if (ck != null)
                {
                    txtUsername.Text = ck.Value;
                    CheckBox1.Checked = true;
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                msg.Text = "Please enter username and password";
                return;
            }

            if (txtUsername.Text == "admin" && txtPassword.Text == "admin123")
            {
                Session["User"] = txtUsername.Text;

                if (CheckBox1.Checked)
                {
                    HttpCookie c = new HttpCookie("RememberUser", txtUsername.Text);
                    c.Expires = DateTime.Now.AddDays(7);
                    Response.Cookies.Add(c);
                }
                else
                {
                    HttpCookie c = new HttpCookie("RememberUser");
                    c.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(c);
                }
                Response.Redirect("Studentaspx.aspx");
            }
            else
            {
                msg.Text = "Invalid username or password.";
            }
        }
    }
}