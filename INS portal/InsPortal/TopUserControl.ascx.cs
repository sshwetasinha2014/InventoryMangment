using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TopUserControl : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        // Clear all session data
        Session.Clear();
        Session.Abandon();

        // Optionally, clear authentication cookie if using Forms Auth
        if (Request.Cookies[".ASPXAUTH"] != null)
        {
            Response.Cookies[".ASPXAUTH"].Expires = DateTime.Now.AddDays(-1);
        }

        // Redirect to Login page
        Response.Redirect("~/Login.aspx");
    }

}