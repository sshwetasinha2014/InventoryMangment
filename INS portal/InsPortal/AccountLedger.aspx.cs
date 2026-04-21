using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AccountLedger : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    Main objmain = new Main();
    Common objcom = new Common();
    string userName = "", organizationId = "", systemUserId = "";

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

        if (!IsPostBack)
        {
            LoadAccounts();
            //SetDefaultDates(); // optional
        }
    }

    // =======================
    // Bind Account Dropdown
    // =======================
    private void LoadAccounts()
    {
        

        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dsAccount = objmain.getAllAccounts(organizationId);
            objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccount);
            dsAccount.Clear();

        }
    }

    // =======================
    // Default Dates (Optional)
    // =======================
    void SetDefaultDates()
    {
        txtFromDate.Text = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
                                .ToString("yyyy-MM-dd");
        txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
    }

    // =======================
    // Search Button Click
    // =======================
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string message = "";

        // -----------------------
        // 1️⃣ Account validation
        // -----------------------
        //if (ddlAccount.SelectedValue == "0")
        //{
        //    message = "Please select an account";
        //}

        // -----------------------
        // 2️⃣ Date validation
        // -----------------------
        DateTime fromDate = DateTime.MinValue;
        DateTime toDate = DateTime.MinValue;
        bool isFromValid = string.IsNullOrEmpty(txtFromDate.Text) || DateTime.TryParse(txtFromDate.Text, out fromDate);
        bool isToValid = string.IsNullOrEmpty(txtToDate.Text) || DateTime.TryParse(txtToDate.Text, out toDate);

        if (!isFromValid)
        {
            message = "Invalid From Date";
        }
        else if (!isToValid)
        {
            message = "Invalid To Date";
        }
        else if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text) && fromDate > toDate)
        {
            message = "From Date cannot be greater than To Date";
        }

        if (!string.IsNullOrEmpty(message))
        {
            // Show error using client-side modal
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + message + "');", true);


            grdLedger.DataSource = null;
            grdLedger.DataBind();
            ClearTotals();
            return;
        }

        // -----------------------
        // 3️⃣ Load Ledger Data
        // -----------------------
        DataTable dt = GetLedgerData();

        grdLedger.DataSource = dt;
        grdLedger.DataBind();

        CalculateTotals(dt);
    }

    // =======================
    // Get Ledger Data from SP
    // =======================
    DataTable GetLedgerData()
    {
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("PaymentsManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Action", "ACCOUNT_LEDGER");

            // AccountId
            if (string.IsNullOrEmpty(ddlAccount.SelectedValue) || ddlAccount.SelectedValue == "0")
                cmd.Parameters.AddWithValue("@AccountId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@AccountId", Guid.Parse(ddlAccount.SelectedValue));

            // From Date
            if (string.IsNullOrEmpty(txtFromDate.Text))
                cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(txtFromDate.Text));

            // To Date
            if (string.IsNullOrEmpty(txtToDate.Text))
                cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(txtToDate.Text));
            cmd.Parameters.AddWithValue("@OrganizationId", organizationId);
            //REQUIRED OUTPUT PARAM (even if unused)
            SqlParameter outParam = new SqlParameter("@PaymentIdOut", SqlDbType.UniqueIdentifier);
            outParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outParam);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }

        return dt;
    }



    // =======================
    // Calculate Summary Totals
    // =======================
   
    void CalculateTotals(DataTable dt)
    {
        decimal totalInvoice = 0;
        decimal totalPaid = 0;
        decimal totalOutstanding = 0;
        decimal totalAdvanceAmount = 0;

        foreach (DataRow row in dt.Rows)
        {
            // 1. Total Bill Amount
            if (row["TotalAmount"] != DBNull.Value)
                totalInvoice += Convert.ToDecimal(row["TotalAmount"]);

            // 2. TOTAL PAYMENT RECEIVED 
           
            if (row["InvoiceId"] != DBNull.Value && row["PaidAmount"] != DBNull.Value)
            {
                totalPaid += Convert.ToDecimal(row["PaidAmount"]);
            }

            // 3. BALANCE (Invoice wise)
            if (row["Balance"] != DBNull.Value)
                totalOutstanding += Convert.ToDecimal(row["Balance"]);

            // 4. ADVANCE AMOUNT 
            if (row["InvoiceId"] == DBNull.Value && row["PaidAmount"] != DBNull.Value)
            {
                totalAdvanceAmount += Convert.ToDecimal(row["PaidAmount"]);
            }
        }

        // Display values
        lbltam.Text = totalAdvanceAmount.ToString("0.00");
        lblTotalInvoice.Text = totalInvoice.ToString("0.00");
        lblTotalPaid.Text = totalPaid.ToString("0.00"); // 
        lblTotalOutstanding.Text = totalOutstanding.ToString("0.00"); 
    }
    // =======================
    // Clear Totals
    // =======================
    void ClearTotals()
    {
        lblTotalInvoice.Text = "0.00";
        lblTotalPaid.Text = "0.00";
        lblTotalOutstanding.Text = "0.00";
    }
    protected void grdLedger_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        // 1. Naya page index set karein
        grdLedger.PageIndex = e.NewPageIndex;

        GetLedgerData();
    }

}
