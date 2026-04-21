using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public partial class ViewPayments : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string InvoiceId = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["InvoiceId"] != null)
            {
                Guid invoiceId = new Guid(Request.QueryString["InvoiceId"]);
                LoadPayments(invoiceId);
            }
        }
    }

    private void LoadPayments(Guid invoiceId)
    {
        decimal grandTotal = 0;
        StringBuilder sb = new StringBuilder();
        int srNo = 1;

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("PaymentsManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_BY_INVOICE");
            cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);

            SqlParameter outParam = new SqlParameter("@PaymentIdOut", SqlDbType.UniqueIdentifier);
            outParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outParam);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                decimal totalInvoiceAmount = Convert.ToDecimal(dr["TotalAmount"]);
                decimal currentPayment = Convert.ToDecimal(dr["PaymentAmount"]);
                decimal totalReceivedTillNow = Convert.ToDecimal(dr["CumulativeReceived"]);
                decimal outstanding = totalInvoiceAmount - totalReceivedTillNow;

                grandTotal += currentPayment;

                sb.Append("<tr>");
                sb.Append("<td>" + srNo++ + "</td>");
                sb.Append("<td>" + dr["InvoiceNumber"] + "</td>");
                sb.Append("<td>" + Convert.ToDateTime(dr["PaymentDate"]).ToString("dd-MMM-yyyy") + "</td>");
                sb.Append("<td>" + dr["PaymentMode"] + "</td>");
                sb.Append("<td>" + dr["PaymentStatus"] + "</td>");
                sb.Append("<td>" + totalInvoiceAmount.ToString("0.00") + "</td>"); // Invoice Total
                sb.Append("<td>" + currentPayment.ToString("0.00") + "</td>");    
                sb.Append("<td>" + outstanding.ToString("0.00") + "</td>");      
                sb.Append("</tr>");
            }
        }

        tblInvoiceBody.InnerHtml = sb.ToString();
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("PaymentReceive.aspx");
    }
}
