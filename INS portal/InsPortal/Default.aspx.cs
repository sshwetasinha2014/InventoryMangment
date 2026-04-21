using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;

public partial class _Default : System.Web.UI.Page
{
    protected string InvoiceStatusChartDataJson = "";
    protected string AccountChartDataJson = "";
    protected string InventoryChartDataJson = "";

    string userName = "", organizationId = "", systemUserId = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["ManageSession"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        string[] sessionValues = Session["ManageSession"].ToString().Split(';');
        userName = sessionValues[0];
        organizationId = sessionValues[1];
        systemUserId = sessionValues[2];
        if (!IsPostBack)
        {
            LoadInvoiceStatusChartData();
            LoadAccountChartData();
            LoadInventoryChartData();
            LoadAccountLedger();

            // ✅ Invoice Chart Default
            if (string.IsNullOrWhiteSpace(InvoiceStatusChartDataJson) || InvoiceStatusChartDataJson == "{}")
            {
                InvoiceStatusChartDataJson = "{ \"labels\": [\"No Data\"], \"paid\": [0], \"pending\": [0] }";
            }

            // ✅ Account Chart Default
            if (string.IsNullOrWhiteSpace(AccountChartDataJson) || AccountChartDataJson == "{}")
            {
                AccountChartDataJson = "{ \"labels\": [\"No Data\"], \"paid\": [0], \"pending\": [0] }";
            }

            // ✅ Inventory Chart Default
            if (string.IsNullOrWhiteSpace(InventoryChartDataJson) || InventoryChartDataJson == "{}")
            {
                InventoryChartDataJson = "{ \"labels\": [\"No Data\"], \"data\": [0] }";
            }
        }
    }

    // ================= ACCOUNT CHART =================
    private void LoadAccountChartData()
    {
        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            string query = @"
            SELECT
                acc.Name AS AccountName,
                ISNULL(SUM(i.TotalAmount), 0) AS TotalInvoiceAmount,
                ISNULL(SUM(p.PaymentAmount), 0) AS TotalPaidAmount,
                ISNULL(SUM(i.TotalAmount),0) - ISNULL(SUM(p.PaymentAmount),0) AS TotalPendingAmount
            FROM dbo.Accounts acc
            LEFT JOIN dbo.Invoices i 
                ON i.AccountId = acc.AccountId 
                AND i.OrganizationId = @OrganizationId
            LEFT JOIN dbo.Payments p 
                ON i.InvoiceId = p.InvoiceId 
                AND p.OrganizationId = @OrganizationId
            WHERE acc.OrganizationId = @OrganizationId
            GROUP BY acc.Name
            ORDER BY acc.Name";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@OrganizationId", Guid.Parse(organizationId));

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    List<string> labels = new List<string>();
                    List<decimal> paid = new List<decimal>();
                    List<decimal> pending = new List<decimal>();

                    while (dr.Read())
                    {
                        labels.Add(dr["AccountName"].ToString());
                        paid.Add(Convert.ToDecimal(dr["TotalPaidAmount"]));
                        pending.Add(Convert.ToDecimal(dr["TotalPendingAmount"]));
                    }

