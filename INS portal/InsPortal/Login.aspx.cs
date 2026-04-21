using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Login : System.Web.UI.Page
{
    Main objMain = new Main();
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void BtnLogin_Click(object sender, EventArgs e)
    {

        string userId = TxtUserName.Text.Trim();
        string password = ComputeSha256Hash(TxtPassword.Text);
        DataSet ds = objMain.checkuser(userId, password, "");
        if (ds.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string userName = ds.Tables[0].Rows[i]["UserId"].ToString();
                string organizationId = ds.Tables[0].Rows[i]["OrganizationId"].ToString();
                string systemUserId = ds.Tables[0].Rows[i]["SystemUserId"].ToString();

                Session["ManageSession"] = userName + ";" + organizationId + ";" + systemUserId;
                Response.Redirect("Default.aspx");
            }
        }
        else
        {
            TxtUserName.Text = "";
            TxtPassword.Text = "";
            lblError.Visible = true;
            lblError.Text = "Inviled user id or password!!!";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "showError", "showErrorMessage();", true);
        }
    }
    // Hashing Method (Same as before)
    private string ComputeSha256Hash(string rawData)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}