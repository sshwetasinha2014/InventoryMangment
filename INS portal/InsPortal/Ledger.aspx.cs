using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Ledger : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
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
            LoadLedger();
        }
    }
    
    private void LoadAccounts()
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dsAccount = objmain.getAllAccounts(organizationId); // Must return AccountId, AccountName
            objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccount);
            dsAccount.Clear();
        }
    }
    void SetDefaultDates()
    {
        txtFromDate.Text = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
                                .ToString("yyyy-MM-dd");
        txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string message = "";

        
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

            return;
        }
        DataTable dt = LoadLedger();

        grdLedger.DataSource = dt;
        grdLedger.DataBind();

        CalculateSummary(dt);
    }
    DataTable LoadLedger()
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand("PaymentsManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Action", "LEDGER");

                if (ddlAccount.SelectedValue != "0")
                    cmd.Parameters.AddWithValue("@AccountId", ddlAccount.SelectedValue);
                else
                    cmd.Parameters.AddWithValue("@AccountId", DBNull.Value);
                cmd.Parameters.AddWithValue("@OrganizationId ", organizationId);
                if (!string.IsNullOrEmpty(txtFromDate.Text))
                    cmd.Parameters.AddWithValue("@FromDate", txtFromDate.Text);
                else
                    cmd.Parameters.AddWithValue("@FromDate", DBNull.Value);

                if (!string.IsNullOrEmpty(txtToDate.Text))
                    cmd.Parameters.AddWithValue("@ToDate", txtToDate.Text);
                else
                    cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);

                cmd.Parameters.AddWithValue("@PaymentId", DBNull.Value);
                cmd.Parameters.AddWithValue("@InvoiceId", DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentAmount", DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentMode", DBNull.Value);
                cmd.Parameters.AddWithValue("@Reference", DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);
                cmd.Parameters.AddWithValue("@ModifiedBy", DBNull.Value);
                cmd.Parameters.AddWithValue("@OwnerId", DBNull.Value);
                cmd.Parameters.AddWithValue("@StateCode", DBNull.Value);
                cmd.Parameters.AddWithValue("@StatusCode", DBNull.Value);
                cmd.Parameters.AddWithValue("@InvoiceNo", DBNull.Value);

                SqlParameter pOut = new SqlParameter("@PaymentIdOut", SqlDbType.UniqueIdentifier);
                pOut.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pOut);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                
                da.Fill(dt);

                grdLedger.DataSource = dt;
                grdLedger.DataBind();
                CalculateSummary(dt);
               
            }
        }
        return dt;
    }

    private void CalculateSummary(DataTable dt)
    {
        decimal runningBalance = 0;
        decimal totalDebit = 0;   // "Total Bill" 
        decimal totalCredit = 0;  // "Total Received" 
        decimal advanceOnly = 0;  // "Advance Received" 

        foreach (DataRow row in dt.Rows)
        {
            string refType = row["RefType"].ToString().ToUpper();
            decimal d = row["Debit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Debit"]);
            decimal c = row["Credit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Credit"]);

            if (refType == "OPENING")
            {
                runningBalance = Convert.ToDecimal(row["Balance"]);
            }
            else
            {
                runningBalance = runningBalance + d - c;
                totalDebit += d;
                totalCredit += c;

                if (refType == "ADVANCE")
                {
                    advanceOnly += c;
                }
            }
            row["Balance"] = runningBalance;
        }

        //Summary Boxes
        lblTotalAdvance.Text = advanceOnly.ToString("0.00");
        lblTotalPaid.Text = totalDebit.ToString("0.00");    // Total Bill (Debit)
        lblTotalInvoice.Text = totalCredit.ToString("0.00"); // Total Received (Credit)

        //Closing Balance 
        if (runningBalance > 0)
        {
            lblTotalOutstanding.Text = runningBalance.ToString("0.00");
            lblTotalOutstanding.CssClass = "label label-danger"; 
            lblClosingStatus.Text = "Outstanding Amount";
        }
        else if (runningBalance < 0)
        {
            lblTotalOutstanding.Text = Math.Abs(runningBalance).ToString("0.00");
            lblTotalOutstanding.CssClass = "label label-success"; // Green for Advance
            lblClosingStatus.Text = "Advance Balance";
        }
        else
        {
            lblTotalOutstanding.Text = "0.00";
            lblTotalOutstanding.CssClass = "label label-default";
            lblClosingStatus.Text = "Settled";
        }
    }
    protected void grdLedger_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string refType = DataBinder.Eval(e.Row.DataItem, "RefType").ToString().ToUpper();

            if (refType == "OPENING")
            {
               
                e.Row.CssClass = "opening-row-style";
                Label lblType = (Label)e.Row.FindControl("lblType");                                                    
                e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
            }
        }
    }
    protected void grdLedger_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdLedger.PageIndex = e.NewPageIndex;
        LoadLedger();
    }
}