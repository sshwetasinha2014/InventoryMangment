using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PurchaseInventoryList : System.Web.UI.Page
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
            ds = objmain.getAllPurchaseInventory(organizationId); // Your method in Main class for Orders
            objcom.bindgrid(ds, ref grd);
        }
    }
    private void LoadAccounts()
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dsAccount = objmain.GetAllAccountsforPurchase(organizationId);
            objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccount);
            dsAccount.Clear();
        }

    }
    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd.PageIndex = e.NewPageIndex;
        bindgriddata();
        BindOrderdetails();
    }
    private void BindOrderdetails()
    {
        DataSet ds = new DataSet();

        try
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("PurchaseManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 1. Action Parameter
                    cmd.Parameters.AddWithValue("@Action", "Search_PurchaseList");

                    
                    SqlParameter purchaseIdParam = new SqlParameter("@PurchaseId", SqlDbType.UniqueIdentifier);
                    purchaseIdParam.Direction = ParameterDirection.Output;
                    purchaseIdParam.Value = DBNull.Value; 
                    cmd.Parameters.Add(purchaseIdParam);

                    // 3. Account / Supplier (Dropdown value)
                    Guid accGuid;
                    if (!string.IsNullOrEmpty(ddlAccount.SelectedValue) && Guid.TryParse(ddlAccount.SelectedValue, out accGuid))
                    {
                        cmd.Parameters.Add("@SupplierId", SqlDbType.UniqueIdentifier).Value = accGuid;
                    }
                    else
                    {
                        cmd.Parameters.Add("@SupplierId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
                    }
                    cmd.Parameters.Add("@OrganizationId", organizationId);
                    // 4. Purchase Number (SP expects @PurchaseNumber, not @InvoiceNumber)
                    if (!string.IsNullOrWhiteSpace(txtpurchaseno.Text))
                    {
                        cmd.Parameters.Add("@PurchaseNumber", SqlDbType.NVarChar, 200).Value = txtpurchaseno.Text.Trim();
                    }
                    else
                    {
                        cmd.Parameters.Add("@PurchaseNumber", SqlDbType.NVarChar, 200).Value = DBNull.Value;
                    }

                    // 5. Status Code (Mapping to your SP's @StatusCode)
                    if (!string.IsNullOrEmpty(ddlStatus.SelectedValue) && ddlStatus.SelectedValue != "0" && ddlStatus.SelectedValue != "")
                    {
                        cmd.Parameters.Add("@StatusCode", SqlDbType.NVarChar, 40).Value = ddlStatus.SelectedValue;
                    }
                    else
                    {
                        cmd.Parameters.Add("@StatusCode", SqlDbType.NVarChar, 40).Value = DBNull.Value;
                    }

                    // 6. From Date Filter
                    DateTime fromDate;
                    if (DateTime.TryParse(txtFromDate.Text, out fromDate))
                    {
                        cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    }
                    else
                    {
                        cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = DBNull.Value;
                    }

                    // 7. To Date Filter
                    DateTime toDate;
                    if (DateTime.TryParse(txtToDate.Text, out toDate))
                    {
                        cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                    }
                    else
                    {
                        cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = DBNull.Value;
                    }

                    // Execute and Fill
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);

                    // Bind to GridView
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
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
        catch (Exception ex)
        {
           
            // Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
        }
    }


    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Modify")
        {
            Guid accountId = Guid.Parse(e.CommandArgument.ToString());
            Response.Redirect("PurchaseInventory.aspx?PurchaseId=" + accountId);
        }
        else if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid accountId = Guid.Parse(e.CommandArgument.ToString());
            string status = e.CommandName == "Active" ? "1" : "0";
            UpdateAccountStatus(accountId, status);
            bindgriddata();
        }
    }

    private void UpdateAccountStatus(Guid accountId, string status)
    {
        objmain.stateCode_active_inactive_PurchaseInventory(accountId, status);
    }



    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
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
        Response.Redirect("PurchaseInventory.aspx");
    }

    protected void ddlAccount_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindOrderdetails();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindOrderdetails();
    }
}