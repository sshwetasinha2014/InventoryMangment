using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

//using Microsoft.Xrm.Client.Services;
//using Microsoft.Xrm.Client;

public partial class MyProfile : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    DataSet ds = new DataSet();
    string orderId = "";
    string userName = "", organizationId = "", systemUserId = "";
    Main objmain = new Main();
    Common objcom = new Common();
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
        // var sds = 
        if (!Page.IsPostBack)
        {
            bindDropDownloadRegion();
            LoadUserProfile();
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
    private void LoadUserProfile()
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("SystemUsersManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                cmd.Parameters.AddWithValue("@SystemUserId", systemUserId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    // Fill fields from DB
                    ddlSalutation.SelectedValue = dr["Salutation"].ToString();
                    txtFirstName.Text = dr["FirstName"].ToString();
                    txtLastName.Text = dr["LastName"].ToString();
                    txtEmaiId.Text = dr["Email"].ToString();
                    txtMobileNo.Text = dr["MobilePhone"].ToString();
                    txtPhoneNo.Text = dr["HomePhone"].ToString();
                    //txtAddress1.Text = dr["AddressLine1"].ToString() == null ? "" : dr["AddressLine1"].ToString();
                    //txtAddress2.Text = dr["AddressLine2"].ToString() == null ? "" : dr["AddressLine2"].ToString();

                    // optional fields (handle nulls gracefully)
                    //if (dr.Table.Columns.Contains("PinCodeId"))
                    //    ddlPinCode.SelectedValue = dr["PinCodeId"].ToString();

                    //if (dr.Table.Columns.Contains("CityId"))
                    //    ddlCity.SelectedValue = dr["CityId"].ToString();

                    //if (dr.Table.Columns.Contains("StateId"))
                    //    ddlState.SelectedValue = dr["StateId"].ToString();
                }
                else
                {
                    // Handle case where no user record found
                    Response.Redirect("Login.aspx");
                }
            }
        }
    }
}

