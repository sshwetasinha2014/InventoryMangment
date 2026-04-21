using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class InvoiceHeader : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string InvoiceId = "";
    string userName = "", organizationId = "", systemUserId = "";
    Main objmain = new Main();
    Common objcom = new Common();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDropdowns();
          
            if (Request.QueryString["InvoiceId"] != null)
            {
                LoadInvoice(Guid.Parse(Request.QueryString["InvoiceId"]));
                btnSubmit.Visible = false;
                btnUpdate.Visible = true;
                btnDelete.Visible = true;
            }
            else
            {
                btnSubmit.Visible = true;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
            }
        }
    }

    // ================= BIND SALES ORDERS =================
   
    private void BindDropdowns()
    {

        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dsContact = objmain.GetAllContacts(organizationId);
            objcom.Bind_Contact_DropDownList(dsContact, ref ddlCustomerId);
            dsContact.Clear();
        }

        DataSet dsorder = objmain.GetAllOrders();
        objcom.Bind_Order_DropDownList(dsorder, ref ddlSalesOrderId);
        

    }

    // ================= BIND CUSTOMERS =================


    // ================= LOAD INVOICE =================
    void LoadInvoice(Guid invoiceId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand(
            "SELECT * FROM Invoices WHERE InvoiceId=@InvoiceId", con))
        {
            cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtInvoiceNumber.Text = dr["InvoiceNumber"].ToString();
                txtName.Text = dr["Name"].ToString();
                ddlStatusCode.SelectedValue = dr["StatusCode"].ToString();
                ddlPriorityCode.SelectedValue = dr["PriorityCode"].ToString();
                txtTotalAmount.Text = dr["TotalAmount"].ToString();
                txtDiscountAmount.Text = dr["DiscountAmount"].ToString();
                txtFreightAmount.Text = dr["FreightAmount"].ToString();
                txtDescription.Text = dr["Description"].ToString();
                txtBillToLine1.Text = dr["BillTo_Line1"].ToString();
                txtBillToLine2.Text = dr["BillTo_Line2"].ToString(); 
                txtBillToLine2.Text = dr["BillTo_City"].ToString();
                txtBillToStateOrProvince.Text = dr["BillTo_StateOrProvince"].ToString();
                txtBillToCountry.Text = dr["BillTo_Country"].ToString();
            }
        }
    }

    // ================= SAVE (CREATE INVOICE FROM ORDER) =================
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            Guid orderId = Guid.Parse(ddlSalesOrderId.SelectedValue);
            Guid createdBy = Guid.NewGuid(); // ideally logged-in user id

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("CreateInvoiceFromOrder", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OrderId", orderId);
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);

                SqlParameter outParam =
                    new SqlParameter("@InvoiceIdOut", SqlDbType.UniqueIdentifier);
                outParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outParam);

                con.Open();
                cmd.ExecuteNonQuery();

                Guid newInvoiceId = (Guid)outParam.Value;

                ScriptManager.RegisterStartupScript(
                    this, GetType(), "alert",
                    "alert('Invoice created successfully');" +
                    "window.location='InvoiceHeader.aspx?InvoiceId=" + newInvoiceId + "';", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this, GetType(), "alert",
                "alert('Error : " + ex.Message.Replace("'", "") + "');", true);
        }
    }

    // ================= UPDATE INVOICE =================
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        Guid invoiceId = Guid.Parse(Request.QueryString["InvoiceId"]);

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand(
            @"UPDATE Invoices SET
                Name=@Name,
                StatusCode=@StatusCode,
                PriorityCode=@PriorityCode,
                DiscountAmount=@DiscountAmount,
                FreightAmount=@FreightAmount,
                Description=@Description,
                ModifiedOn=GETDATE()
              WHERE InvoiceId=@InvoiceId", con))
        {
            cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@StatusCode", ddlStatusCode.SelectedValue);
            cmd.Parameters.AddWithValue("@PriorityCode", ddlPriorityCode.SelectedValue);
            cmd.Parameters.AddWithValue("@DiscountAmount", txtDiscountAmount.Text);
            cmd.Parameters.AddWithValue("@FreightAmount", txtFreightAmount.Text);
            cmd.Parameters.AddWithValue("@Description", txtDescription.Text);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        ScriptManager.RegisterStartupScript(
            this, GetType(), "alert",
            "alert('Invoice updated successfully');", true);
    }

    // ================= DELETE INVOICE =================
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        Guid invoiceId = Guid.Parse(Request.QueryString["InvoiceId"]);

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand(
            "DELETE FROM Invoices WHERE InvoiceId=@InvoiceId", con))
        {
            cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        ScriptManager.RegisterStartupScript(
            this, GetType(), "alert",
            "alert('Invoice deleted');window.location='InvoiceList.aspx';", true);
    }
}
