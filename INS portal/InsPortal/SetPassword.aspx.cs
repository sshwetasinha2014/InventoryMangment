using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Drawing;

public partial class SetPassword : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string queryToken = Request.QueryString["token"];
            if (!string.IsNullOrEmpty(queryToken))
            {
                ViewState["UserToken"] = queryToken;
            }
            else
            {
                lblMsg.ForeColor = Color.Red;
                lblMsg.Text = "Invalid Link: Token is missing.";
                btnSetPassword.Enabled = false;
            }
        }
    }

    protected void btnSetPassword_Click(object sender, EventArgs e)
    {
        string currentToken = ViewState["UserToken"] as string;

        if (string.IsNullOrEmpty(currentToken))
        {
            lblMsg.Text = "Session Expired. Please click the link from your email again.";
            return;
        }

        if (txtPassword.Text != txtConfirmPassword.Text)
        {
            lblMsg.Text = "Passwords do not match!";
            lblMsg.ForeColor = Color.Red;
            return;
        }

        try
        {
            string hashedPwd = ComputeSha256Hash(txtPassword.Text);

            using (SqlConnection con = new SqlConnection(conStr))
            {
                
                SqlCommand cmdFetch = new SqlCommand("SELECT OrganizationId, Name, Email, UserId FROM Organization WHERE ResetToken = @T", con);
                cmdFetch.Parameters.AddWithValue("@T", currentToken.Trim());

                con.Open();
                SqlDataReader dr = cmdFetch.ExecuteReader();

                Guid orgId = Guid.Empty;
                string orgName = "", orgEmail = "", orgUserId = "";

                if (dr.Read())
                {
                    orgId = (Guid)dr["OrganizationId"];
                    orgName = dr["Name"].ToString();
                    orgEmail = dr["Email"].ToString();
                    orgUserId = dr["UserId"].ToString();
                }
                dr.Close();

                if (orgId == Guid.Empty)
                {
                    lblMsg.Text = "Invalid Token: Organization not found.";
                    return;
                }
                using (SqlCommand cmd = new SqlCommand("Organization_Auth", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "SET_PASSWORD");
                    cmd.Parameters.AddWithValue("@Token", currentToken.Trim());
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPwd);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result.ToString() == "1")
                    {
                        CreateSystemUser(orgId, orgName, orgEmail, orgUserId, hashedPwd);
                        lblMsg.ForeColor = Color.Green;
                        lblMsg.Text = "Success! Password set and Account activated. You can login now.";
                        btnSetPassword.Enabled = false;
                        Response.Redirect("login.aspx");
                    }
                    else
                    {
                        lblMsg.ForeColor = Color.Red;
                        lblMsg.Text = "Invalid or expired link!";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblMsg.Text = "Error: " + ex.Message;
        }
    }
    private void CreateSystemUser(Guid orgId, string name, string email, string userId, string hashedPwd)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("SystemUsersManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@OrganizationId", orgId);
                cmd.Parameters.AddWithValue("@FirstName", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Password", hashedPwd);
                cmd.Parameters.AddWithValue("@IsDisabled", 0);
                cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);

                if (con.State == ConnectionState.Closed) con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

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