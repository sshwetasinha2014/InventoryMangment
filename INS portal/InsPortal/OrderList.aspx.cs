using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OrderList : System.Web.UI.Page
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
        if (!Page.IsPostBack)
        {
            LoadAccounts();
            BindOrderdetails();
            bindgriddata();
           
        }
    }

    // ✅ Bind Grid
    public void bindgriddata()
    {
      
        if (!string.IsNullOrEmpty(organizationId))

        {

            DataSet dsAccount = objmain.getAllOrders(organizationId);

            objcom.bindgrid(dsAccount, ref grd);

        }
    }
    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Modify")
        {
            Guid accountId = Guid.Parse(e.CommandArgument.ToString());
            Response.Redirect("OrderHeader.aspx?OrderId=" + accountId);
        }
        else if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid accountId = Guid.Parse(e.CommandArgument.ToString());
            string status = e.CommandName == "Active" ? "1" : "0";
            UpdateAccountStatus(accountId, status);
            BindOrderdetails();
        }
    }

    private void UpdateAccountStatus(Guid orderid, string status)
    {
        objmain.stateCode_active_inactive_order(orderid, status);
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd.PageIndex = e.NewPageIndex;
        bindgriddata();
        BindOrderdetails();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindOrderdetails();
    }
    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hfState = (HiddenField)e.Row.FindControl("hfState");
            Button btnActive = (Button)e.Row.FindControl("btnActive");
            Button btnInactive = (Button)e.Row.FindControl("btnInactive");

            if (hfState != null && hfState.Value == "Active")
            {
                // Already Active
                btnActive.Visible = false;
                btnInactive.Visible = true;
            }
            else
            {
                // Already Inactive
                btnActive.Visible = true;
                btnInactive.Visible = false;
            }
        }
    }
    protected void grd_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void grd_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grd.EditIndex = e.NewEditIndex;
        bindgriddata();
    }
    protected void btnCreateOrder_Click(object sender, EventArgs e)
    {
        Response.Redirect("OrderHeader.aspx");
    }
    private void LoadAccounts()
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dsAccount = objmain.getAllAccounts(organizationId);
            objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccount);
            dsAccount.Clear();
        }
    }
    private void BindOrderdetails()
    {
        DataSet ds = new DataSet();

        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("OrdersManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "Search_OrderList");

                // 1. Account (GUID) - Proper Handling
                Guid accGuid;
                if (!string.IsNullOrEmpty(ddlAccount.SelectedValue) && Guid.TryParse(ddlAccount.SelectedValue, out accGuid))
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = accGuid;
                else
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;

                // 2. Order Number
                if (!string.IsNullOrWhiteSpace(txtorderno.Text))
                    cmd.Parameters.Add("@OrderNumber", SqlDbType.NVarChar).Value = txtorderno.Text.Trim();
                else
                    cmd.Parameters.Add("@OrderNumber", SqlDbType.NVarChar).Value = DBNull.Value;

                // 3. Status Code (INT)
                int statusVal;
                if (!string.IsNullOrEmpty(ddlStatus.SelectedValue) && int.TryParse(ddlStatus.SelectedValue, out statusVal) && statusVal > 0)
                    cmd.Parameters.Add("@StatusCode", SqlDbType.Int).Value = statusVal;
                else
                    cmd.Parameters.Add("@StatusCode", SqlDbType.Int).Value = DBNull.Value;

                // 4. From Date
                DateTime fromDate;
                if (DateTime.TryParse(txtFromDate.Text, out fromDate))
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate;
                else
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = DBNull.Value;

                // 5. To Date
                DateTime toDate;
                if (DateTime.TryParse(txtToDate.Text, out toDate))
                    cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate;
                else
                    cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = DBNull.Value;

                cmd.Parameters.Add("@OrganizationId", organizationId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);

                // ✅ CRITICAL: Binding the data to GridView
                if (ds.Tables.Count > 0)
                {
                    grd.DataSource = ds.Tables[0];
                    grd.DataBind();
                }
                else
                {
                    grd.DataSource = null;
                    grd.DataBind();
                }
            }
        }
    }
        
    protected void ddlAccount_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindOrderdetails();
    }

  

}
