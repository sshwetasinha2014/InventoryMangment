using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DashboardUserControl : System.Web.UI.UserControl
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string userName = "", organizationId = "", systemUserId = "";
    DataSet ds = new DataSet();
    Main objmain = new Main();
    Common objcom = new Common();
    string adminid = "", accountId = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["ManageSession"] != null)
        {
            string[] sessionValues = Session["ManageSession"].ToString().Split(';');
            if (sessionValues.Length == 3)
            {
                userName = sessionValues[0];
                organizationId = sessionValues[1];
                systemUserId = sessionValues[2];
            }
        }
        else
        {
            Response.Redirect("Login.aspx");
        }
    }
}