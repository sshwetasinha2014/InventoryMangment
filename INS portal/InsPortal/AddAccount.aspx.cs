using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Xrm;

public partial class AddAccount : System.Web.UI.Page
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

            if (Session["DeleteMsg"] != null)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "alert",
                    "alert('" + Session["DeleteMsg"].ToString() + "');",
                    true);
                Session.Remove("DeleteMsg");
            }

            if (!IsPostBack)
            {
                
                GenerateNextAccountCode();
                bindDropDownloadRegion();
                bindgriddata();
                Page.Validate("a");
                if (Request.QueryString["AccountId"] != null)
                {
                    accountId = Request.QueryString["AccountId"].ToString();
                    ViewState["AccountId"] = accountId;

                    LoadAccount(accountId);
                    txtAccountCode.ReadOnly = true;
                       foreach (BaseValidator validator in Page.Validators)
                        {
                            if (validator.ValidationGroup == "a")
                            {
                                validator.Enabled = false;
                            }
                        }
                    
                    btnSubmit.Text = "Update";
                }
                else
                {
                    lblAccountCode.Visible = false;
                    txtAccountCode.Visible = false;
                    btnSubmit.Text = "Save";
                }

               
            }
        }
        else
        {
            Response.Redirect("Login.aspx");
        }
    }

    // Bind Grid
    public void bindgriddata()
    {
      
        if (!string.IsNullOrEmpty(organizationId))

        {

            DataSet dsAccount = objmain.getAllAccounts(organizationId);

            objcom.bindgrid(dsAccount, ref grdAccounts);

        }
    }

    public void bindDropDownloadRegion()
    {
        ds = objmain.getAllCities();
        objcom.Bind_City_DropDownList(ds, ref ddlCity);
        ds.Clear();

        DataSet dsState = new DataSet();
        dsState = objmain.getAllStates();
        objcom.Bind_State_DropDownList(dsState, ref ddlState);
        dsState.Clear();

        DataSet dsPinCode = new DataSet();
        dsPinCode = objmain.getAllPinCodes();
        objcom.Bind_PinCode_DropDownList(dsPinCode, ref ddlPinCode);
        dsPinCode.Clear();

        ds = objmain.getAllCities();
        objcom.Bind_City_DropDownList(ds, ref ddlshipCity);
        ds.Clear();

        DataSet dsshipState = new DataSet();
        dsshipState = objmain.getAllStates();
        objcom.Bind_State_DropDownList(dsshipState, ref ddlshipState);
        dsshipState.Clear();

        DataSet dsshipPinCode = new DataSet();
        dsshipPinCode = objmain.getAllPinCodes();
        objcom.Bind_PinCode_DropDownList(dsshipPinCode, ref ddlshipPinCode);
        dsshipPinCode.Clear();

    }
    
        protected void btnaddcontact_Click(object sender, EventArgs e)
    {
        Response.Redirect("AddContact.aspx", false);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            bool isUpdate = ViewState["AccountId"] != null;

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (isUpdate)
                {
                    // UPDATE action
                    cmd.Parameters.AddWithValue("@Action", "UPDATE");
                    Guid accId = Guid.Parse(ViewState["AccountId"].ToString());
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = accId;

                    // Keep existing AccountCode for update
                    cmd.Parameters.AddWithValue("@AccountCode", txtAccountCode.Text.Trim());
                }
                else
                {
                    // INSERT action
                    cmd.Parameters.AddWithValue("@Action", "INSERT");
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
                    cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                    cmd.Parameters.AddWithValue("@CreatedBy", systemUserId);

                    // Output parameter to get generated AccountCode from procedure
                    SqlParameter accountCodeParam = new SqlParameter("@AccountCode", SqlDbType.NVarChar, 40);
                    accountCodeParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(accountCodeParam);
                }

                // Common fields for both INSERT and UPDATE
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Revenue", GetNullableDecimal(txtRevenue.Text));
                cmd.Parameters.AddWithValue("@MobilePhone", txtMobileNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@WebSiteURL", txtWebSiteURL.Text.Trim());
                cmd.Parameters.AddWithValue("@EMailId", txtEmailId.Text.Trim());
                cmd.Parameters.AddWithValue("@IsPrivate", chkIsPrivate.Checked);
                cmd.Parameters.AddWithValue("@AccountType", ddlAccountType.SelectedValue);

                cmd.Parameters.AddWithValue("@AddressLine1", txtAddressLine1.Text.Trim());
                cmd.Parameters.AddWithValue("@AddressLine2", txtAddressLine2.Text.Trim());
                cmd.Parameters.AddWithValue("@Landmark", txtLandmark.Text.Trim());
                cmd.Parameters.AddWithValue("@PinCode", ddlPinCode.SelectedValue);
                cmd.Parameters.AddWithValue("@City", ddlCity.SelectedValue);
                cmd.Parameters.AddWithValue("@State", ddlState.SelectedValue);
                cmd.Parameters.AddWithValue("@chkSameAsBilling", chkSameAsBilling.Checked ? 1 : 0);

                cmd.Parameters.AddWithValue("@ShippingAddressLine1", txtshipAddressLine1.Text.Trim());
                cmd.Parameters.AddWithValue("@ShippingAddressLIne2", txtshipAddressLine2.Text.Trim());
                cmd.Parameters.AddWithValue("@ShippingLandmark", txtshiplandmaek.Text.Trim());
                cmd.Parameters.AddWithValue("@ShippingPinCode", ddlshipPinCode.SelectedValue);
                cmd.Parameters.AddWithValue("@ShippingCity", ddlshipCity.SelectedValue);
                cmd.Parameters.AddWithValue("@ShippingState", ddlshipState.SelectedValue);

                // Audit & ownership fields
                cmd.Parameters.AddWithValue("@ModifiedOn", DateTime.Now);
                cmd.Parameters.AddWithValue("@ModifiedBy", systemUserId);
                cmd.Parameters.AddWithValue("@OwnerId", systemUserId);
                cmd.Parameters.AddWithValue("@OrganizationId", organizationId);
                cmd.Parameters.AddWithValue("@StateCode", "1");
                cmd.Parameters.AddWithValue("@StatusCode", "1");

                // Execute stored procedure
                con.Open();
                cmd.ExecuteNonQuery();

                // Get generated AccountCode for INSERT
                if (!isUpdate)
                {
                    txtAccountCode.Text = cmd.Parameters["@AccountCode"].Value.ToString();
                }
            }

            string msg = isUpdate ? "Account updated successfully!" : "Account inserted successfully!";

            // Alert + redirect to clear form
            ClientScript.RegisterStartupScript(this.GetType(), "alert",
                "alert('" + msg + "'); window.location='AddAccount.aspx';", true);

            // Clear form & reset state
            ClearFields();
            ViewState["AccountId"] = null;
            btnaddcontact.Enabled = true;
            btnSubmit.Text = "Save";
            bindgriddata();
        }
        catch (Exception ex)
        {
            // Handle exception
            ClientScript.RegisterStartupScript(this.GetType(), "error",
                "alert('Error: " + ex.Message + "');", true);
        }
    }




    private void LoadAccount(string accountId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                cmd.Parameters.AddWithValue("@AccountId", accountId);
                cmd.Parameters.Add("@OrganizationId", SqlDbType.UniqueIdentifier).Value = new Guid(organizationId);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        txtName.Text = rdr["Name"].ToString();
                        txtAccountCode.Text = rdr["AccountCode"].ToString();
                        txtRevenue.Text = rdr["Revenue"].ToString();
                        txtMobileNumber.Text = rdr["MobilePhone"].ToString();
                        txtDescription.Text = rdr["Description"].ToString();
                        txtWebSiteURL.Text = rdr["WebSiteURL"].ToString();
                        txtEmailId.Text = rdr["EMailId"].ToString();
                        chkIsPrivate.Checked = Convert.ToBoolean(rdr["IsPrivate"]);
                        ddlAccountType.SelectedValue = rdr["AccountType"].ToString();

                        txtAddressLine1.Text = rdr["AddressLine1"].ToString();
                        txtAddressLine2.Text = rdr["AddressLine2"].ToString();
                        txtLandmark.Text = rdr["Landmark"].ToString();
                        ddlPinCode.SelectedValue = rdr["PinCode"].ToString();
                        ddlCity.SelectedValue = rdr["City"].ToString();
                        ddlState.SelectedValue = rdr["State"].ToString();
                        chkSameAsBilling.Checked = rdr["chkSameAsBilling"] != DBNull.Value && Convert.ToBoolean(rdr["chkSameAsBilling"]);
                        txtshipAddressLine1.Text = rdr["ShippingAddressLine1"].ToString();
                        txtshipAddressLine2.Text = rdr["ShippingAddressLine2"].ToString();
                        txtshiplandmaek.Text = rdr["ShippingLandmark"].ToString();
                        ddlshipPinCode.SelectedValue = rdr["ShippingPinCode"].ToString();
                        ddlshipCity.SelectedValue = rdr["ShippingCity"].ToString();
                        ddlshipState.SelectedValue = rdr["ShippingState"].ToString();
                    }
                }
            }
        }
    }
    protected void chkSameAsBilling_CheckedChanged(object sender, EventArgs e)
    {
        if (!chkSameAsBilling.Checked)
        {
           
            txtshipAddressLine1.Text = "";
            txtshipAddressLine2.Text = "";
            txtshiplandmaek.Text = "";
            return;
        }

      
        if (ViewState["AccountId"] == null)
        {
            txtshipAddressLine1.Text = txtAddressLine1.Text.Trim();
            txtshipAddressLine2.Text = txtAddressLine2.Text.Trim();
            txtshiplandmaek.Text = txtLandmark.Text.Trim();

          
            if (ddlPinCode.SelectedIndex > 0) ddlshipPinCode.SelectedValue = ddlPinCode.SelectedValue;
            if (ddlCity.SelectedIndex > 0) ddlshipCity.SelectedValue = ddlCity.SelectedValue;
            if (ddlState.SelectedIndex > 0) ddlshipState.SelectedValue = ddlState.SelectedValue;

            return; 
        }
        if (ViewState["AccountId"] == null) return; // No account yet

        Guid accountIdGuid;
        if (!Guid.TryParse(ViewState["AccountId"].ToString(), out accountIdGuid)) return;

        try
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT_ACCOUNT_ADDRESS_FOR_ORDER");
                cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = accountIdGuid;

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        txtshipAddressLine1.Text = rdr["AddressLine1"].ToString();
                        txtshipAddressLine2.Text = rdr["AddressLine2"].ToString();
                        txtshiplandmaek.Text = rdr["Landmark"].ToString();
                        ddlshipPinCode.SelectedValue = rdr["pincodeid"].ToString();
                        ddlshipCity.SelectedValue = rdr["Cityid"].ToString();
                        ddlshipState.SelectedValue = rdr["stateid"].ToString();
                    }
                    else
                    {
                        ClearFields();
                    }
                }
            }
        }
        catch (Exception ex)
        {
          
        }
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

    private void ClearFields()
    {
        txtName.Text = "";
        txtAccountCode.Text = "";
        txtRevenue.Text = "";
        txtMobileNumber.Text = "";
        txtDescription.Text = "";
        txtWebSiteURL.Text = "";
        txtEmailId.Text = "";
        chkIsPrivate.Checked = false;

        ddlAccountType.SelectedValue = "";
        txtAddressLine1.Text = "";
        txtAddressLine2.Text = "";
        txtLandmark.Text = "";
        ddlPinCode.SelectedIndex = 0;
        ddlCity.SelectedIndex = 0;
        ddlState.SelectedIndex = 0;
        txtshipAddressLine1.Text = "";
        txtshipAddressLine2.Text = "";
        txtshiplandmaek.Text = "";
        ddlshipPinCode.SelectedIndex = 0;
        ddlshipCity.SelectedIndex = 0;
        ddlshipState.SelectedIndex = 0;
    }

    protected void grdAccounts_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Modify")
        {
            Guid accountId = Guid.Parse(e.CommandArgument.ToString());
            Response.Redirect("AddAccount.aspx?AccountId=" + accountId);
        }
        else if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid accountId = Guid.Parse(e.CommandArgument.ToString());
            string status = e.CommandName == "Active" ? "1" : "0";
            UpdateAccountStatus(accountId, status);
            bindgriddata();
        }
        else if (e.CommandName == "Delete")
        {
            Guid Accountid = Guid.Parse(e.CommandArgument.ToString());

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = Accountid;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                Session["DeleteMsg"] = "Account deleted successfully.";
                Response.Redirect("AddAccount.aspx");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    Session["DeleteMsg"] =
                        "This account is being used in other modules and cannot be deleted.";
                    Response.Redirect("AddAccount.aspx");
                }
                else
                {
                    throw;
                }
            }
        }
    }

    private void UpdateAccountStatus(Guid accountId, string status)
    {
        objmain.stateCode_active_inactive_Accounts(accountId, status);
    }

    protected void grdAccounts_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdAccounts.PageIndex = e.NewPageIndex;
        bindgriddata();
    }

    protected void grdAccounts_RowDataBound(object sender, GridViewRowEventArgs e)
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


    protected void grdAccounts_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
    }

    protected void grdAccounts_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdAccounts.EditIndex = e.NewEditIndex;
        bindgriddata();
    }

    [WebMethod]
    public static object GetCityStateByPinCode(string pinCode)
    {
        Guid pinCodeId;
        if (!Guid.TryParse(pinCode, out pinCodeId))
            return null;

        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Action", SqlDbType.NVarChar, 50)
                           .Value = "GET_CITY_STATE_BY_PIN";

            cmd.Parameters.Add("@PinCode", SqlDbType.UniqueIdentifier)
                           .Value = pinCodeId;

            con.Open();
            using (SqlDataReader rdr = cmd.ExecuteReader())
            {
                if (rdr.Read())
                {
                    return new
                    {
                        City = rdr["CityId"].ToString(),
                        State = rdr["StateId"].ToString()
                    };
                }
            }
        }
        return null;
    }

    private void GenerateNextAccountCode()
    {
        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GET_NEXT_CODE");

            SqlParameter accountCodeParam = new SqlParameter("@AccountCode", SqlDbType.NVarChar, 40);
            accountCodeParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(accountCodeParam);

            con.Open();
            cmd.ExecuteNonQuery();

            txtAccountCode.Text = accountCodeParam.Value.ToString();
        }
    }
}
