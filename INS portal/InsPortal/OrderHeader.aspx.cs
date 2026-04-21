using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OrderHeader : System.Web.UI.Page
{
    static string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string orderId = "";
    string userName = "", organizationId = "", systemUserId = "";
    Main objmain = new Main();
    Common objcom = new Common();
    protected void Page_Load(object sender, EventArgs e)
    {
        // 🔐 Session check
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
            return;
        }

        if (!IsPostBack)
        {
           
            ClearFields();
            BindDropdowns();
            BindGridData();
            Page.Validate("a");

            txtOrderNumber.ReadOnly = true;
            txtOrderNumber.CssClass += " readonly";
        

            if (Request.QueryString["OrderId"] != null)
            {
                orderId = Request.QueryString["OrderId"];
                ViewState["OrderId"] = orderId;

                LoadOrder(orderId);
                GetOrderLinesJson(orderId);

                SetFormReadOnly();   // ✅ PERFECT PLACE
                divAddOrderItem.Visible = true;
                divBullingAddress.Visible = false;
                divShipiingAddressAndButtons.Visible = false;
                chkSameAsBilling.Visible = false;
             
                    foreach (BaseValidator validator in Page.Validators)
                    {
                        if (validator.ValidationGroup == "a")
                        {
                            validator.Enabled = false;
                        }
                    }
           
            }
            else
            {
                SetFieldsEditableByStatus(1);
                divAddOrderItem.Visible = false;
            }
        }
    }

    // ✅ Bind Orders Grid
    private void BindGridData()
    {
        //DataSet ds = objmain.GetAllOrders(); // This method should call OrdersManagement with @Action='SELECT'
        //objcom.bindgrid(ds, ref grdOrders);
    }

    // ✅ Bind Dropdowns (Customers, etc.)

    protected void ddlOrderType_SelectedIndexChanged(object sender, EventArgs e)
    {
        string selectedType = ddlOrderType.SelectedValue;

        if (selectedType != "0")
        {
            // OrganizationId aapke session se aa rahi hai
            DataSet dsAccount = objmain.getAllAccountsforOrder(organizationId, selectedType);
            objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccountId);
            dsAccount.Clear();
        }
        else
        {
            ddlAccountId.Items.Clear();
            ddlAccountId.Items.Add(new ListItem("--Select Account--", "0"));
        }
    }

    private void BindDropdowns()
    {
        //DataSet dsAccount = objmain.GetAllAccounts();
        //objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccountId);
        //dsAccount.Clear();

        if (!string.IsNullOrEmpty(organizationId))
        {
            ////DataSet dsAccount = objmain.getAllAccounts(organizationId);
            ////objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccountId);
            ////dsAccount.Clear();

            DataSet dsContact = objmain.GetAllContacts(organizationId);
            objcom.Bind_Contact_DropDownList(dsContact, ref ddlContactId);
            dsContact.Clear();

            DataSet dsProducts = objmain.getAllProductsfoFG(organizationId);
            objcom.Bind_Product_DropDownList(dsProducts, ref ddlProduct);
            dsProducts.Clear();
        }

        
    }

  

    // ✅ Insert Order
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            DateTime requestDate = Convert.ToDateTime(txtRequestDeliveryBy.Text);

            if (requestDate.Date < DateTime.Today)
            {
                ScriptManager.RegisterStartupScript(
       this,
       GetType(),
       "pastDateErr",
       "alert('Past delivery date is not allowed.');",
       true
   );
                return;
            }
            Guid newOrderId;
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("OrdersManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", "INSERT");
                    newOrderId = Guid.NewGuid();
                    cmd.Parameters.AddWithValue("@OrderId", newOrderId);
                    //cmd.Parameters.AddWithValue("@PriorityCode", ddlPriority.SelectedValue);
                    //cmd.Parameters.AddWithValue("@SubmitStatus", ddlSubmitStatus.SelectedValue);
                    cmd.Parameters.AddWithValue("@SubmitDate", DateTime.Now);
                    //cmd.Parameters.AddWithValue("@SubmitStatusDescription", txtSubmitStatusDesc.Text.Trim());
                    cmd.Parameters.AddWithValue("@OrderNumber", txtOrderNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", txtOrderName.Text.Trim());
                    cmd.Parameters.AddWithValue("@AccountId", ddlAccountId.SelectedValue);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    //cmd.Parameters.AddWithValue("@DiscountAmount", txtDiscountAmount.Text == "" ? 0 : Convert.ToDecimal(txtDiscountAmount.Text));
                    //cmd.Parameters.AddWithValue("@FreightAmount", txtFreightAmount.Text == "" ? 0 : Convert.ToDecimal(txtFreightAmount.Text));
                    //cmd.Parameters.AddWithValue("@TotalAmount", txtTotalAmount.Text == "" ? 0 : Convert.ToDecimal(txtTotalAmount.Text));
                    cmd.Parameters.AddWithValue("@ShippingMethodCode", ddlShippingMethod.SelectedValue);
                    cmd.Parameters.AddWithValue("@RequestDeliveryBy", txtRequestDeliveryBy.Text == "" ? (object)DBNull.Value : Convert.ToDateTime(txtRequestDeliveryBy.Text));
                    //cmd.Parameters.AddWithValue("@TotalTax", txtTotalTax.Text == "" ? 0 : Convert.ToDecimal(txtTotalTax.Text));

                    // Billing Information
                    //cmd.Parameters.AddWithValue("@BillTo_Name", txtBillToName.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_Line1", txtBillToLine1.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_Line2", txtBillToLine2.Text.Trim());
                    //cmd.Parameters.AddWithValue("@BillTo_Line3", txtBillToLine3.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_City", txtBillToCity.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_State", txtBillToState.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_Country", txtBillToCountry.Text.Trim());
                    //cmd.Parameters.AddWithValue("@BillTo_PostalCode", txtBillToPostal.Text.Trim());
                    //cmd.Parameters.AddWithValue("@BillTo_Telephone", txtBillToPhone.Text.Trim());
                    //cmd.Parameters.AddWithValue("@BillTo_ContactName", txtBillToContact.Text.Trim());
                    cmd.Parameters.AddWithValue("@chkSameAsBilling", chkSameAsBilling.Checked ? 1 : 0);

                    // Shipping Information
                    cmd.Parameters.AddWithValue("@ShipTo_Name", txtShipToName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ShipTo_Line1", txtShipToLine1.Text.Trim());
                    cmd.Parameters.AddWithValue("@ShipTo_Line2", txtShipToLine2.Text.Trim());

                    cmd.Parameters.AddWithValue("@ShipTo_City", txtShipToCity.Text.Trim());
                    cmd.Parameters.AddWithValue("@ShipTo_State", txtShipToState.Text.Trim());
                    cmd.Parameters.AddWithValue("@ShipTo_Country", txtShipToCountry.Text.Trim());
                    cmd.Parameters.AddWithValue("@ShipTo_PostalCode", txtShipToPostalCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@ShipTo_Telephone", txtShipToTelephone.Text.Trim());
                    cmd.Parameters.AddWithValue("@ShipTo_ContactName", txtShipToContactName.Text.Trim());

                    //cmd.Parameters.AddWithValue("@DiscountPercentage", txtDiscountPercent.Text == "" ? 0 : Convert.ToDecimal(txtDiscountPercent.Text));

                    cmd.Parameters.AddWithValue("@CustomerId", ddlContactId.SelectedValue);
                    //cmd.Parameters.AddWithValue("@IsPriceLocked", chkPriceLocked.Checked);
                    cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ModifiedBy", DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                    cmd.Parameters.AddWithValue("@ModifiedOn", DBNull.Value);
                    cmd.Parameters.AddWithValue("@StateCode", 1);
                    cmd.Parameters.AddWithValue("@StatusCode", 1);
                    cmd.Parameters.AddWithValue("@OwnerId", systemUserId.ToString());
                    cmd.Parameters.AddWithValue("@OrganizationId", organizationId.ToString());
                    //cmd.Parameters.AddWithValue("@ShipTo_Composite", txtShipToComposite.Text.Trim());
                    //cmd.Parameters.AddWithValue("@BillTo_Composite", txtBillToComposite.Text.Trim());
                    cmd.Parameters.AddWithValue("@OrderType", ddlOrderType.SelectedValue);

                    con.Open();
                    //cmd.ExecuteNonQuery();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        newOrderId = Guid.Parse(result.ToString());
                }
            }

            //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Order inserted successfully!');", true);
            //Response.Redirect("OrderHeader.aspx?OrderId=" + newOrderId.ToString(), false);

            string script = @"alert('Order inserted successfully!');window.location='OrderHeader.aspx?OrderId=" + newOrderId + @"'";
            ClientScript.RegisterStartupScript(this.GetType(), "success", script, true);
            //ClearFields();
            //BindGridData();
            SetFormReadOnly();
        }
        catch (Exception ex)
        {
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
        }
    }
    private void SetFormReadOnly()
    {
        txtOrderNumber.ReadOnly = true;
        txtOrderName.ReadOnly = true;
        txtDescription.ReadOnly = true;
        txtRequestDeliveryBy.ReadOnly = true;

        ddlAccountId.Enabled = false;
        ddlShippingMethod.Enabled = false;
        ddlContactId.Enabled = false;
        ddlOrderType.Enabled = false;

        txtBillToLine1.ReadOnly = true;
        txtBillToLine2.ReadOnly = true;
        txtBillToCity.ReadOnly = true;
        txtBillToState.ReadOnly = true;
        txtBillToCountry.ReadOnly = true;
        txtBillToPostalCode.ReadOnly = true;
        txtBillToTelephone.ReadOnly = true;
        txtShipToContactName.ReadOnly = true;
        txtShipToName.ReadOnly = true;
        txtShipToLine1.ReadOnly = true;
        txtShipToLine2.ReadOnly = true;
        txtShipToCity.ReadOnly = true;
        txtShipToState.ReadOnly = true;
        txtShipToCountry.ReadOnly = true; // You can adjust if stored in DB
        txtShipToPostalCode.ReadOnly = true;
        txtShipToTelephone.ReadOnly = true;
        btnSubmit.Enabled = false;   // optional
    }

    // ✅ Update Order
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        Guid newOrderId;

        try
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("OrdersManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", "UPDATE");
                    cmd.Parameters.AddWithValue("@OrderId", ViewState["OrderId"]);
                    //cmd.Parameters.AddWithValue("@PriorityCode", ddlPriority.SelectedValue);
                    //cmd.Parameters.AddWithValue("@SubmitStatus", ddlSubmitStatus.SelectedValue);
                    cmd.Parameters.AddWithValue("@SubmitDate", DateTime.Now);
                    //cmd.Parameters.AddWithValue("@SubmitStatusDescription", txtSubmitStatusDesc.Text.Trim());
                    cmd.Parameters.AddWithValue("@OrderNumber", txtOrderNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", txtOrderName.Text.Trim());
                    cmd.Parameters.AddWithValue("@AccountId", ddlAccountId.SelectedValue);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    //cmd.Parameters.AddWithValue("@DiscountAmount", txtDiscountAmount.Text == "" ? 0 : Convert.ToDecimal(txtDiscountAmount.Text));
                    //cmd.Parameters.AddWithValue("@FreightAmount", txtFreightAmount.Text == "" ? 0 : Convert.ToDecimal(txtFreightAmount.Text));
                    cmd.Parameters.AddWithValue("@TotalAmount", txtTotalAmount.Text == "" ? 0 : Convert.ToDecimal(txtTotalAmount.Text));
                    cmd.Parameters.AddWithValue("@ShippingMethodCode", ddlShippingMethod.SelectedValue);
                    cmd.Parameters.AddWithValue("@RequestDeliveryBy", txtRequestDeliveryBy.Text == "" ? (object)DBNull.Value : Convert.ToDateTime(txtRequestDeliveryBy.Text));
                    //cmd.Parameters.AddWithValue("@TotalTax", txtTotalTax.Text == "" ? 0 : Convert.ToDecimal(txtTotalTax.Text));

                    // Billing & Shipping same as Insert
                    //cmd.Parameters.AddWithValue("@BillTo_Name", txtBillToName.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_Line1", txtBillToLine1.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_Line2", txtBillToLine2.Text.Trim());
                    //cmd.Parameters.AddWithValue("@BillTo_Line3", txtBillToLine3.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_City", txtBillToCity.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_State", txtBillToState.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_Country", txtBillToCountry.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_PostalCode", txtBillToPostalCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillTo_Telephone", txtBillToTelephone.Text.Trim());
                    //cmd.Parameters.AddWithValue("@BillTo_ContactName", txtBillToContact.Text.Trim());

                    //cmd.Parameters.AddWithValue("@ShipTo_Name", txtShipToName.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_Line1", txtShipToLine1.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_Line2", txtShipToLine2.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_Line3", txtShipToLine3.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_City", txtShipToCity.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_State", txtShipToState.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_Country", txtShipToCountry.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_PostalCode", txtShipToPostal.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_Telephone", txtShipToPhone.Text.Trim());
                    //cmd.Parameters.AddWithValue("@ShipTo_ContactName", txtShipToContact.Text.Trim());

                    //cmd.Parameters.AddWithValue("@DiscountPercentage", txtDiscountPercent.Text == "" ? 0 : Convert.ToDecimal(txtDiscountPercent.Text));
                    cmd.Parameters.AddWithValue("@CustomerId", ddlContactId.SelectedValue);
                    //cmd.Parameters.AddWithValue("@IsPriceLocked", chkPriceLocked.Checked);
                    //cmd.Parameters.AddWithValue("@ModifiedOn", DateTime.Now);
                    //cmd.Parameters.AddWithValue("@ModifiedBy", DBNull.Value);
                    //cmd.Parameters.AddWithValue("@StateCode", 1);
                    //cmd.Parameters.AddWithValue("@StatusCode", 1);
                    //cmd.Parameters.AddWithValue("@OwnerId", "C8ED80C1-93CE-4F44-861C-9BABBF81CEF7");
                    //cmd.Parameters.AddWithValue("@ShipTo_Composite", txtShipToComposite.Text.Trim());
                    //cmd.Parameters.AddWithValue("@BillTo_Composite", txtBillToComposite.Text.Trim());
                    cmd.Parameters.AddWithValue("@OrderType", ddlOrderType.SelectedValue);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Order updated successfully!');", true);
            ClearFields();
            BindGridData();
        }
        catch (Exception ex)
        {
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
        }
    }

    private void LoadOrder(string orderId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("OrdersManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                cmd.Parameters.AddWithValue("@OrderId", orderId);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        txtOrderNumber.Text = rdr["OrderNumber"].ToString();
                        txtOrderName.Text = rdr["Name"].ToString();
                        txtDescription.Text = rdr["Description"].ToString();
                        //ddlPriority.SelectedValue = rdr["PriorityCode"].ToString();
                        //ddlSubmitStatus.SelectedValue = rdr["SubmitStatus"].ToString();
                        ddlAccountId.SelectedValue = rdr["AccountId"].ToString();
                        ddlContactId.SelectedValue = rdr["CustomerId"].ToString();
                        //txtRequestDeliveryBy.Text = rdr["RequestDeliveryBy"].ToString();
                        txtRequestDeliveryBy.Text = rdr["RequestDeliveryBy"] == DBNull.Value ? "" : Convert.ToDateTime(rdr["RequestDeliveryBy"]).ToString("yyyy-MM-dd");
                        ddlOrderType.SelectedValue = rdr["OrderType"].ToString();



                        DataSet dsAccount = objmain.getAllAccountsforOrder(organizationId, ddlOrderType.SelectedValue);
                        objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccountId);
                        string accId = rdr["AccountId"].ToString();

                        if (ddlAccountId.Items.FindByValue(accId) != null)
                        {
                            ddlAccountId.SelectedValue = accId;
                        }
                        txtTotalAmount.Text = rdr["TotalAmount"].ToString();
                        ddlShippingMethod.SelectedValue = rdr["ShippingMethodCode"].ToString();
                        txtBillToLine1.Text = rdr["BillTo_Line1"].ToString();
                        txtBillToLine2.Text = rdr["BillTo_Line2"].ToString();
                        //ddlStatus.SelectedValue = rdr["StatusCode"].ToString();
                        txtBillToCity.Text = rdr["BillTo_City"].ToString();
                        txtBillToState.Text = rdr["BillTo_State"].ToString();
                        txtBillToCountry.Text = rdr["BillTo_Country"].ToString();
                        txtBillToPostalCode.Text = rdr["BillTo_PostalCode"].ToString();
                        txtBillToTelephone.Text = rdr["BillTo_Telephone"].ToString();
                        chkSameAsBilling.Checked = rdr["chkSameAsBilling"] != DBNull.Value && Convert.ToBoolean(rdr["chkSameAsBilling"]);
                        txtShipToLine1.Text = rdr["ShipTo_Line1"].ToString();
                        txtShipToLine2.Text = rdr["ShipTo_Line2"].ToString();
                        txtShipToCity.Text = rdr["ShipTo_City"].ToString();
                        txtShipToState.Text = rdr["ShipTo_State"].ToString();
                        txtShipToCountry.Text = rdr["ShipTo_Country"].ToString(); // You can adjust if stored in DB
                        txtShipToPostalCode.Text = rdr["ShipTo_PostalCode"].ToString();
                        txtShipToTelephone.Text = rdr["ShipTo_Telephone"].ToString();
                        int statusCode = Convert.ToInt32(rdr["StatusCode"]);


                        SetFieldsEditableByStatus(statusCode);
                    }
                }
            }
        }
    }
    private void SetFieldsEditableByStatus(int statusCode)
    {

        bool isInvoice = statusCode == 2;

        // Order fields
        txtOrderNumber.ReadOnly = isInvoice;
        txtOrderName.ReadOnly = isInvoice;
        txtDescription.ReadOnly = isInvoice;

        ddlAccountId.Enabled = !isInvoice;
        ddlContactId.Enabled = !isInvoice;
        ddlOrderType.Enabled = !isInvoice;
        ddlShippingMethod.Enabled = !isInvoice;

        txtRequestDeliveryBy.ReadOnly = isInvoice;

        txtRequestDeliveryBy.Enabled = !isInvoice;
        txtTotalAmount.ReadOnly = isInvoice;
        txtTotalAmount.Enabled = !isInvoice;
        // Billing fields
        txtBillToLine1.ReadOnly = isInvoice;
        txtBillToLine2.ReadOnly = isInvoice;
        txtBillToCity.ReadOnly = isInvoice;
        txtBillToState.ReadOnly = isInvoice;
        txtBillToCountry.ReadOnly = isInvoice;
        txtBillToPostalCode.ReadOnly = isInvoice;
        txtBillToTelephone.ReadOnly = isInvoice;

        // Buttons
        btnSubmit.Enabled = !isInvoice;
        //btnUpdate.Enabled = !isInvoice;


        divAddOrderItem.Visible = !isInvoice;
    }

    // ✅ Delete Account
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    //cmd.Parameters.AddWithValue("@AccountId", accountId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Account deleted successfully!');", true);
            //bindgriddata();
        }
        catch (Exception ex)
        {
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
        }
    }

    // ✅ Clear Input Fields
    private void ClearFields()
    {
        txtOrderNumber.Text = "";
        txtOrderName.Text = "";
        txtDescription.Text = "";
        //ddlPriority.SelectedIndex = 0;
        //ddlSubmitStatus.SelectedIndex = 0;
        ddlAccountId.SelectedIndex = 0;
        ddlContactId.SelectedIndex = 0;
        ddlOrderType.SelectedIndex = 0;
    }
    protected void chkSameAsBilling_CheckedChanged(object sender, EventArgs e)
    {
        if (chkSameAsBilling.Checked == true)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "SELECT_ACCOUNT_ADDRESS_FOR_ORDER");
                        cmd.Parameters.AddWithValue("@AccountId", ddlAccountId.SelectedValue);

                        con.Open();
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                // Fill Billing Address Fields
                                txtShipToLine1.Text = rdr["AddressLine1"].ToString();
                                txtShipToLine2.Text = rdr["AddressLIne2"].ToString();
                                txtShipToCity.Text = rdr["City"].ToString();
                                txtShipToState.Text = rdr["State"].ToString();
                                txtShipToCountry.Text = "India"; // You can adjust if stored in DB
                                txtShipToPostalCode.Text = rdr["PinCode"].ToString();
                                txtShipToTelephone.Text = rdr["MobilePhone"].ToString();
                            }
                            else
                            {
                                ClearAddressFields();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }
    }

    protected void ddlAccountId_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Ignore the default option
        if (ddlAccountId.SelectedValue == "0")
        {
            ClearAddressFields();
            return;
        }

        try
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("AccountsManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "SELECT_ACCOUNT_ADDRESS_FOR_ORDER");
                    cmd.Parameters.AddWithValue("@AccountId", ddlAccountId.SelectedValue);

                    con.Open();
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            // Fill Billing Address Fields
                            txtBillToLine1.Text = rdr["AddressLine1"].ToString();
                            txtBillToLine2.Text = rdr["AddressLIne2"].ToString();
                            txtBillToCity.Text = rdr["City"].ToString();
                            txtBillToState.Text = rdr["State"].ToString();
                            txtBillToCountry.Text = "India"; // You can adjust if stored in DB
                            txtBillToPostalCode.Text = rdr["PinCode"].ToString();
                            txtBillToTelephone.Text = rdr["MobilePhone"].ToString();

                            // Fill Billing Address Fields
                            txtShipToLine1.Text = rdr["ShippingAddressLine1"].ToString();
                            txtShipToLine2.Text = rdr["ShippingAddressLIne2"].ToString();
                            txtShipToCity.Text = rdr["shippCity"].ToString();
                            txtShipToState.Text = rdr["shipState"].ToString();
                            //txtShipToCountry.Text = "India"; // You can adjust if stored in DB
                            txtShipToPostalCode.Text = rdr["shippPinCode"].ToString();
                            //txtShipToTelephone.Text = rdr["MobilePhone"].ToString();
                        }
                        else
                        {
                            ClearAddressFields();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
        }
    }
    private void ClearAddressFields()
    {
        txtBillToLine1.Text = "";
        txtBillToLine2.Text = "";
        txtBillToCity.Text = "";
        txtBillToState.Text = "";
        txtBillToCountry.Text = "";
        txtBillToPostalCode.Text = "";
        txtBillToTelephone.Text = "";
    }
    protected void ddlddlProduct_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Ignore the default option
    }

   
    // ✅ Reusable helper to get and serialize all Order Lines for an Order
    private static string GetOrderLinesJson(string orderId)
    {
        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("OrderLinesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                cmd.Parameters.AddWithValue("@SalesOrderId", orderId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        var lines = dt.AsEnumerable().Select(r => new
        {
            OrderLineId = r["OrderLineId"].ToString(),
            ProductDescription = r["ProductDescription"].ToString(),
            Quantity = r["Quantity"].ToString(),
            PricePerUnit = r["PricePerUnit"].ToString(),
            ExtendedAmount = r["ExtendedAmount"].ToString()
        }).ToList();

        return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(lines);
    }
    [System.Web.Services.WebMethod]
    public static string GetOrderLines(string orderId)
    {
        return GetOrderLinesJson(orderId); // reuse the optimized helper you created earlier
    }
    [System.Web.Services.WebMethod]
    public static string AddOrderLine(string orderId, string productId, string productName, decimal quantity, decimal price)
    {
        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        Guid newLineId = Guid.NewGuid();

        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("OrderLinesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@OrderLineId", newLineId);
                cmd.Parameters.AddWithValue("@SalesOrderId", orderId);
                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.Parameters.AddWithValue("@ProductDescription", productName);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@PricePerUnit", price);
                cmd.Parameters.AddWithValue("@ExtendedAmount", quantity * price);
                cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                cmd.Parameters.AddWithValue("@ProductTypeCode", 1); // Default value to prevent NULL error

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Fetch updated list using helper method
        return GetOrderLinesJson(orderId);
    }
    [System.Web.Services.WebMethod]
    public static string DeleteOrderLine1(string orderLineId)
    {
        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string orderId = "";

        // ✅ Step 1: Get parent order ID
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("SELECT SalesOrderId FROM OrderLines WHERE OrderLineId=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", orderLineId);
                con.Open();
                orderId = cmd.ExecuteScalar().ToString();
            }

            // ✅ Step 2: Delete the line
            using (SqlCommand cmd = new SqlCommand("OrderLinesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@OrderLineId", orderLineId);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Step 3: Return updated line items using helper
        return GetOrderLinesJson(orderId);
    }
    [System.Web.Services.WebMethod]
    public static string DeleteOrderLine(string orderLineId)
    {
        string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string orderId = "";

        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();

            // ✅ Step 1: Get parent order ID and StatusCode
            int statusCode = 0;
            using (SqlCommand cmd = new SqlCommand("SELECT SalesOrderId, StatusCode FROM OrderLines ol INNER JOIN Orders o ON ol.SalesOrderId = o.OrderId WHERE ol.OrderLineId=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", orderLineId);
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        orderId = rdr["SalesOrderId"].ToString();
                        if (rdr["StatusCode"] != DBNull.Value)
                            statusCode = Convert.ToInt32(rdr["StatusCode"]);
                    }
                    else
                    {
                        return "Order line not found.";
                    }
                }
            }

            // ✅ Step 2: Check if order is Invoiced
            if (statusCode == 2)
            {
                return "Invoice has been created for this order. You cannot delete this line.";
            }

            // ✅ Step 3: Delete the line
            using (SqlCommand cmd = new SqlCommand("OrderLinesManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@OrderLineId", orderLineId);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Step 4: Return updated order lines JSON
        return GetOrderLinesJson(orderId);
    }

    [System.Web.Services.WebMethod]
    public static decimal GetProductPrice(string productId)
    {
        decimal price = 0;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("SELECT Price FROM Products WHERE ProductId = @ProductId", con))
            {
                cmd.Parameters.AddWithValue("@ProductId", productId);
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    price = Convert.ToDecimal(result);
                }
            }
        }
        return price;
    }
    protected void btnCreateInvoice_Click(object sender, EventArgs e)
    {
        // Ensure there is an OrderId in ViewState
        if (ViewState["OrderId"] == null || string.IsNullOrEmpty(ViewState["OrderId"].ToString()))
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No Order selected. Please open an order to create invoice.');", true);
            return;
        }

        string orderId = ViewState["OrderId"].ToString();

        try
        {
            // First — check if an invoice already exists for this order
            using (SqlConnection conCheck = new SqlConnection(conStr))
            {
                using (SqlCommand cmdCheck = new SqlCommand("SELECT TOP 1 InvoiceId FROM Invoices WHERE SalesOrderId = @OrderId", conCheck))
                {
                    cmdCheck.Parameters.AddWithValue("@OrderId", new Guid(orderId));
                    conCheck.Open();
                    object existing = cmdCheck.ExecuteScalar();
                    if (existing != null && existing != DBNull.Value)
                    {
                        Guid existingInvoiceId;
                        if (Guid.TryParse(existing.ToString(), out existingInvoiceId))
                        {
                            // Invoice already exists — inform user and abort
                            ClientScript.RegisterStartupScript(this.GetType(), "alert",
                                "alert('An invoice already exists for this order. InvoiceId: " + existingInvoiceId + "');", true);

                            // Optionally redirect to the existing invoice view:
                            // Response.Redirect("InvoiceView.aspx?InvoiceId=" + existingInvoiceId.ToString(), false);

                            return;
                        }
                        else
                        {
                            // Found non-GUID value (unexpected) — still prevent duplicate creation
                            ClientScript.RegisterStartupScript(this.GetType(), "alert",
                                "alert('An invoice already exists for this order.');", true);
                            return;
                        }
                    }
                }
            }

            // No existing invoice — proceed to create
            Guid invoiceId = Guid.Empty;
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("CreateInvoiceFromOrder", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@OrderId", new Guid(orderId));

                    // pass CreatedBy if available; else DBNull
                    Guid createdByGuid;
                    if (Guid.TryParse(systemUserId, out createdByGuid))
                        cmd.Parameters.AddWithValue("@CreatedBy", createdByGuid);
                    else
                        cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);

                    // If your SP supports WarehouseId / OwnerId as inputs you can pass them here
                    // cmd.Parameters.AddWithValue("@WarehouseId", warehouseGuidOrDbNull);
                    // cmd.Parameters.AddWithValue("@OwnerId", ownerGuidOrDbNull);
                    cmd.Parameters.AddWithValue("@OrganizationId", organizationId.ToString());
                    // Expecting an output parameter named @InvoiceIdOut (as in your earlier code)
                    SqlParameter outParam = new SqlParameter("@InvoiceIdOut", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    if (outParam.Value != DBNull.Value)
                    {
                        invoiceId = (Guid)outParam.Value;
                    }
                    else
                    {
                        // Some SPs return a scalar instead of output param — try ExecuteScalar
                        con.Close();
                        con.Open();
                        object scalar = cmd.ExecuteScalar();
                        Guid tmp;
                        if (scalar != null && Guid.TryParse(scalar.ToString(), out tmp))
                        {
                            invoiceId = tmp;
                        }
                    }
                }
            }

            if (invoiceId != Guid.Empty)
            {
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invoice created successfully!');", true);
                //Response.Redirect("InvoiceView.aspx?InvoiceId=" + invoiceId.ToString(), false);
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invoice created successfully!'); window.location='InvoiceView.aspx?InvoiceId=" + invoiceId.ToString() + "';", true);

            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invoice creation failed or returned empty InvoiceId.');", true);
            }
        }
        catch (Exception ex)
        {
            // Log exception as required
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error creating invoice: " + ex.Message.Replace("'", "\\'") + "');", true);
        }
    }


}
