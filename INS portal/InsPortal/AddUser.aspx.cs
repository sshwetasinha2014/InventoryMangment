using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class AddUser : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

    string userName = "", organizationId = "", systemUserId = "";
    DataSet ds = new DataSet();
    Main objmain = new Main();
    Common objcom = new Common();
    protected void Page_Load(object sender, EventArgs e)
    {
        // Session check
        if (Session["ManageSession"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        string[] sessionValues = Session["ManageSession"].ToString().Split(';');
        if (sessionValues.Length == 3)
        {
            userName = sessionValues[0];
            organizationId = sessionValues[1];
            systemUserId = sessionValues[2];
        }

        if (!IsPostBack)
        {
            BindGrid();

            // Edit Mode
            if (Request.QueryString["SystemUserId"] != null)
            {
                ViewState["SystemUserId"] = Request.QueryString["SystemUserId"].ToString();
                LoadUser(ViewState["SystemUserId"].ToString());
                btnSubmit.Text = "Update";
            }
            else
            {
                ViewState["SystemUserId"] = null;
                btnSubmit.Text = "Save";
            }
        }
    }
    // ================= CLEAR =================
    private void ClearFields()
    {
        ddlSalutation.SelectedIndex = 0;
        txtFirstName.Text = "";
        //txtMiddleName.Text = "";
        txtLastName.Text = "";
        //txtFullName.Text = "";
        txtEmail.Text = "";
        txtMobileAlertEmail.Text = "";
        txtMobilePhone.Text = "";
        txtHomePhone.Text = "";
        txtPassword.Text = "";
        txtSkills.Text = "";
        txtEmployeeCode.Text = "";
        txtGovernmentId.Text = "";
        txtDisabledReason.Text = "";
        chkIsDisabled.Checked = false;
        imgProfile.ImageUrl = "";
        imgProfile.Visible = false;
        hdnOldPhoto.Value = "";
        txtUserId.Text = "";
    }
    // ================= LOAD USER =================
    private void LoadUser(string systemUserId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("SystemUsersManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");

            Guid userGuid = Guid.Parse(systemUserId);
            cmd.Parameters.Add("@SystemUserId", SqlDbType.UniqueIdentifier).Value = userGuid;
            cmd.Parameters.Add("@OrganizationId", SqlDbType.UniqueIdentifier).Value = new Guid(organizationId);
            con.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                ddlSalutation.SelectedValue = rdr["Salutation"].ToString();
                txtFirstName.Text = rdr["FirstName"].ToString();
                //txtMiddleName.Text = rdr["MiddleName"].ToString();
                txtLastName.Text = rdr["LastName"].ToString();
                //txtFullName.Text = rdr["FullName"].ToString();

                txtEmail.Text = rdr["Email"].ToString();
                txtMobileAlertEmail.Text = rdr["MobileAlertEMail"].ToString();
                txtMobilePhone.Text = rdr["MobilePhone"].ToString();
                txtHomePhone.Text = rdr["HomePhone"].ToString();

                txtSkills.Text = rdr["Skills"].ToString();
                txtEmployeeCode.Text = rdr["EmployeeCode"].ToString();
                txtUserId.Text = rdr["UserId"].ToString();
                txtGovernmentId.Text = rdr["GovernmentId"].ToString();
                txtDisabledReason.Text = rdr["DisabledReason"].ToString();
                chkIsDisabled.Checked = Convert.ToBoolean(rdr["IsDisabled"]);

                if (rdr["PhotoUrl"] != DBNull.Value && !string.IsNullOrEmpty(rdr["PhotoUrl"].ToString()))
                {
                    imgProfile.ImageUrl = rdr["PhotoUrl"].ToString();
                    imgProfile.Visible = true;
                    hdnOldPhoto.Value = rdr["PhotoUrl"].ToString();
                }
                else
                {
                    imgProfile.Visible = false;
                }
            }
        }
    }


    // ================= GRID COMMAND =================
    protected void grdUsers_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Modify")
        {
            Response.Redirect("AddUser.aspx?SystemUserId=" + e.CommandArgument);
        }
        else if (e.CommandName == "Delete")
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("SystemUsersManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@SystemUserId", e.CommandArgument);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            BindGrid();
        }
        else if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid userId = Guid.Parse(e.CommandArgument.ToString());

            bool isDisabled = (e.CommandName == "Inactive");

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("SystemUsersManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "UPDATE_STATUS");
                cmd.Parameters.Add("@SystemUserId", SqlDbType.UniqueIdentifier).Value = userId;
                cmd.Parameters.Add("@IsDisabled", SqlDbType.Bit).Value = isDisabled;

                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindGrid();

        }
    }

    // ================= GRID =================
    private void BindGrid()
    {
        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("SystemUsersManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");
            cmd.Parameters.Add("@OrganizationId", SqlDbType.UniqueIdentifier).Value = new Guid(organizationId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            ds.Clear();
            da.Fill(ds);
            grdUsers.DataSource = ds;
            grdUsers.DataBind();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        bool isUpdate = ViewState["SystemUserId"] != null;
       
        string photoPath = hdnOldPhoto.Value; // default old photo
        string hashedPwd = ComputeSha256Hash(txtPassword.Text);
        if (fuProfilePhoto.HasFile)
        {
            string folderPath = Server.MapPath("~/Uploads/ProfilePhotos/");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileExt = Path.GetExtension(fuProfilePhoto.FileName);
            string fileName = Guid.NewGuid().ToString() + fileExt;

            fuProfilePhoto.SaveAs(folderPath + fileName);

            photoPath = "~/Uploads/ProfilePhotos/" + fileName;
        }



        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("SystemUsersManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            if (isUpdate)
            {
                cmd.Parameters.AddWithValue("@Action", "UPDATE");
                cmd.Parameters.AddWithValue("@SystemUserId", ViewState["SystemUserId"].ToString());
            }
            else
            {
                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@SystemUserId", Guid.NewGuid());
                cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                cmd.Parameters.AddWithValue("@CreatedBy", systemUserId);
            }

            cmd.Parameters.AddWithValue("@ModifiedOn", DateTime.Now);
            cmd.Parameters.AddWithValue("@ModifiedBy", systemUserId);
            cmd.Parameters.AddWithValue("@OrganizationId", organizationId);

            cmd.Parameters.AddWithValue("@Salutation", ddlSalutation.SelectedValue);
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
            //cmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text.Trim());
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
            cmd.Parameters.AddWithValue("@PhotoUrl", photoPath);

            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@MobileAlertEMail", txtMobileAlertEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@MobilePhone", txtMobilePhone.Text.Trim());
            cmd.Parameters.AddWithValue("@HomePhone", txtHomePhone.Text.Trim());

            cmd.Parameters.AddWithValue("@UserId", txtUserId.Text.Trim());
            cmd.Parameters.AddWithValue("@Password", hashedPwd);

            cmd.Parameters.AddWithValue("@Skills", txtSkills.Text.Trim());
            cmd.Parameters.AddWithValue("@EmployeeCode", txtEmployeeCode.Text.Trim());
            cmd.Parameters.AddWithValue("@GovernmentId", txtGovernmentId.Text.Trim());
            cmd.Parameters.AddWithValue("@DisabledReason", txtDisabledReason.Text.Trim());
            cmd.Parameters.AddWithValue("@IsDisabled", chkIsDisabled.Checked);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        string msg = isUpdate ? "User updated successfully!" : "User saved successfully!";
        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + msg + "');", true);

        ClearFields();
        ViewState["SystemUserId"] = null;
        btnSubmit.Text = "Save";
        BindGrid();
    }

    private object GetNullableInt(string text)
    {
        int val;
        return int.TryParse(text, out val) ? (object)val : DBNull.Value;
    }

    private object GetNullableDecimal(string text)
    {
        decimal val;
        return decimal.TryParse(text, out val) ? (object)val : DBNull.Value;
    }

    protected void grdUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUsers.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    protected void grdUsers_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdUsers.EditIndex = e.NewEditIndex;
        BindGrid();
    }
    protected void grdUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        e.Cancel = true;
    }
    private void UpdateWarehouseStatus(Guid SystemUserId, string status)
    {
        objmain.stateCode_active_inactive_AddUser(SystemUserId, status);
    }
    protected void grdUsers_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            bool isDisabled = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsDisabled"));

            Button btnActive = (Button)e.Row.FindControl("btnActive");
            Button btnInactive = (Button)e.Row.FindControl("btnInactive");

            if (isDisabled)
            {
                // User disabled → show Active
                btnActive.Visible = true;
                btnInactive.Visible = false;
            }
            else
            {
                // User active → show Inactive
                btnActive.Visible = false;
                btnInactive.Visible = true;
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
