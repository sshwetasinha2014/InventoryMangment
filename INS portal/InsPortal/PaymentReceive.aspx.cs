using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;

public partial class PaymentReceive : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    Main objmain = new Main();
    Common objcom = new Common();
    string userName = "", organizationId = "", systemUserId = "";

    // Key name for ViewState staged payments table
    private const string VS_STAGED_PAYMENTS = "VS_StagedPayments";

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
            InitStagedPaymentsTable();
            BindPendingInvoices();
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

    private void InitStagedPaymentsTable()
    {
        if (ViewState[VS_STAGED_PAYMENTS] == null)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("InvoiceId", typeof(Guid));
            dt.Columns.Add("InvoiceNumber", typeof(string));
            dt.Columns.Add("PaymentDate", typeof(DateTime));
            dt.Columns.Add("PaymentMode", typeof(string));
            dt.Columns.Add("Reference", typeof(string));
            dt.Columns.Add("Amount", typeof(decimal));
            ViewState[VS_STAGED_PAYMENTS] = dt;
        }
        BindStagedPaymentsGrid();
    }

    private void BindStagedPaymentsGrid()
    {
        grdStagedPayments.DataSource = ViewState[VS_STAGED_PAYMENTS] as DataTable;
        grdStagedPayments.DataBind();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindPendingInvoices();
    }

      private void BindPendingInvoices()
    {
        DataSet ds = new DataSet();

        string accountId = ddlAccount.SelectedValue;
        string invoiceNo = txtInvoiceNo.Text.Trim();

        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("PaymentsManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "search_Pending_invoice");
                // Account
                Guid accGuid;
                if (!string.IsNullOrWhiteSpace(accountId) && Guid.TryParse(accountId, out accGuid))
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = accGuid;
                else
                    cmd.Parameters.Add("@AccountId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
                cmd.Parameters.Add("@OrganizationId", organizationId);
                // Invoice No
                if (!string.IsNullOrWhiteSpace(invoiceNo))
                    cmd.Parameters.Add("@InvoiceNo", SqlDbType.NVarChar).Value = invoiceNo;
                else
                    cmd.Parameters.Add("@InvoiceNo", SqlDbType.NVarChar).Value = DBNull.Value;

                // From Date
                DateTime fromDate;
                if (DateTime.TryParse(txtFromDate.Text, out fromDate))
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate;
                else
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = DBNull.Value;

                // To Date
                DateTime toDate;
                if (DateTime.TryParse(txtToDate.Text, out toDate))
                    cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate;
                else
                    cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = DBNull.Value;
               
                SqlParameter outParam = new SqlParameter("@PaymentIdOut", SqlDbType.UniqueIdentifier);
                outParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outParam);


                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
        }

        objcom.bindgrid(ds, ref grdPendingInvoices);
        txtInvoiceNo.Text = string.Empty;
        txtFromDate.Text = string.Empty;
        txtToDate.Text = string.Empty;
        //ddlAccount.SelectedIndex = 0;
    }


    protected void ddlAccount_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindPendingInvoices();
    }

    protected void grdPendingInvoices_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPendingInvoices.PageIndex = e.NewPageIndex;
        BindPendingInvoices();
    }

    protected void grdPendingInvoices_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        // nothing special for now
    }

    protected void grdPendingInvoices_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "AddPayment")
        {
            // CommandArgument is InvoiceId
            Guid invoiceId = Guid.Parse(e.CommandArgument.ToString());

            // find containing row to read the inputs
            GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
            TextBox txtDate = (TextBox)row.FindControl("txtPaymentDate");
            DropDownList ddlMode = (DropDownList)row.FindControl("ddlPaymentMode");
            TextBox txtRef = (TextBox)row.FindControl("txtReference");
            TextBox txtAmt = (TextBox)row.FindControl("txtPayAmount");
            Label lblInvNo = (Label)row.FindControl("lblInvNo");
            Label lblOutstanding = (Label)row.FindControl("lblOutstanding");

            DateTime payDate;
            if (!DateTime.TryParse(txtDate.Text.Trim(), out payDate))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Enter valid payment date.');", true);
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmt.Text.Trim(), out amount) || amount <= 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Enter valid payment amount.');", true);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRef.Text))
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "alert",
                    "alert('Reference No is required.');",
                    true
                );
                return;
            }

            // compute outstanding (TotalAmount - TotalReceived)
            decimal outstanding = 0;
            decimal lblOutVal;
            if (decimal.TryParse(lblOutstanding.Text.Trim(), out lblOutVal))
                outstanding = lblOutVal;
            else
            {
                // fallback: fetch from DB
                outstanding = GetOutstandingAmount(invoiceId);
            }

            // Sum of staged payments for this invoice
            decimal stagedForThisInvoice = 0;
            DataTable staged = ViewState[VS_STAGED_PAYMENTS] as DataTable;
            foreach (DataRow r in staged.Rows)
            {
                if ((Guid)r["InvoiceId"] == invoiceId)
                    stagedForThisInvoice += (decimal)r["Amount"];
            }

            if (amount > (outstanding - stagedForThisInvoice))
               
               
                    {
                ClientScript.RegisterStartupScript(this.GetType(),"alert", "alert('Amount exceeds outstanding. Outstanding: "
                + outstanding.ToString("0.00")+ ", already staged: "+ stagedForThisInvoice.ToString("0.00") + "');", true);
                return;
            }

            // Add to staged payments table in ViewState
            DataRow dr = staged.NewRow();
            dr["InvoiceId"] = invoiceId;
            dr["InvoiceNumber"] = lblInvNo.Text;
            dr["PaymentDate"] = payDate;
            dr["PaymentMode"] = ddlMode.SelectedValue;
            dr["Reference"] = txtRef.Text.Trim();
            dr["Amount"] = amount;
            staged.Rows.Add(dr);

            ViewState[VS_STAGED_PAYMENTS] = staged;
            BindStagedPaymentsGrid();

            // clear amount textbox for row (client-side would be nicer, but do server-side)
            txtAmt.Text = "";
        }
        else if (e.CommandName == "View")
        {
            Guid invoiceId = Guid.Parse(e.CommandArgument.ToString());
            Response.Redirect("ViewPayments.aspx?InvoiceId=" + invoiceId.ToString(), false);
        }
    }

    private decimal GetOutstandingAmount(Guid invoiceId)
    {
        decimal total = 0, received = 0;
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand(@"SELECT ISNULL(TotalAmount,0) AS TotalAmount,
                ISNULL((SELECT SUM(PaymentAmount) FROM Payments p WHERE p.InvoiceId = i.InvoiceId),0) AS TotalReceived
                FROM Invoices i WHERE i.InvoiceId = @InvoiceId", con))
            {
                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        total = rdr["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalAmount"]) : 0;
                        received = rdr["TotalReceived"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalReceived"]) : 0;
                    }
                }
            }
        }
        return total - received;
    }

    protected void grdStagedPayments_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "RemoveStaged")
        {
            int idx = Convert.ToInt32(e.CommandArgument);
            DataTable dt = ViewState[VS_STAGED_PAYMENTS] as DataTable;
            if (dt != null && idx >= 0 && idx < dt.Rows.Count)
            {
                dt.Rows.RemoveAt(idx);
                ViewState[VS_STAGED_PAYMENTS] = dt;
                BindStagedPaymentsGrid();
            }
        }
    }

    protected void btnClearStaged_Click(object sender, EventArgs e)
    {
        ViewState[VS_STAGED_PAYMENTS] = null;
        InitStagedPaymentsTable();
    }

    protected void btnSavePayments_Click(object sender, EventArgs e)
    {
        DataTable staged = ViewState[VS_STAGED_PAYMENTS] as DataTable;
        if (staged == null || staged.Rows.Count == 0)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No payments staged.');", true);
            return;
        }

        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();
            using (SqlTransaction tx = con.BeginTransaction())
            {
                try
                {
                    foreach (DataRow r in staged.Rows)
                    {
                        Guid paymentId = Guid.NewGuid();
                        Guid invoiceId = (Guid)r["InvoiceId"];
                        DateTime payDate = (DateTime)r["PaymentDate"];
                        string mode = r["PaymentMode"].ToString();
                        string reference = r["Reference"].ToString();
                        decimal amount = (decimal)r["Amount"];

                        // Insert payment - using PaymentsManagement SP
                        using (SqlCommand cmd = new SqlCommand("PaymentsManagement", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@Action", "INSERT");

                            // For INSERT, @PaymentId input is not required by the SP logic,
                            // but keeping it doesn't hurt if you want:
                            cmd.Parameters.AddWithValue("@PaymentId", paymentId);

                            cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                            cmd.Parameters.AddWithValue("@PaymentAmount", amount);
                            cmd.Parameters.AddWithValue("@PaymentDate", payDate);
                            cmd.Parameters.AddWithValue("@PaymentMode", mode);
                            cmd.Parameters.AddWithValue("@OrganizationId", organizationId.ToString());
                            cmd.Parameters.AddWithValue("@Reference", reference);
                            cmd.Parameters.AddWithValue(
                                "@CreatedBy",
                                string.IsNullOrEmpty(systemUserId) ? (object)DBNull.Value : new Guid(systemUserId)
                            );

                            // 🔴 IMPORTANT: add the OUTPUT parameter expected by the SP
                            var outParam = cmd.Parameters.Add("@PaymentIdOut", SqlDbType.UniqueIdentifier);
                            outParam.Direction = ParameterDirection.Output;

                            cmd.ExecuteNonQuery();

                            // (Optional) read the new PaymentId if you need it
                            Guid newPaymentId = Guid.Empty;
                            if (outParam.Value != DBNull.Value)
                            {
                                newPaymentId = (Guid)outParam.Value;
                                // you can log/store newPaymentId if needed
                            }
                        }


                        // After insert, compute total received for invoice (existing + staged up to current)
                        decimal totalReceived = 0;
                        using (SqlCommand cmd2 = new SqlCommand(@"SELECT ISNULL(SUM(PaymentAmount),0) FROM Payments WHERE InvoiceId = @InvoiceId", con, tx))
                        {
                            cmd2.Parameters.AddWithValue("@InvoiceId", invoiceId);
                            object obj = cmd2.ExecuteScalar();
                            totalReceived = obj != DBNull.Value ? Convert.ToDecimal(obj) : 0;
                        }

                        // Get invoice total
                        decimal invoiceTotal = 0;
                        using (SqlCommand cmd3 = new SqlCommand("SELECT ISNULL(TotalAmount,0) FROM Invoices WHERE InvoiceId = @InvoiceId", con, tx))
                        {
                            cmd3.Parameters.AddWithValue("@InvoiceId", invoiceId);
                            object obj = cmd3.ExecuteScalar();
                            invoiceTotal = obj != DBNull.Value ? Convert.ToDecimal(obj) : 0;
                        }

                        // Update invoice state: Paid if totalReceived >= invoiceTotal else leave as pending (statecode/statuscode)
                        if (totalReceived >= invoiceTotal && invoiceTotal > 0)
                        {
                            using (SqlCommand cmd4 = new SqlCommand("UPDATE Invoices SET StateCode = 3, StatusCode = 3, ModifiedOn = GETDATE() WHERE InvoiceId = @InvoiceId", con, tx))
                            {
                                cmd4.Parameters.AddWithValue("@InvoiceId", invoiceId);
                                cmd4.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // mark partially paid / pending - you can adjust codes as per your app logic
                            using (SqlCommand cmd5 = new SqlCommand("UPDATE Invoices SET StateCode = 2, StatusCode = 2, ModifiedOn = GETDATE() WHERE InvoiceId = @InvoiceId", con, tx))
                            {
                                cmd5.Parameters.AddWithValue("@InvoiceId", invoiceId);
                                cmd5.ExecuteNonQuery();
                            }
                        }
                    }

                    tx.Commit();
                    // clear staged
                    ViewState[VS_STAGED_PAYMENTS] = null;
                    InitStagedPaymentsTable();
                    BindPendingInvoices();

                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Payments saved successfully.');", true);
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error saving payments: " + ex.Message.Replace("'", "\\'") + "');", true);
                }
            }
        }
    }
    /// <summary>
    /// Safely converts object (possibly DBNull) to decimal.
    /// Treats null/DBNull as 0.00m.
    /// </summary>
    protected decimal SafeDecimal(object obj)
    {
        if (obj == null || obj == DBNull.Value) return 0m;

        // If it is already decimal or double etc, try to convert safely
        try
        {
            return Convert.ToDecimal(obj);
        }
        catch
        {
            // fallback
            decimal parsed;
            if (decimal.TryParse(obj.ToString(), out parsed)) return parsed;
            return 0m;
        }
    }

    /// <summary>
    /// Called from markup to compute outstanding = TotalAmount - TotalReceived (as formatted string).
    /// Both parameters can be DBNull — SafeDecimal handles them.
    /// </summary>
    protected string GetOutstanding(object totalAmountObj, object totalReceivedObj)
    {
        decimal total = SafeDecimal(totalAmountObj);
        decimal received = SafeDecimal(totalReceivedObj);
        decimal outstanding = total - received;
        return outstanding.ToString("0.00");
    }

    protected void btnAddAdvance_Click(object sender, EventArgs e)
    {
        DateTime advDate;
        if (!DateTime.TryParse(txtdate.Text, out advDate) || advDate.Date < DateTime.Today)
        {
            ScriptManager.RegisterStartupScript(
                this, GetType(),
                "alert",
                "alert('Past date is not allowed for advance payment');",
                true
            );
            return;
        }

        using (SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand("PaymentsManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Action", "INSERTADVANCE");
                cmd.Parameters.AddWithValue("@AccountId", ddlAccount.SelectedValue);
                cmd.Parameters.AddWithValue("@PaymentAmount", Convert.ToDecimal(txtAdvanceAmount.Text));
                cmd.Parameters.AddWithValue("@PaymentDate", Convert.ToDateTime(txtdate.Text));
                cmd.Parameters.AddWithValue("@OrganizationId", organizationId.ToString());
                cmd.Parameters.AddWithValue("@PaymentMode", ddladvancePaymentMode.SelectedItem.Text);
                cmd.Parameters.AddWithValue("@Reference", txtAdvanceReference.Text);
                cmd.Parameters.AddWithValue(
                              "@CreatedBy",
                              string.IsNullOrEmpty(systemUserId) ? (object)DBNull.Value : new Guid(systemUserId)
                          );
                
                SqlParameter outParam = new SqlParameter("@PaymentIdOut", SqlDbType.UniqueIdentifier);
                outParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outParam);

                con.Open();
                cmd.ExecuteNonQuery();

                Guid paymentId = (Guid)outParam.Value;
            }
        }

        // success message
        ScriptManager.RegisterStartupScript(
            this, GetType(),
            "msg",
            "alert('Advance payment saved successfully');",
            true
        );

        ClearAdvanceForm();
    }
    private void ClearAdvanceForm()
    {
        txtAdvanceAmount.Text = "";
        ddlAccount.SelectedIndex = 0;       // reset account dropdown
        txtdate.Text = "";
        ddladvancePaymentMode.SelectedIndex = 0; // reset payment mode dropdown
        txtAdvanceReference.Text = "";
    }

}
