using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Xrm;

public partial class AddContact : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string systemUserId = "", organizationId = ""; string userName = "";
    Main objmain = new Main();
    Common objcom = new Common();
    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["ManageSession"] != null)
        {
            string[] sessionValues = Session["ManageSession"].ToString().Split(';');
            if(sessionValues.Length == 3)
        {
                userName = sessionValues[0];
                organizationId = sessionValues[1];
                systemUserId = sessionValues[2];
            }

            if (!IsPostBack)
            {
                BindDropdowns();
                bindgriddata();
                Page.Validate("a");
                // 1. Check if redirecting from Add Account
                if (Request.QueryString["AccountId"] != null)
                {
                    string accId = Request.QueryString["AccountId"].ToString();
                    if (ddlAccountId.Items.FindByValue(accId) != null)
                        ddlAccountId.SelectedValue = accId;
                }

                // 2. Check if Edit Mode
                if (Request.QueryString["ContactId"] != null)
                {
                    string contactId = Request.QueryString["ContactId"].ToString();
                    ViewState["ContactId"] = contactId;
                    LoadContact(contactId);
                    foreach (BaseValidator validator in Page.Validators)
                    {
                        if (validator.ValidationGroup == "a")
                        {
                            validator.Enabled = false;
                        }
                    }
                    btnSubmit.Text = "Update";
                }
            }
        }
        else { Response.Redirect("Login.aspx"); }
    }

    private void BindDropdowns()
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dsAccount = objmain.getAllAccounts(organizationId);
            objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccountId);
        }
    }
    public void bindgriddata()
    {
      
        if (!string.IsNullOrEmpty(organizationId))
        {
           
            ds = objmain.getAllContact(organizationId);
            objcom.bindgrid(ds, ref grdContact);
           
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            bool isUpdate = ViewState["ContactId"] != null;
            Guid currentUserId = Guid.Parse(systemUserId);

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("ContactManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (isUpdate)
                {
                    cmd.Parameters.AddWithValue("@Action", "UPDATE");
                    cmd.Parameters.Add("@ContactId", SqlDbType.UniqueIdentifier).Value = Guid.Parse(ViewState["ContactId"].ToString());
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Action", "INSERT");
                    cmd.Parameters.Add("@ContactId", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
                    cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.UniqueIdentifier).Value = currentUserId;

                    // Output parameter for Auto-Code
                    SqlParameter custCodeParam = new SqlParameter("@CustomerCode", SqlDbType.NVarChar, 50);
                    custCodeParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(custCodeParam);
                }

                // Parameter Mapping
                cmd.Parameters.AddWithValue("@Salutation", ddlSalutation.SelectedValue);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text.Trim());
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@MobilePhone", txtMobilePhone.Text.Trim());
                cmd.Parameters.AddWithValue("@EMailId", txtEmailId.Text.Trim());
                cmd.Parameters.AddWithValue("@JobTitle", txtJobTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@Department", txtDepartment.Text.Trim());
                if (!string.IsNullOrEmpty(txtBirthDate.Text.Trim()))
                {
                    DateTime dtBirth;
                    if (DateTime.TryParse(txtBirthDate.Text.Trim(), out dtBirth))
                    {
                        cmd.Parameters.Add("@BirthDate", SqlDbType.DateTime).Value = dtBirth;
                    }
                    else
                    {
                      
                        cmd.Parameters.Add("@BirthDate", SqlDbType.DateTime).Value = DBNull.Value;
                    }
                }
                else
                {
                    cmd.Parameters.Add("@BirthDate", SqlDbType.DateTime).Value = DBNull.Value;
                }
            
            cmd.Parameters.AddWithValue("@AccountId", Guid.Parse(ddlAccountId.SelectedValue));
                cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                cmd.Parameters.AddWithValue("@OrganizationId", organizationId.ToString());
                cmd.Parameters.AddWithValue("@ModifiedOn", DateTime.Now);
                cmd.Parameters.Add("@ModifiedBy", SqlDbType.UniqueIdentifier).Value = currentUserId;
                cmd.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = currentUserId;
                cmd.Parameters.AddWithValue("@StateCode", 1);
                cmd.Parameters.AddWithValue("@StatusCode", 1);

                con.Open();
                cmd.ExecuteNonQuery();

             
                if (!isUpdate)
                {
                    string generatedCode = cmd.Parameters["@CustomerCode"].Value.ToString();
                }
            }

            // Success Message & Redirect
            string msg = isUpdate ? "Contact Updated Successfully!" : "Contact Saved Successfully!";
            string script = "alert('" + msg + "'); window.location.href='AddContact.aspx';";
            ClientScript.RegisterStartupScript(this.GetType(), "alertRedirect", script, true);
        }
        catch (Exception ex)
        {
            // Error Alert
            string errorMsg = ex.Message.Replace("'", "\\'"); 
            ClientScript.RegisterStartupScript(this.GetType(), "error", "alert('Error: " + errorMsg + "');", true);
        }
    }
    private void LoadContact(string contactId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            
            using (SqlCommand cmd = new SqlCommand("ContactManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");

                cmd.Parameters.Add("@ContactId", SqlDbType.UniqueIdentifier).Value = new Guid(contactId);
                cmd.Parameters.Add("@OrganizationId", SqlDbType.UniqueIdentifier).Value = new Guid(organizationId);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        txtFirstName.Text = rdr["FirstName"].ToString();
                        txtLastName.Text = rdr["LastName"].ToString();
                        txtMiddleName.Text = rdr["MiddleName"].ToString();

                      
                        if (rdr["AccountId"] != DBNull.Value)
                            ddlAccountId.SelectedValue = rdr["AccountId"].ToString();

                        txtMobilePhone.Text = rdr["MobilePhone"].ToString();

                        
                        txtEmailId.Text = rdr["EMailId"].ToString();
                      
                        txtBirthDate.Text = rdr["BirthDate"] != DBNull.Value
                        ? Convert.ToDateTime(rdr["BirthDate"]).ToString("yyyy-MM-dd")
                        : "";

                        if (rdr["JobTitle"] != DBNull.Value)
                            txtJobTitle.Text = rdr["JobTitle"].ToString();

                        if (rdr["Department"] != DBNull.Value)
                            txtDepartment.Text = rdr["Department"].ToString();
                    }
                    else
                    {
                   
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No record found for this ID and Organization');", true);
                    }
                }
            }
        }
    }
    protected void grdContact_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdContact.PageIndex = e.NewPageIndex;
        bindgriddata();
    }

    protected void grdContact_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblStateCode = (Label)e.Row.FindControl("lblStateCode");
            Button btnactive = (Button)e.Row.FindControl("btnactive");
            Button btninactive = (Button)e.Row.FindControl("btninactive");

            if (lblStateCode != null && lblStateCode.Text == "Active")
            {
                btnactive.Visible = false;
                btninactive.Visible = true;
            }
            else
            {
                btnactive.Visible = true;
                btninactive.Visible = false;
            }
        }
    }
    protected void grdContact_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
    }

    protected void grdContact_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdContact.EditIndex = e.NewEditIndex;
        bindgriddata();
    }

    protected void grdContact_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Modify")
        {
            Guid ContactId = Guid.Parse(e.CommandArgument.ToString());
            Response.Redirect("AddContact.aspx?ContactId=" + ContactId);
        }
        else if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid ContactId = Guid.Parse(e.CommandArgument.ToString());
            string status = e.CommandName == "Active" ? "1" : "0";
            UpdateContactStatus(ContactId, status);
            bindgriddata();
        }
        else if (e.CommandName == "Delete")
        {
            Guid ContactId = Guid.Parse(e.CommandArgument.ToString());

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("ContactManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    cmd.Parameters.Add("@ContactId", SqlDbType.UniqueIdentifier).Value = ContactId;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                Session["DeleteMsg"] = "Contact deleted successfully.";
                Response.Redirect("AddContact.aspx");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    Session["DeleteMsg"] =
                        "This Contact is being used in other modules and cannot be deleted.";
                    Response.Redirect("AddContact.aspx");
                }
                else
                {
                    throw;
                }
            }
        }
    }
    private void UpdateContactStatus(Guid accountId, string status)
    {
        objmain.stateCode_active_inactive_Contact(accountId, status);
    }


}