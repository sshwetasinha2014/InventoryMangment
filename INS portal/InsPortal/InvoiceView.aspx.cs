using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;

public partial class InvoiceView : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string invoiceId = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["ManageSession"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        if (Request.QueryString["InvoiceId"] != null)
        {
            invoiceId = Request.QueryString["InvoiceId"];
            if (!Page.IsPostBack)
            {
                LoadInvoiceHeader(invoiceId);
                LoadInvoiceLines(invoiceId);
            }
        }
        else
        {
            Response.Redirect("InvoiceView.aspx", false);
        }
    }

    private void LoadInvoiceHeader(string invId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("InvoicesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");

                Guid g;
                if (Guid.TryParse(invId, out g))
                    cmd.Parameters.AddWithValue("@InvoiceId", g);
                else
                    cmd.Parameters.AddWithValue("@InvoiceId", DBNull.Value);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        txtInvoiceNumber.Text = rdr["InvoiceNumber"] != DBNull.Value ? rdr["InvoiceNumber"].ToString() : "";
                        txtInvoiceName.Text = rdr["Name"] != DBNull.Value ? rdr["Name"].ToString() : "";
                        txtTotalAmount.Text = rdr["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalAmount"]).ToString("0.00") : "0.00";
                        txtTotalTax.Text = rdr["TotalTax"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalTax"]).ToString("0.00") : "0.00";
                        txtCreatedOn.Text = rdr["CreatedOn"] != DBNull.Value ? Convert.ToDateTime(rdr["CreatedOn"]).ToString("yyyy-MM-dd HH:mm") : "";
                        //txtCustomer.Text = rdr["CustomerId"] != DBNull.Value ? rdr["CustomerId"].ToString() : "";
                        txtAccount.Text = rdr["AccountName"] != DBNull.Value ? rdr["AccountName"].ToString() : "";

                        // BillTo combined fields
                        txtBillToName.Text = rdr["BillTo_Name"] != DBNull.Value ? rdr["BillTo_Name"].ToString() : "";
                        txtBillToLine1.Text = rdr["BillTo_Line1"] != DBNull.Value ? rdr["BillTo_Line1"].ToString() : "";
                        string billCity = rdr["BillTo_City"] != DBNull.Value ? rdr["BillTo_City"].ToString() : "";
                        string billState = rdr["BillTo_StateOrProvince"] != DBNull.Value ? rdr["BillTo_StateOrProvince"].ToString() : "";
                        string billCountry = rdr["BillTo_Country"] != DBNull.Value ? rdr["BillTo_Country"].ToString() : "";
                        string billPostal = rdr["BillTo_PostalCode"] != DBNull.Value ? rdr["BillTo_PostalCode"].ToString() : "";
                        txtBillToCityState.Text = (string.IsNullOrEmpty(billCity) ? "" : billCity) + (string.IsNullOrEmpty(billState) ? "" : (", " + billState));
                        txtBillToCountryPostal.Text = (string.IsNullOrEmpty(billCountry) ? "" : billCountry) + (string.IsNullOrEmpty(billPostal) ? "" : (" - " + billPostal));
                        txtBillToTelephone.Text = rdr["BillTo_Telephone"] != DBNull.Value ? rdr["BillTo_Telephone"].ToString() : "";

                        // ShipTo combined fields
                        txtShipToName.Text = rdr["ShipTo_Name"] != DBNull.Value ? rdr["ShipTo_Name"].ToString() : "";
                        txtShipToLine1.Text = rdr["ShipTo_Line1"] != DBNull.Value ? rdr["ShipTo_Line1"].ToString() : "";
                        string shipCity = rdr["ShipTo_City"] != DBNull.Value ? rdr["ShipTo_City"].ToString() : "";
                        string shipState = rdr["ShipTo_StateOrProvince"] != DBNull.Value ? rdr["ShipTo_StateOrProvince"].ToString() : "";
                        string shipCountry = rdr["ShipTo_Country"] != DBNull.Value ? rdr["ShipTo_Country"].ToString() : "";
                        string shipPostal = rdr["ShipTo_PostalCode"] != DBNull.Value ? rdr["ShipTo_PostalCode"].ToString() : "";
                        txtShipToCityState.Text = (string.IsNullOrEmpty(shipCity) ? "" : shipCity) + (string.IsNullOrEmpty(shipState) ? "" : (", " + shipState));
                        txtShipToCountryPostal.Text = (string.IsNullOrEmpty(shipCountry) ? "" : shipCountry) + (string.IsNullOrEmpty(shipPostal) ? "" : (" - " + shipPostal));
                        txtShipToTelephone.Text = rdr["ShipTo_Telephone"] != DBNull.Value ? rdr["ShipTo_Telephone"].ToString() : "";
                    }
                }
            }
        }
    }

    private void LoadInvoiceLines(string invId)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("InvoiceLinesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");

                Guid g;
                if (Guid.TryParse(invId, out g))
                    cmd.Parameters.AddWithValue("@InvoiceId", g);
                else
                    cmd.Parameters.AddWithValue("@InvoiceId", DBNull.Value);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        // Render rows into tbody
        StringBuilder sb = new StringBuilder();
        decimal grandTotal = 0M;
        int rowNum = 1;
        foreach (DataRow r in dt.Rows)
        {
            string prodDesc = r["ProductDescription"] != DBNull.Value ? r["ProductDescription"].ToString() : "";
            decimal qty = r["Quantity"] != DBNull.Value ? Convert.ToDecimal(r["Quantity"]) : 0M;
            decimal price = r["PricePerUnit"] != DBNull.Value ? Convert.ToDecimal(r["PricePerUnit"]) : 0M;
            decimal discount = r["ManualDiscountAmount"] != DBNull.Value ? Convert.ToDecimal(r["ManualDiscountAmount"]) : 0M;
            decimal tax = r["Tax"] != DBNull.Value ? Convert.ToDecimal(r["Tax"]) : 0M;
            decimal extended = r["ExtendedAmount"] != DBNull.Value ? Convert.ToDecimal(r["ExtendedAmount"]) : (qty * price - discount + tax);

            sb.Append("<tr>");
            sb.Append("<td>" + rowNum.ToString() + "</td>");
            sb.Append("<td>" + HttpUtility.HtmlEncode(prodDesc) + "</td>");
            sb.Append("<td>" + qty.ToString("0.00") + "</td>");
            sb.Append("<td>" + price.ToString("0.00") + "</td>");
            sb.Append("<td>" + discount.ToString("0.00") + "</td>");
            sb.Append("<td>" + tax.ToString("0.00") + "</td>");
            sb.Append("<td>" + extended.ToString("0.00") + "</td>");
            sb.Append("</tr>");

            grandTotal += extended;
            rowNum++;
        }

        tblInvoiceBody.InnerHtml = sb.ToString();
        lblGrandTotal.Text = grandTotal.ToString("0.00");
    }

    // Build HTML for PDF conversion (simple inline CSS for consistent rendering)
    private string BuildInvoiceHtml2(string invId)
    {
        // We'll rebuild the invoice HTML from server controls and table rows
        StringBuilder html = new StringBuilder();

        html.Append("<html><head><meta charset='utf-8'/>");
        html.Append("<style>");
        html.Append("body{font-family: Arial, Helvetica, sans-serif; font-size:12px; }");
        html.Append(".header{margin-bottom:10px;} .section{margin-bottom:12px;} ");
        html.Append("table{width:100%;border-collapse:collapse;} table th, table td{padding:6px;border:1px solid #ddd;} ");
        html.Append("</style></head><body>");

        html.Append("<div class='header'><h2>INVOICE</h2></div>");

        // Header info
        html.Append("<div class='section'>");
        html.Append("<table class='no-border' style='border:none;'>");
        html.Append("<tr><td style='border:none;width:33%;'><strong>Invoice No:</strong> " + HttpUtility.HtmlEncode(txtInvoiceNumber.Text) + "</td>");
        html.Append("<td style='border:none;width:33%;'><strong>Invoice Name:</strong> " + HttpUtility.HtmlEncode(txtInvoiceName.Text) + "</td>");
        html.Append("<td style='border:none;width:33%;'><strong>Account:</strong> " + HttpUtility.HtmlEncode(txtAccount.Text) + "</td></tr>");

        html.Append("<tr><td style='border:none;'><strong>Created On:</strong> " + HttpUtility.HtmlEncode(txtCreatedOn.Text) + "</td>");
        html.Append("<td style='border:none;'><strong>Total Amount:</strong> " + HttpUtility.HtmlEncode(txtTotalAmount.Text) + "</td>");
        html.Append("<td style='border:none;'><strong>Total Tax:</strong> " + HttpUtility.HtmlEncode(txtTotalTax.Text) + "</td></tr>");
        html.Append("</table>");
        html.Append("</div>");

        // Bill/Ship side-by-side
        html.Append("<div class='section'><table style='border:none;'><tr>");
        // Bill To
        html.Append("<td style='border:none;width:50%;vertical-align:top;'><strong>BILL TO</strong><br/>");
        html.Append(HttpUtility.HtmlEncode(txtBillToName.Text) + "<br/>");
        html.Append(HttpUtility.HtmlEncode(txtBillToLine1.Text) + "<br/>");
        html.Append(HttpUtility.HtmlEncode(txtBillToCityState.Text) + "<br/>");
        html.Append(HttpUtility.HtmlEncode(txtBillToCountryPostal.Text) + "<br/>");
        html.Append(HttpUtility.HtmlEncode(txtBillToTelephone.Text) + "<br/>");
        html.Append("</td>");
        // Ship To
        html.Append("<td style='border:none;width:50%;vertical-align:top;'><strong>SHIP TO</strong><br/>");
        html.Append(HttpUtility.HtmlEncode(txtShipToName.Text) + "<br/>");
        html.Append(HttpUtility.HtmlEncode(txtShipToLine1.Text) + "<br/>");
        html.Append(HttpUtility.HtmlEncode(txtShipToCityState.Text) + "<br/>");
        html.Append(HttpUtility.HtmlEncode(txtShipToCountryPostal.Text) + "<br/>");
        html.Append(HttpUtility.HtmlEncode(txtShipToTelephone.Text) + "<br/>");
        html.Append("</td>");

        html.Append("</tr></table></div>");

        // Lines table header
        html.Append("<div class='section'><table><thead><tr>");
        html.Append("<th style='width:5%;'>#</th>");
        html.Append("<th style='width:45%;'>Product</th>");
        html.Append("<th style='width:10%;'>Qty</th>");
        html.Append("<th style='width:10%;'>Unit Price</th>");
        html.Append("<th style='width:10%;'>Discount</th>");
        html.Append("<th style='width:10%;'>Tax</th>");
        html.Append("<th style='width:10%;'>Total</th>");
        html.Append("</tr></thead><tbody>");

        // Use the already populated tbody (tblInvoiceBody.InnerHtml) OR re-query invoice lines for reliable PDF
        // We'll re-query to be safe and ensure consistent PDF contents:
        DataTable dt = GetInvoiceLinesTable(invId);
        decimal grandTotal = 0M;
        int idx = 1;
        foreach (DataRow r in dt.Rows)
        {
            string prodDesc = (r["ProductDescription"] != DBNull.Value) ? r["ProductDescription"].ToString() : "";
            decimal qty = (r["Quantity"] != DBNull.Value) ? Convert.ToDecimal(r["Quantity"]) : 0M;
            decimal price = (r["PricePerUnit"] != DBNull.Value) ? Convert.ToDecimal(r["PricePerUnit"]) : 0M;
            decimal discount = (r["ManualDiscountAmount"] != DBNull.Value) ? Convert.ToDecimal(r["ManualDiscountAmount"]) : 0M;
            decimal tax = (r["Tax"] != DBNull.Value) ? Convert.ToDecimal(r["Tax"]) : 0M;
            decimal extended = (r["ExtendedAmount"] != DBNull.Value) ? Convert.ToDecimal(r["ExtendedAmount"]) : (qty * price - discount + tax);

            html.Append("<tr>");
            html.Append("<td>" + idx.ToString() + "</td>");
            html.Append("<td>" + HttpUtility.HtmlEncode(prodDesc) + "</td>");
            html.Append("<td>" + qty.ToString("0.00") + "</td>");
            html.Append("<td>" + price.ToString("0.00") + "</td>");
            html.Append("<td>" + discount.ToString("0.00") + "</td>");
            html.Append("<td>" + tax.ToString("0.00") + "</td>");
            html.Append("<td>" + extended.ToString("0.00") + "</td>");
            html.Append("</tr>");

            grandTotal += extended;
            idx++;
        }

        html.Append("</tbody></table></div>");

        // Grand total
        html.Append("<div class='section' style='text-align:right;'><strong>Grand Total: " + grandTotal.ToString("0.00") + "</strong></div>");

        html.Append("</body></html>");
        return html.ToString();
    }
    private string BuildInvoiceHtml(string invId)
    {
        DataTable dtCompany = GetCompanyDetails(invId);
        if (dtCompany.Rows.Count == 0) return "Data Not Found";

        DataRow row = dtCompany.Rows[0];
        StringBuilder html = new StringBuilder();
        html.Append("<html><head><meta charset='utf-8'/>");
        html.Append("<style>");
        html.Append("body{font-family: 'Segoe UI', Arial, sans-serif; font-size:11px; color:#333; margin:20px; padding:0;}");
        html.Append(".main-table { width: 100%; border: 1px solid #000; border-collapse: collapse; table-layout: fixed; }");
        html.Append("td, th { border: 1px solid #000; padding: 10px; vertical-align: top; }");
        html.Append(".text-center { text-align: center; }");
        html.Append(".text-right { text-align: right; }");
        html.Append(".bold { font-weight: bold; }");

        // Yahan margin-bottom ko 5px se badha kar 15px kar diya hai
        html.Append(".company-name { font-size: 14px; margin-bottom: 15px; color: #000; display: block; }");

        html.Append(".invoice-title { font-size: 16px; border-bottom: 1px solid #000; padding: 10px; background-color: #f9f9f9; }");
        html.Append("</style></head><body>");

        html.Append("<table class='main-table'>");

        // ===== HEADER SECTION =====
        html.Append("<tr>");

        // LEFT - COMPANY DETAILS
        html.Append("<td colspan='3' style='width:55%; padding:15px; line-height:1.6;'>");

        // Account name ke baad extra space ke liye yahan margin-bottom property apply hogi
        html.Append("<div class='bold company-name'>" + HttpUtility.HtmlEncode(txtAccount.Text) + "</div>");
        html.Append("<br/>");
        // Address lines ke beech thoda margin taaki saaf dikhe
        html.Append("<div style='margin-bottom: 2px;'>" + row["FullAddress"] + "</div>");
        

        html.Append("<div style='margin-top: 15px; border-top: 1px dashed #ccc; padding-top: 10px;'>");
        html.Append("<b>PHONE :</b>" + row["MobilePhone"] + "<br/>");
        html.Append("<b>Email :</b>" + row["EMailId"] + "<br/>");
        html.Append("<b>Website :</b>" + row["WebSiteURL"] + "<br/>");
        html.Append("<b>CIN :</b> <br/>");
        html.Append("<b>GSTIN :</b> ");
        html.Append("</div>");
        html.Append("</td>");

        // RIGHT - INVOICE DETAILS
        html.Append("<td colspan='2' style='width:45%; padding:0;'>");
        html.Append("<div class='invoice-title bold'>");
        html.Append("TAX INVOICE <span style='float:right; font-size:10px; font-weight:normal;'>(ASSESSEE COPY)</span>");
        html.Append("</div>");

        html.Append("<div style='padding:15px; line-height:1.8;'>");
        html.Append("<table style='width:100%; border:none;'>");
        html.Append("<tr><td style='border:none; padding:2px;'><b>INVOICE NO</b></td><td style='border:none; padding:2px;'>: " + HttpUtility.HtmlEncode(txtInvoiceNumber.Text) + "</td></tr>");
        html.Append("<tr><td style='border:none; padding:2px;'><b>DATE</b></td><td style='border:none; padding:2px;'>: " + HttpUtility.HtmlEncode(txtCreatedOn.Text) + "</td></tr>");
        html.Append("<tr><td style='border:none; padding:2px;'><b>PAGE NO</b></td><td style='border:none; padding:2px;'>: 1</td></tr>");
        html.Append("</table>");

        html.Append("<div style='margin-top: 10px; padding-top: 10px; border-top: 1px solid #eee;'>");
        html.Append("<b>CUSTOMER PO :</b> XXXXXXXX<br/>");
        html.Append("<b>SALES ORDER NO :</b> XXXXXXXX<br/>");
        html.Append("<b>PLACE OF SUPPLY :</b> Gujarat (24)<br/>");
        html.Append("<b>Reverse Charge :</b> NO");
        html.Append("</div>");
        html.Append("</div>");
        html.Append("</td>");

        html.Append("</tr>");

        // ===== BILL / SHIP =====
        html.Append("<tr>");
        html.Append("<td colspan='3' style='padding:12px;'>");
        html.Append("<div class='bold' style='margin-bottom:5px; text-decoration:underline;'>BILL TO</div>");
        html.Append("<div class='bold'>" + HttpUtility.HtmlEncode(txtBillToName.Text) + "</div>");
        html.Append("<div>" + row["FullBillToAddress"] + "</div>");
        html.Append("</td>");

        html.Append("<td colspan='2' style='padding:12px;'>");
        html.Append("<div class='bold' style='margin-bottom:5px; text-decoration:underline;'>SHIP TO</div>");
        html.Append("<div class='bold'>" + HttpUtility.HtmlEncode(txtShipToName.Text) + "</div>");
        html.Append("<div>" + row["FullShipToAddress"] + "</div>");
        html.Append("</td>");
        html.Append("</tr>");

        // ===== ITEMS SECTION =====
        html.Append("<tr style='background:#f9f9f9;'>");
        html.Append("<th style='width:40px;'>Sl.</th>");
        html.Append("<th>Description</th>");
        html.Append("<th style='width:60px;'>Qty</th>");
        html.Append("<th style='width:80px;'>Rate</th>");
        html.Append("<th style='width:100px;'>Amount</th>");
        html.Append("</tr>");

        DataTable dtLines = GetInvoiceLinesTable(invId);
        int slNo = 1;
        decimal subTotal = 0;

        foreach (DataRow r in dtLines.Rows)
        {
            decimal qty = Convert.ToDecimal(r["Quantity"]);
            decimal rate = Convert.ToDecimal(r["PricePerUnit"]);
            decimal amt = qty * rate;
            subTotal += amt;

            html.Append("<tr>");
            html.Append("<td class='text-center'>" + slNo++ + "</td>");
            html.Append("<td>" + HttpUtility.HtmlEncode(r["ProductDescription"].ToString()) + "</td>");
            html.Append("<td class='text-center'>" + qty.ToString("0.00") + "</td>");
            html.Append("<td class='text-right'>" + rate.ToString("0.00") + "</td>");
            html.Append("<td class='text-right'>" + amt.ToString("0.00") + "</td>");
            html.Append("</tr>");
        }

        // ===== TOTAL & BANK DETAILS =====
        decimal igst = subTotal * 0.18M;
        decimal grandTotal = subTotal + igst;

        html.Append("<tr><td colspan='4' class='text-right bold' style='padding:8px;'>Sub Total</td><td class='text-right' style='padding:8px;'>" + subTotal.ToString("n2") + "</td></tr>");
        html.Append("<tr><td colspan='4' class='text-right bold' style='padding:8px;'>IGST (18%)</td><td class='text-right' style='padding:8px;'>" + igst.ToString("n2") + "</td></tr>");
        html.Append("<tr><td colspan='4' class='text-right bold' style='padding:8px; font-size:12px;'>Grand Total</td><td class='text-right bold' style='padding:8px; font-size:12px;'>₹" + grandTotal.ToString("n2") + "</td></tr>");

        html.Append("<tr><td colspan='5' style='padding:15px; background-color:#fcfcfc;'>");
        html.Append("<div class='bold' style='color:#555; margin-bottom:5px;'>BANK DETAILS</div>");
        html.Append("<div><b>Bank:</b> Axis Bank | <b>A/C No:</b> 924030012750166 | <b>IFSC:</b> UTIB0003981</div>");
        html.Append("</td></tr>");

        html.Append("</table></body></html>");

        return html.ToString();
    }

    private DataTable GetCompanyDetails(string invId)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("InvoiceLinesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GetCompanyDetail");

                Guid g;
                if (Guid.TryParse(invId, out g))
                    cmd.Parameters.AddWithValue("@InvoiceId", g);
                else
                    cmd.Parameters.AddWithValue("@InvoiceId", DBNull.Value);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        return dt;
    }

    // ================= MAIN METHOD =================
    private string BuildInvoiceHtml1(string invId)
    {
        StringBuilder html = new StringBuilder();

        html.Append(@"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8' />
<style>
    body { font-family: 'Arial', sans-serif; font-size: 10px; margin: 0; padding: 10px; color: #000; }
    .wrapper { border: 1px solid #000; width: 100%; }
    table { width: 100%; border-collapse: collapse; table-layout: fixed; }
    td, th { border: 1px solid #000; padding: 4px; vertical-align: top; }
    
    /* Reset borders for specific layouts */
    .no-border td { border: none !important; padding: 1px 4px; }
    .border-top-only { border-top: 1px solid #000; border-left: none; border-right: none; border-bottom: none; }
    
    .text-center { text-align: center; }
    .text-right { text-align: right; }
    .bold { font-weight: bold; }
    
    /* MPAEL Specific Header */
    .company-name { font-size: 17px; color: #1a5a96; margin: 0; }
    .header-box { border: none; border-bottom: 1px solid #000; }
    
    /* Item Table min-height simulation */
    .item-row { height: 20px; }
    .empty-space { height: 150px; border-bottom: 1px solid #000; }
</style>
</head>
<body>

<div class='wrapper'>
    <table class='header-box'>
        <tr>
            <td style='width: 25%; border: none;'>
                <div style='font-size: 9px;' class='bold'>SINCE 2015</div>
                <img src='" + ResolveUrl("~/Uploads/logo.png") + @"' style='height: 40px; margin-top:5px;' />
            </td>
            <td style='width: 50%; text-align: center; border: none;'>
                <h1 class='company-name bold'>MANAS POLYMERS AND ENERGIES LIMITED</h1>
                <div class='bold' style='font-size: 10px;'>PLOT NO 3, BARGHATA INDUSTRIAL AREA, JHANSI ROAD, GWALIOR</div>
                <div style='font-size: 9px;'>GSTIN/UIN: 23AARCM6996K1ZJ | CIN: U22203MP2024PLC069462</div>
                <div style='font-size: 9px;'>E-Mail: admin@manaspolymers.com | State: Madhya Pradesh (23)</div>
            </td>
            <td style='width: 25%; text-align: right; border: none;'>
                <div class='bold' style='font-size: 14px;'>INVOICE</div>
                <img src='" + ResolveUrl("~/Uploads/ProfilePhotos/qr.jpg") + @"' style='width: 60px; margin-top: 10px;' />
            </td>
        </tr>
    </table>

    <table style='border-top: 1px solid #000;'>
        <tr>
            <td style='width: 50%; padding: 0;'>
                <table class='no-border'>
                    <tr><td style='width: 40%;' class='bold'>Transport</td><td>:</td></tr>
                    <tr><td class='bold'>LR No.</td><td>:</td></tr>
                    <tr><td class='bold'>Vehicle No.</td><td class='bold'>: UP80CT3530</td></tr>
                    <tr><td class='bold'>Place of Supply</td><td class='bold'>: Uttar Pradesh</td></tr>
                    <tr><td class='bold'>Driver Name & No</td><td>:</td></tr>
                </table>
            </td>
            <td style='width: 50%; padding: 0;'>
                <table class='no-border'>
                    <tr><td style='width: 45%;' class='bold'>Invoice No</td><td class='bold'>: MPOLY/25-26/1501</td></tr>
                    <tr><td class='bold'>eWay Bill No.</td><td class='bold'>: 641964173517 (3-Sep-25)</td></tr>
                    <tr><td class='bold'>Date</td><td class='bold'>: 3-Sep-2025</td></tr>
                    <tr><td class='bold'>Order No / Terms</td><td>:</td></tr>
                </table>
            </td>
        </tr>
    </table>

    <div style='border-top: 1px solid #000; border-bottom: 1px solid #000; padding: 4px; font-size: 9px;'>
        <span class='bold'>IRN No:</span> f2a4a1de57e21eb8c601b768da730bcf1763bf3622415cf79133352b298a6657<br/>
        <span class='bold'>Ack No:</span> 162521862374300 &nbsp;&nbsp;&nbsp; <span class='bold'>Ack Date:</span> 3-Sep-25
    </div>

    <table>
        <tr class='bold'><td style='width: 50%;'>Billed To</td><td style='width: 50%;'>Shipped To</td></tr>
        <tr>
            <td>
                <div class='bold'>Maa Durga Mineral Water Plant Shahjahanpur</div>
                <div>Guladiya, Shahjahanpur</div>
                <div>GSTIN: 09GBBPS7760H1Z3 | Mob: 9984450208</div>
            </td>
            <td>
                <div class='bold'>Maa Durga Mineral Water Plant Shahjahanpur</div>
                <div>Guladiya, Shahjahanpur</div>
                <div>GSTIN: 09GBBPS7760H1Z3</div>
            </td>
        </tr>
    </table>

    <table style='border-top: 1px solid #000;'>
        <tr class='text-center bold'>
            <th style='width: 5%;'>S No.</th>
            <th style='width: 35%;'>Description of Goods</th>
            <th style='width: 10%;'>HSN/SAC</th>
            <th style='width: 15%;'>Quantity</th>
            <th style='width: 10%;'>Rate (Incl Tax)</th>
            <th style='width: 10%;'>Rate Per</th>
            <th style='width: 15%;'>Total Amount</th>
        </tr>
        <tr class='item-row'>
            <td class='text-center'>1</td>
            <td><span class='bold'>TST 18.7 N</span><br/>(160 BAG)</td>
            <td class='text-center'>39233090</td>
            <td class='text-right'>4,000.00 KG</td>
            <td class='text-right'>132.16</td>
            <td class='text-center'>112.00 KG</td>
            <td class='text-right bold'>4,48,000.00</td>
        </tr>
        </table>
    <div class='empty-space'></div>

    <table style='border-top: none;'>
        <tr>
            <td rowspan='4' style='width: 60%; vertical-align: bottom;'>
                <div class='bold'>Amount Chargeable (in words):</div>
                INR Six Lakh Thirty Seven Thousand Six Hundred Fifteen Only
            </td>
            <td class='text-right'>Taxable Value</td>
            <td class='text-right bold'>5,40,352.08</td>
        </tr>
        <tr><td class='text-right'>IGST Output (18%)</td><td class='text-right bold'>97,263.37</td></tr>
        <tr><td class='text-right'>Rounded Off</td><td class='text-right'>(-)0.45</td></tr>
        <tr><td class='text-right bold'>Total</td><td class='text-right bold' style='font-size: 11px;'>6,37,615.00</td></tr>
    </table>

    <table>
        <tr class='text-center bold'>
            <td>HSN/SAC</td><td>Taxable Value</td><td>IGST Rate</td><td>IGST Amount</td><td>Total Tax</td>
        </tr>
        <tr class='text-right'>
            <td class='text-center'>39233090</td><td>4,48,000.00</td><td class='text-center'>18%</td><td>80,640.00</td><td>80,640.00</td>
        </tr>
        <tr class='bold text-right'><td class='text-center'>Total</td><td>5,40,352.08</td><td></td><td>97,263.37</td><td>97,263.37</td>
        </tr>
    </table>

    <table>
        <tr>
            <td style='width: 60%;'>
                <div class='bold'>Company's Bank Details:</div>
                <div>Bank Name: Axis Bank CC-924030012750166</div>
                <div>A/c No.: 924030012750166</div>
                <div>Branch & IFS: ACHLESHWAR, GWALIOR & UTIB0003981</div>
            </td>
            <td class='text-center'>
                for <span class='bold'>MANAS POLYMERS AND ENERGIES LIMITED</span><br/><br/><br/>
                <span class='bold'>Authorised Signatory</span>
            </td>
        </tr>
    </table>
</div>

<div class='text-center' style='margin-top: 5px; font-size: 8px;'>
    SUBJECT TO GWALIOR JURISDICTION | E & O.E<br/>
    This is a Computer Generated Invoice, No Signature Required
</div>

</body>
</html>
");
        return html.ToString();
    }
    // ================= NUMBER TO WORDS =================
    private string NumberToWords(int number)
    {
        if (number == 0) return "Zero";
        if (number < 0) return "Minus " + NumberToWords(Math.Abs(number));

        string words = "";

        if ((number / 100000) > 0)
        {
            words += NumberToWords(number / 100000) + " Lakh ";
            number %= 100000;
        }

        if ((number / 1000) > 0)
        {
            words += NumberToWords(number / 1000) + " Thousand ";
            number %= 1000;
        }

        if ((number / 100) > 0)
        {
            words += NumberToWords(number / 100) + " Hundred ";
            number %= 100;
        }

        if (number > 0)
        {
            string[] units = { "", "One", "Two", "Three", "Four", "Five", "Six",
                               "Seven", "Eight", "Nine", "Ten", "Eleven",
                               "Twelve", "Thirteen", "Fourteen", "Fifteen",
                               "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
            string[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty",
                              "Sixty", "Seventy", "Eighty", "Ninety" };

            if (number < 20)
                words += units[number];
            else
                words += tens[number / 10] + " " + units[number % 10];
        }

        return words;
    }


    // Helper to get invoice lines as DataTable (same as used by page)
    private DataTable GetInvoiceLinesTable(string invId)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("InvoiceLinesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");

                Guid g;
                if (Guid.TryParse(invId, out g))
                    cmd.Parameters.AddWithValue("@InvoiceId", g);
                else
                    cmd.Parameters.AddWithValue("@InvoiceId", DBNull.Value);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        return dt;
    }

    protected void btnExportPdf_Click(object sender, EventArgs e)
    {
        try
        {
            string invId = Request.QueryString["InvoiceId"];
            if (string.IsNullOrEmpty(invId))
            {
                // nothing to export
                return;
            }

            string html = BuildInvoiceHtml(invId);

            // generate PDF bytes
            byte[] pdfBytes = CreatePdfFromHtml(html);

            if (pdfBytes != null && pdfBytes.Length > 0)
            {
                Response.Clear();
                Response.ContentType = "application/pdf";
                string fileName = "Invoice_" + (txtInvoiceNumber.Text.Trim() == "" ? DateTime.Now.ToString("yyyyMMddHHmmss") : txtInvoiceNumber.Text.Trim()) + ".pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
                Response.OutputStream.Write(pdfBytes, 0, pdfBytes.Length);
                Response.Flush();
                Response.End();
            }
        }

        catch (Exception ex)
        {
            // optionally log error and show message
            ClientScript.RegisterStartupScript(this.GetType(), "err", "alert('PDF export failed: " + ex.Message.Replace("'", "\\'") + "');", true);
        }
    }

    // Converts simple HTML to PDF using iTextSharp + XMLWorker
    private byte[] CreatePdfFromHtml(string html)
    {
        using (MemoryStream ms = new MemoryStream())
        {
            // A4, margins
            Document document = new Document(PageSize.A4, 36f, 36f, 36f, 36f);
            PdfWriter writer = PdfWriter.GetInstance(document, ms);
            document.Open();

            // Use XMLWorkerHelper to parse HTML
            using (StringReader sr = new StringReader(html))
            {
                XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
            }

            document.Close();
            return ms.ToArray();
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("InvoiceList.aspx", false);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["InvoiceId"] == null)
            {
                ScriptManager.RegisterStartupScript(
                    this, GetType(), "alert",
                    "alert('InvoiceId missing');", true);
                return;
            }

            Guid invoiceId = Guid.Parse(Request.QueryString["InvoiceId"]);



            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("InvoicesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // 🔥 IMPORTANT PART
                cmd.Parameters.AddWithValue("@Action", "STATUS");
                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            ScriptManager.RegisterStartupScript(
                this, GetType(), "alert",
                "alert('Invoice cancelled successfully');" +
                "window.location='InvoiceList.aspx';", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this, GetType(), "alert",
                "alert('Error : " + ex.Message.Replace("'", "") + "');", true);
        }
    }
}
