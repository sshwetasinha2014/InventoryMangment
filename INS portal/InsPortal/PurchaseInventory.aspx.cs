using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PurchaseInventory : System.Web.UI.Page
{
    static string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

    string userName = "", organizationId = "", systemUserId = "";

    Main objmain = new Main();
    Common objcom = new Common();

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

        Guid pid = Guid.Empty;

        if (Request.QueryString["purchaseId"] != null)
            Guid.TryParse(Request.QueryString["purchaseId"], out pid);

        if (!IsPostBack)
        {
            BindDropdowns();
            Page.Validate("a");
            if (pid != Guid.Empty)
            {
                ViewState["PurchaseId"] = pid;
                divAddOrderItem.Visible = true;

                // Bind existing order lines
                BindOrderLinesGrid(pid);

                // Load Supplier and Date from DB for existing purchase
                LoadPurchaseHeader(pid);
                SetFormReadOnly();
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
                divAddOrderItem.Visible = false;
            }
        }
        else
        {
            // Keep panel visible if ViewState has purchaseId
            divAddOrderItem.Visible = ViewState["PurchaseId"] != null;

            if (ViewState["PurchaseId"] != null)
            {
                BindOrderLinesGrid((Guid)ViewState["PurchaseId"]);
              
            }
        }
    }

    private void BindDropdowns()
    {
      


        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dsAccount = objmain.GetAllAccountsforPurchase(organizationId);
            objcom.Bind_Account_DropDownList(dsAccount, ref ddlAccountId);
            dsAccount.Clear();

            DataSet dswarehouse = objmain.GetAllWarehouseforPurchase(organizationId);
            objcom.Bind_warehouse_DropDownList(dswarehouse, ref ddlWarehouse);
            dswarehouse.Clear();

            DataSet dsProducts = objmain.getAllPurchaseProducts(organizationId);
            objcom.Bind_Product_DropDownListforPurchaseproduct(dsProducts, ref ddlProduct);
            dsProducts.Clear();
        }

       
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            // Validate supplier
            if (ddlAccountId.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "a",
                    "alert('Please select supplier');", true);
                return;
            }

            // Prepare PurchaseId (existing or new)
            Guid purchaseId = ViewState["PurchaseId"] != null
                ? (Guid)ViewState["PurchaseId"]
                : Guid.NewGuid();

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("PurchaseManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "INSERT");

                // OUTPUT parameter to get PurchaseId from SP
                SqlParameter purchaseIdParam = new SqlParameter("@PurchaseId", SqlDbType.UniqueIdentifier);
                purchaseIdParam.Direction = ParameterDirection.Output;
                purchaseIdParam.Value = purchaseId; // existing or new Guid
                cmd.Parameters.Add(purchaseIdParam);

                cmd.Parameters.AddWithValue("@SupplierId", new Guid(ddlAccountId.SelectedValue));
                cmd.Parameters.AddWithValue("@WarehouseId", new Guid(ddlWarehouse.SelectedValue));
                cmd.Parameters.AddWithValue("@PurchaseNumber", txtPuchaseNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@PurchaseDate",
                    string.IsNullOrEmpty(txtPurchaseDate.Text) ? DateTime.Now : DateTime.Parse(txtPurchaseDate.Text));
                cmd.Parameters.AddWithValue("@DiscountAmount", 0);
                cmd.Parameters.AddWithValue("@TaxAmount", 0);
                cmd.Parameters.AddWithValue("@FreightAmount", 0);
                cmd.Parameters.AddWithValue("@CreatedBy", new Guid(systemUserId));
                cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                cmd.Parameters.AddWithValue("@OrganizationId", organizationId);
                cmd.Parameters.AddWithValue("@StateCode", "1");
                cmd.Parameters.AddWithValue("@StatusCode", "1");

                con.Open();
                cmd.ExecuteNonQuery();

                // Retrieve PurchaseId returned by SP
                purchaseId = (Guid)purchaseIdParam.Value;
            }

            // Save PurchaseId in ViewState
            ViewState["PurchaseId"] = purchaseId;

            // Show add order line panel
            divAddOrderItem.Visible = true;
            SetFormReadOnly();

            // Bind order lines grid
            BindOrderLinesGrid(purchaseId);

            // Alert + redirect with PurchaseId in URL
            string script = @"alert('Purchase Inventory inserted successfully!');" +
                            "window.location='PurchaseInventory.aspx?PurchaseId=" + purchaseId + "';";
            ClientScript.RegisterStartupScript(this.GetType(), "success", script, true);
         
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "err",
                "alert('" + ex.Message.Replace("'", "") + "')", true);
        }
    }
    private void SetFormReadOnly()
    {
        txtPuchaseNumber.Enabled = false;
        txtPurchaseDate.Enabled = false;

        ddlAccountId.Enabled = false;
        ddlWarehouse.Enabled = false;

        btnSubmit.Enabled = false;   // optional but recommended
    }

    private void ClearFields()
    {
        
        ddlAccountId.SelectedIndex = 0;
        txtTotalAmount.Text = "";
        txtPurchaseDate.Text = "";
    }
    private void LoadPurchaseHeader(Guid purchaseId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("PurchaseManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                cmd.Parameters.AddWithValue("@PurchaseId", purchaseId);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        ddlAccountId.SelectedValue = rdr["SupplierId"].ToString();
                        ddlWarehouse.SelectedValue = rdr["WarehouseId"].ToString();
                        txtPuchaseNumber.Text = rdr["PurchaseNumber"].ToString();
                        txtPurchaseDate.Text = rdr["PurchaseDate"] != DBNull.Value
                        ? Convert.ToDateTime(rdr["PurchaseDate"]).ToString("yyyy-MM-dd")
                        : "";
                    }
                }
            }
        }
    }
    // ==================== ORDER LINES ====================
    private static string GetOrderLinesJson(Guid purchaseId)
    {
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("PurchaseLineManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");
            cmd.Parameters.AddWithValue("@PurchaseId", purchaseId);
            SqlParameter outputMsg = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 200);
            outputMsg.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outputMsg);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            string spMessage = outputMsg.Value == DBNull.Value ? "" : outputMsg.Value.ToString();
        }

        var data = dt.AsEnumerable().Select(r => new
        {
            PurchaseLineId = r["PurchaseLineId"].ToString(),
            ProductDescription = r["ProductDescription"].ToString(),
            Quantity = r["Quantity"].ToString(),
            PricePerUnit = r["PricePerUnit"].ToString(),
            ExtendedAmount = r["ExtendedAmount"].ToString()
        }).ToList();

        return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(data);
    }

    private void BindOrderLinesGrid(Guid purchaseId)
    {
        string jsonLines = GetOrderLinesJson(purchaseId);
        ScriptManager.RegisterStartupScript(this, GetType(), "bindLines",
            "bindOrderLines(" + jsonLines + ");", true);
    }
    // ==================== WEB METHODS ====================
    [System.Web.Services.WebMethod]
    public static string GetOrderLines(string purchaseId)
    {
        Guid pid;
        if (!Guid.TryParse(purchaseId, out pid))
            return "[]";

        return GetOrderLinesJson(pid);
    }

    [System.Web.Services.WebMethod]
    public static string AddOrderLine(string purchaseId, string productId,
        string productName, decimal quantity, decimal price)
    {
        Guid pid;
        if (!Guid.TryParse(purchaseId, out pid))
            return "[]";

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("PurchaseLineManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "INSERT");
            cmd.Parameters.AddWithValue("@PurchaseLineId", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@PurchaseId", pid);
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.Parameters.AddWithValue("@ProductDescription", productName);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            cmd.Parameters.AddWithValue("@PricePerUnit", price);
            cmd.Parameters.AddWithValue("@ExtendedAmount", quantity * price);
            cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
            // ✅ OUTPUT parameter
            SqlParameter outputMsg = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 200);
            outputMsg.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outputMsg);

            con.Open();
            cmd.ExecuteNonQuery();
            string spMessage = outputMsg.Value.ToString();
        }

        return GetOrderLinesJson(pid);
    }

    [System.Web.Services.WebMethod]
    public static string DeleteOrderLine1(string purchaseLineId)
    {
        Guid lineId;
        if (!Guid.TryParse(purchaseLineId, out lineId))
            return "[]";

        Guid purchaseId = Guid.Empty;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();

            SqlCommand getCmd = new SqlCommand(
                "SELECT PurchaseId FROM PurchaseLine WHERE PurchaseLineId=@id", con);
            getCmd.Parameters.AddWithValue("@id", lineId);

            object obj = getCmd.ExecuteScalar();
            if (obj == null) return "[]";

            purchaseId = (Guid)obj;

            SqlCommand delCmd = new SqlCommand("PurchaseLineManagement", con);
            delCmd.CommandType = CommandType.StoredProcedure;
            delCmd.Parameters.AddWithValue("@Action", "DELETE");
            delCmd.Parameters.AddWithValue("@PurchaseLineId", lineId);
            delCmd.ExecuteNonQuery();
        }

        return GetOrderLinesJson(purchaseId);
    }
    [System.Web.Services.WebMethod]
    public static string DeleteOrderLine(string purchaseLineId)
    {
        Guid lineId;
        if (!Guid.TryParse(purchaseLineId, out lineId))
            return "[]";

        Guid purchaseId = Guid.Empty;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();

            SqlCommand getCmd = new SqlCommand(
                "SELECT PurchaseId FROM PurchaseLine WHERE PurchaseLineId=@id", con);
            getCmd.Parameters.AddWithValue("@id", lineId);

            object obj = getCmd.ExecuteScalar();
            if (obj == null) return "[]";

            purchaseId = (Guid)obj;

            SqlCommand delCmd = new SqlCommand("PurchaseLineManagement", con);
            delCmd.CommandType = CommandType.StoredProcedure;
            delCmd.Parameters.AddWithValue("@Action", "DELETE");
            delCmd.Parameters.AddWithValue("@PurchaseLineId", lineId);

            // ADD THIS PARAMETER
            SqlParameter resultParam = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 200);
            resultParam.Direction = ParameterDirection.Output;
            delCmd.Parameters.Add(resultParam);

            delCmd.ExecuteNonQuery();

            string resultMessage = resultParam.Value.ToString();
        }

        return GetOrderLinesJson(purchaseId);
    }
    [System.Web.Services.WebMethod]
    public static object GetProductDetails(string productId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            // PurchasreProducts aur Units table ko join karke detail nikalna
            string sql = @"SELECT p.CurrentCost, u.Symbol 
                       FROM Products p 
                       INNER JOIN Units u ON p.UnitId = u.UnitId 
                       WHERE p.ProductId = @id";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", productId);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new
                        {
                            Price = rdr["CurrentCost"],
                            Unit = rdr["Symbol"].ToString()
                        };
                    }
                }
            }
        }
        return null;
    }
    [System.Web.Services.WebMethod]
    public static string ConsumeInventory(string productId, decimal usedQty)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("PurchaseLineManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "PRODUCTION_DEDUCT");
            cmd.Parameters.AddWithValue("@ProductId", new Guid(productId));
            cmd.Parameters.AddWithValue("@UsedQty", usedQty);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        return "Success";
    }

    protected void btnpil_Click(object sender, EventArgs e)
    {
        // Redirect to invoice creation page (InvoiceHeader.aspx)
        Response.Redirect("PurchaseInventoryList.aspx");
    }

}
