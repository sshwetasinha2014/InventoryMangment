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
public partial class Warehouse : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string userName = "", organizationId = "", systemUserId = "";
    DataSet ds = new DataSet();
    Main objmain = new Main();
    Common objcom = new Common();
    string adminid = "", warehouseId = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        //Session check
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

        // First time load only
        if (!IsPostBack)
        {
            Page.Validate("a");
            bindDropDownloadRegion();
            bindgriddata();

            //Edit mode
            if (Request.QueryString["WarehouseId"] != null)
            {
                ViewState["WarehouseId"] = Request.QueryString["WarehouseId"].ToString();
                LoadWarehouse(ViewState["WarehouseId"].ToString());
                
                    foreach (BaseValidator validator in Page.Validators)
                    {
                        if (validator.ValidationGroup == "a")
                        {
                            validator.Enabled = false;
                        }
                    }
                
                // Optional: change button text
                btnSubmit.Text = "Update";
            }
            else
            {
                ViewState["WarehouseId"] = null;
                btnSubmit.Text = "Save";
                Page.Validate("a");
            }
        }
        if (Session["DeleteMsg"] != null)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "alert",
                "alert('" + Session["DeleteMsg"].ToString() + "');",
                true
            );
            Session.Remove("DeleteMsg");
        }
    }

    public void bindgriddata()
    {
        //ds = objmain.getAllWarehouse(); // Your method in Main class for Accounts
        //objcom.bindgrid(ds, ref grdWarehouse);
        if (!string.IsNullOrEmpty(organizationId))
        {
            ds = objmain.getAllWarehouseByOrg(organizationId);
            objcom.bindgrid(ds, ref grdWarehouse);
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

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            bool isUpdate = ViewState["WarehouseId"] != null;

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("WarehouseManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (isUpdate)
                {
                    //PDATE
                    cmd.Parameters.AddWithValue("@Action", "UPDATE");
                    cmd.Parameters.AddWithValue("@WarehouseId", ViewState["WarehouseId"].ToString());
                }
                else
                {
                    // INSERT
                    cmd.Parameters.AddWithValue("@Action", "INSERT");
                    cmd.Parameters.AddWithValue("@WarehouseId", Guid.NewGuid());
                    cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                }

                cmd.Parameters.AddWithValue("@ModifiedOn", DateTime.Now);
                cmd.Parameters.AddWithValue("@OwnerId", systemUserId);
                cmd.Parameters.AddWithValue("@StateCode", 1);
                cmd.Parameters.AddWithValue("@StatusCode", 1);

                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@WarehouseCode", txtWarehouseCode.Text.Trim());
                cmd.Parameters.AddWithValue("@AddressLine1", txtAddressLine1.Text.Trim());
                cmd.Parameters.AddWithValue("@AddressLine2", txtAddressLine2.Text.Trim());
                cmd.Parameters.AddWithValue("@Landmark", txtLandmark.Text.Trim());
                cmd.Parameters.AddWithValue("@City", ddlCity.SelectedValue);
                cmd.Parameters.AddWithValue("@Pincode", ddlPinCode.SelectedValue);
                cmd.Parameters.AddWithValue("@State", ddlState.SelectedValue);
                cmd.Parameters.AddWithValue("@PAN_Number", txtPanNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@ContactPerson", txtContactPerson.Text.Trim());
                cmd.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@OrganizationId", organizationId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            string msg = isUpdate ? "Warehouse updated successfully!" : "Warehouse inserted successfully!";
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + msg + "');", true);
            // ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{msg}');", true);

            ClearFields();
            ViewState["WarehouseId"] = null;
            btnSubmit.Text = "Save";
            bindgriddata();
            Response.Redirect("Warehouse.aspx");
        }
        catch (Exception ex)
        {
            // log ex
        }

    }

    private void LoadWarehouse(string warehouseId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("WarehouseManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                cmd.Parameters.AddWithValue("@WarehouseId", warehouseId);
                cmd.Parameters.AddWithValue("@OrganizationId", organizationId);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        txtName.Text = rdr["Name"].ToString();
                        txtWarehouseCode.Text = rdr["WarehouseCode"].ToString();

                        txtAddressLine1.Text = rdr["AddressLine1"].ToString();
                        txtAddressLine2.Text = rdr["AddressLine2"].ToString();

                        txtPanNumber.Text = rdr["PAN_Number"].ToString();
                        txtContactNumber.Text = rdr["ContactNumber"].ToString();
                        txtContactPerson.Text = rdr["ContactPerson"].ToString();
                        txtLandmark.Text = rdr["Landmark"].ToString();
                        ddlCity.SelectedValue = rdr["City"].ToString();
                        ddlPinCode.SelectedValue = rdr["Pincode"].ToString();
                        ddlState.SelectedValue = rdr["State"].ToString();

                    }
                }
            }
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
        txtWarehouseCode.Text = "";
        txtAddressLine1.Text = "";
        txtAddressLine2.Text = "";
        txtPanNumber.Text = "";
        txtContactPerson.Text = "";
        txtContactNumber.Text = "";
        txtLandmark.Text = "";
        ddlCity.SelectedIndex = 0;
        ddlPinCode.SelectedIndex = 0;
        ddlState.SelectedIndex = 0;

    }
    protected void grdWarehouse_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Modify")
        {
            Guid warehouseId = Guid.Parse(e.CommandArgument.ToString());
            Response.Redirect("Warehouse.aspx?WarehouseId=" + warehouseId);
        }
        else if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid warehouseId = Guid.Parse(e.CommandArgument.ToString());
            string status = e.CommandName == "Active" ? "1" : "0";
            UpdateWarehouseStatus(warehouseId, status);
            bindgriddata();
        }
        else if (e.CommandName == "Delete")
        {
            Guid warehouseId = Guid.Parse(e.CommandArgument.ToString());

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("WarehouseManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    cmd.Parameters.Add("@WarehouseId", SqlDbType.UniqueIdentifier).Value = warehouseId;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                Session["DeleteMsg"] = "Warehouse deleted successfully.";
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK constraint
                {
                    Session["DeleteMsg"] =
                        "This warehouse is being used and cannot be deleted.";
                }
                else
                {
                    Session["DeleteMsg"] = "Error while deleting warehouse.";
                }
            }

            Response.Redirect("Warehouse.aspx");
        }


    }
    private void UpdateWarehouseStatus(Guid warehouseId, string status)
    {
        objmain.stateCode_active_inactive_Warehouse(warehouseId, status);
    }

    protected void grdWarehouse_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdWarehouse.PageIndex = e.NewPageIndex;
        bindgriddata();
    }

    protected void grdWarehouse_RowDataBound(object sender, GridViewRowEventArgs e)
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
    protected void grdWarehouse_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdWarehouse.EditIndex = e.NewEditIndex;
        bindgriddata();
    }
    protected void grdWarehouse_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        e.Cancel = true;
    }
    [WebMethod]
    public static object GetCityStateByPinCode(string pinCode)
    {
        Guid pinCodeId;
        if (!Guid.TryParse(pinCode, out pinCodeId))
            return null;

        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("WarehouseManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Action", SqlDbType.NVarChar).Value = "GET_CITY_STATE_BY_PIN";
            cmd.Parameters.Add("@PinCode", SqlDbType.UniqueIdentifier).Value = pinCodeId;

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


}