                    AccountChartDataJson = new JavaScriptSerializer().Serialize(new
                    {
                        labels,
                        paid,
                        pending
                    });
                }
            }
        }
    }

    // ================= INVOICE STATUS =================
    private void LoadInvoiceStatusChartData()
    {
        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        string query = @"
        SELECT
            CASE i.StatusCode
                WHEN 0 THEN 'Draft'
                WHEN 1 THEN 'Created'
                WHEN 2 THEN 'Pending'
                WHEN 3 THEN 'Paid'
                WHEN 4 THEN 'Cancelled'
            END AS InvoiceStatus,

            SUM(ISNULL(p.PaymentAmount,0)) AS TotalPaidAmount,

            SUM(ISNULL(i.TotalAmount,0)) - SUM(ISNULL(p.PaymentAmount,0)) AS TotalPendingAmount

        FROM dbo.Invoices i
        LEFT JOIN dbo.Payments p 
            ON i.InvoiceId = p.InvoiceId
            AND p.OrganizationId = @OrganizationId

        WHERE i.OrganizationId = @OrganizationId

        GROUP BY i.StatusCode
        ORDER BY i.StatusCode";

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@OrganizationId", Guid.Parse(organizationId));

            con.Open();
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                List<string> labels = new List<string>();
                List<decimal> paid = new List<decimal>();
                List<decimal> pending = new List<decimal>();

                while (dr.Read())
                {
                    labels.Add(dr["InvoiceStatus"].ToString());
                    paid.Add(dr["TotalPaidAmount"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["TotalPaidAmount"]));
                    pending.Add(dr["TotalPendingAmount"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["TotalPendingAmount"]));
                }

                InvoiceStatusChartDataJson = new JavaScriptSerializer().Serialize(new
                {
                    labels,
                    paid,
                    pending
                });
            }
        }
    }

    // ================= INVENTORY =================
    private void LoadInventoryChartData()
    {
        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            string query = @"
            SELECT 
                p.Name, 
                SUM(i.Quantity) AS TotalQuantity
            FROM PurchaseInventoryProduct i
            JOIN Products p ON i.ProductId = p.ProductId
            WHERE i.OrganizationId = @OrganizationId
            GROUP BY p.Name
            ORDER BY TotalQuantity DESC";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@OrganizationId", Guid.Parse(organizationId));

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    List<string> labels = new List<string>();
                    List<decimal> data = new List<decimal>();

                    while (dr.Read())
                    {
                        labels.Add(dr["Name"].ToString());
                        data.Add(dr["TotalQuantity"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["TotalQuantity"]));
                    }

                    InventoryChartDataJson = new JavaScriptSerializer().Serialize(new
                    {
                        labels,
                        data
                    });
                }
            }
        }
    }

    // ================= ACCOUNT LEDGER =================
    private void LoadAccountLedger()
    {
        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            string query = @"
           SELECT  
    a.AccountId, 
    a.Name, 

    ISNULL(i.TotalInvoiceAmount, 0) AS TotalInvoiceAmount,

    ISNULL(p.TotalPaidAmount, 0) AS TotalPaidAmount,

    ISNULL(i.TotalInvoiceAmount, 0) - ISNULL(p.TotalPaidAmount, 0) AS Balance,

    ISNULL(pa.TotalAdvanceAmount, 0) AS TotalAdvanceAmount

FROM dbo.Accounts a

-- ✅ Invoice total
LEFT JOIN (
    SELECT AccountId, SUM(TotalAmount) AS TotalInvoiceAmount
    FROM dbo.Invoices
    WHERE OrganizationId = @OrganizationId
    GROUP BY AccountId
) i ON i.AccountId = a.AccountId

-- ✅ Paid (JOIN via Invoice 🔥)
LEFT JOIN (
    SELECT i.AccountId, SUM(p.PaymentAmount) AS TotalPaidAmount
    FROM dbo.Payments p
    INNER JOIN dbo.Invoices i ON p.InvoiceId = i.InvoiceId
    WHERE p.OrganizationId = @OrganizationId
    GROUP BY i.AccountId
) p ON p.AccountId = a.AccountId

-- ✅ Advance
LEFT JOIN (
    SELECT AccountId, SUM(PaymentAmount) AS TotalAdvanceAmount
    FROM dbo.Payments
    WHERE InvoiceId IS NULL
      AND OrganizationId = @OrganizationId
    GROUP BY AccountId
) pa ON pa.AccountId = a.AccountId

WHERE a.OrganizationId = @OrganizationId

ORDER BY a.Name";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@OrganizationId", Guid.Parse(organizationId));

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvAccountLedger.DataSource = dt;
                    gvAccountLedger.DataBind();
                }
            }
        }
    }
}