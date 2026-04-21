using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InvoiceList : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string userName = "", organizationId = "", systemUserId = "";
    DataSet ds = new DataSet();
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

        if (!Page.IsPostBack)
        {
            LoadAccounts();
            BindOrderdetails();
           // BindGridData();
        }
    }

    // Bind invoices grid
    public void BindGridData()
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            ds = objmain.getAllInvoices(organizationId); // Implement this in Main to fetch invoices dataset
            objcom.bindgrid(ds, ref grdInvoices);
        }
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
    protected void grdInvoices_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Modify")
        {
            Guid invoiceId = Guid.Parse(e.CommandArgument.ToString());
            // redirect to InvoiceHeader or InvoiceDetails page (create InvoiceHeader.aspx if needed)
            Response.Redirect("InvoiceView.aspx?InvoiceId=" + invoiceId.ToString());
        }
        else if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid invoiceId = Guid.Parse(e.CommandArgument.ToString());
            string status = e.CommandName == "Active" ? "1" : "0";
            UpdateInvoiceStatus(invoiceId, status);
            BindOrderdetails();
        }
    }

    private void UpdateInvoiceStatus(Guid invoiceId, string status)
    {
        // Implement a method in Main class to update invoice state code
        objmain.stateCode_active_inactive_Invoices(invoiceId, status);
    }

    protected void grdInvoices_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdInvoices.PageIndex = e.NewPageIndex;
        BindGridData();
        BindOrderdetails();
    }



    protected void grdInvoices_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hfState = (HiddenField)e.Row.FindControl("hfState");
            Button btnActive = (Button)e.Row.FindControl("btnActive");
            Button btnInactive = (Button)e.Row.FindControl("btnInactive");

            if (hfState != null && hfState.Value == "1")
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

    protected void grdInvoices_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        // optional: implement deletion if needed
    }

    protected void grdInvoices_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdInvoices.EditIndex = e.NewEditIndex;
        BindGridData();
    }

    protected void btnCreateInvoice_Click(object sender, EventArgs e)
    {
        // Redirect to invoice creation page (InvoiceHeader.aspx)
        Response.Redirect("InvoiceHeader.aspx");
    }

    private void BindOrderdetails()
    {
        DataSet ds = new DataSet();

        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("InvoicesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "Search_InvoiceList");

                // 1. Account (GUID) - Proper Handling
                Guid accGuid;
                if (!string.IsNullOrEmpty(ddlAccount.SelectedValue) && Guid.TryParse(ddlAccount.SelectedValue, out accGuid))
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = accGuid;
                else
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;

                // 2. Order Number
                if (!string.IsNullOrWhiteSpace(txtinvno.Text))
                    cmd.Parameters.Add("@InvoiceNumber", SqlDbType.NVarChar).Value = txtinvno.Text.Trim();
                else
                    cmd.Parameters.Add("@InvoiceNumber", SqlDbType.NVarChar).Value = DBNull.Value;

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
                    grdInvoices.DataSource = ds.Tables[0];
                    grdInvoices.DataBind();
                }
                else
                {
                    grdInvoices.DataSource = null;
                    grdInvoices.DataBind();
                }
            }
        }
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
