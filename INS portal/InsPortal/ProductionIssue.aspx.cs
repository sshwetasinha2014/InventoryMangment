using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ProductionIssue : System.Web.UI.Page
{
    static string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

    string organizationId = "", systemUserId = ""; string userName = "";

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

        Guid pid = Guid.Empty;
        if (Request.QueryString["ProductionIssueId"] != null)
            Guid.TryParse(Request.QueryString["ProductionIssueId"], out pid);

        if (!IsPostBack)
        {
            BindDropdowns();
            Page.Validate("a");
            if (pid != Guid.Empty)
            {
                ViewState["ProductionIssueId"] = pid;
                hdnIssueId.Value = pid.ToString();               
                divLines.Visible = true;
                LoadPurchaseHeader(pid);
                BindOrderLinesGrid(pid); // Initial load
                SetFormReadOnly();
                foreach (BaseValidator validator in Page.Validators)
                {
                    if (validator.ValidationGroup == "a")
                    {
                        validator.Enabled = false;
                    }
                }
                
            }
            else { divLines.Visible = false; }
        }
        else
        {
           
            if (ViewState["ProductionIssueId"] != null)
            {
                BindOrderLinesGrid((Guid)ViewState["ProductionIssueId"]);
            }
        }
    }

    private void SetFormReadOnly()
    {
        //txtIssueDate.Enabled = false;
        txtIssueNumber.Enabled = false;
        txtIssueDate.ReadOnly = true;
        ddlWarehouse.Enabled = false;
        

        btnSubmit.Enabled = false;   // optional but recommended
    }

    private void BindDropdowns()
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dswarehouse = objmain.GetAllWarehouseforPurchase(organizationId);
            objcom.Bind_warehouse_DropDownList(dswarehouse, ref ddlWarehouse);

            DataSet dsProducts = objmain.getAllPurchaseProducts(organizationId);
            objcom.Bind_Product_DropDownListforPurchaseproduct(dsProducts, ref ddlProduct);
        }
    
    }
    private void LoadPurchaseHeader(Guid ProductionIssueId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("ProductionIssueManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                cmd.Parameters.AddWithValue("@ProductionIssueId", ProductionIssueId);
                cmd.Parameters.AddWithValue("@OrganizationId ", organizationId);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        ddlWarehouse.SelectedValue = rdr["WarehouseId"].ToString();
                        txtIssueNumber.Text = rdr["IssueNumber"].ToString();
                         txtIssueDate.Text = rdr["IssueDate"] != DBNull.Value
                        ? Convert.ToDateTime(rdr["IssueDate"]).ToString("yyyy-MM-dd")
                        : "";
                        
                    }
                }
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Guid issueId = Guid.NewGuid();

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("ProductionIssueManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Action", "INSERT");

           
            SqlParameter param = new SqlParameter("@ProductionIssueId", SqlDbType.UniqueIdentifier);
            param.Direction = ParameterDirection.InputOutput;  // IMPORTANT
            param.Value = issueId;
            cmd.Parameters.Add(param);

            cmd.Parameters.AddWithValue("@WarehouseId", ddlWarehouse.SelectedValue);
            cmd.Parameters.AddWithValue("@IssueNumber", txtIssueNumber.Text);
            cmd.Parameters.AddWithValue("@IssueDate", DateTime.Parse(txtIssueDate.Text));

            cmd.Parameters.AddWithValue("@CreatedBy", new Guid(systemUserId));
            cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
            cmd.Parameters.AddWithValue("@OrganizationId", organizationId);
            cmd.Parameters.AddWithValue("@StateCode", 1);
            cmd.Parameters.AddWithValue("@StatusCode", 1);

            con.Open();
            cmd.ExecuteNonQuery();

            issueId = (Guid)param.Value;
        }

        
        ViewState["ProductionIssueId"] = issueId;
        hdnIssueId.Value = issueId.ToString();

        divLines.Visible = true;

        ddlWarehouse.Enabled = false;
        txtIssueNumber.Enabled = false;
        txtIssueDate.Enabled = false;
        btnSubmit.Visible = false;

        BindOrderLinesGrid(issueId);

        ClientScript.RegisterStartupScript(this.GetType(), "success",
            "alert('Header saved! Now add product lines');", true);
    }



    [System.Web.Services.WebMethod]
    public static string AddIssueLine(string issueId, string productId, string productName, decimal quantity)
    {
        try
        {
            Guid pid;
            if (!Guid.TryParse(issueId, out pid)) return "ERROR:Invalid Issue ID";

            var session = HttpContext.Current.Session["ManageSession"].ToString().Split(';');
            string organizationId = session[1];
            string systemUserId = session[2];

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("ProductionIssueLineManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parameters
                    cmd.Parameters.AddWithValue("@Action", "INSERT");
                    cmd.Parameters.AddWithValue("@ProductionIssueLineId", Guid.NewGuid());
                    cmd.Parameters.AddWithValue("@ProductionIssueId", pid);
                    cmd.Parameters.AddWithValue("@ProductId", new Guid(productId)); // Convert to Guid
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@CreatedBy", new Guid(systemUserId));
                    cmd.Parameters.AddWithValue("@OrganizationId", new Guid(organizationId));
                    cmd.Parameters.AddWithValue("@StateCode", 1);
                    cmd.Parameters.AddWithValue("@StatusCode", 1);

                    // Output Parameter
                    SqlParameter outputMsg = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 200);
                    outputMsg.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputMsg);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    string result = outputMsg.Value.ToString();

                    if (result == "SUCCESS")
                    {
                        return GetOrderLinesJson(pid);
                    }
                    else
                    {
                        return "ERROR:" + result; 
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return "ERROR:" + ex.Message;
        }
    }
    [System.Web.Services.WebMethod]
    public static string DeleteLine1(string lineId)
    {
        Guid lid = new Guid(lineId);
        Guid issueId = Guid.Empty;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();

            SqlCommand getCmd = new SqlCommand(
                "SELECT ProductionIssueId FROM ProductionIssueLine WHERE ProductionIssueLineId=@id", con);
            getCmd.Parameters.AddWithValue("@id", lid);

            issueId = (Guid)getCmd.ExecuteScalar();

            SqlCommand delCmd = new SqlCommand("ProductionIssueLineManagement", con);
            delCmd.CommandType = CommandType.StoredProcedure;
            delCmd.Parameters.AddWithValue("@Action", "DELETE");
            delCmd.Parameters.AddWithValue("@ProductionIssueLineId", lid);

            delCmd.ExecuteNonQuery();
        }

        return GetOrderLinesJson(issueId); 
    }
    [System.Web.Services.WebMethod]
    public static string DeleteLine(string lineId)
    {
        Guid lid = new Guid(lineId);
        Guid issueId = Guid.Empty;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();

            
            SqlCommand getCmd = new SqlCommand("SELECT TOP 1 ProductionIssueId FROM ProductionIssueLine WHERE ProductionIssueLineId=@id", con);
            getCmd.Parameters.AddWithValue("@id", lid);
            object result = getCmd.ExecuteScalar();

            if (result != null)
            {
                issueId = (Guid)result;

               
                SqlCommand delCmd = new SqlCommand("ProductionIssueLineManagement", con);
                delCmd.CommandType = CommandType.StoredProcedure;
                delCmd.Parameters.AddWithValue("@Action", "DELETE");
                delCmd.Parameters.AddWithValue("@ProductionIssueLineId", lid);
                SqlParameter outputMsg = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 200);
                outputMsg.Direction = ParameterDirection.Output;
                delCmd.Parameters.Add(outputMsg);
                delCmd.ExecuteNonQuery();
            }
        }

       
        return GetOrderLinesJson(issueId);
    }

    private void BindOrderLinesGrid(Guid purchaseId)
    {
        string jsonLines = GetOrderLinesJson(purchaseId);
        ScriptManager.RegisterStartupScript(this, GetType(), "bindLines",
            "bindLines(" + jsonLines + ");", true);
    }

    private static string GetOrderLinesJson(Guid @ProductionIssueId)
    {
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(conStr))
        using (SqlCommand cmd = new SqlCommand("ProductionIssueLineManagement", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");
            cmd.Parameters.AddWithValue("@ProductionIssueId", ProductionIssueId);
            SqlParameter outputMsg = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 200);
            outputMsg.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outputMsg);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            string spMessage = outputMsg.Value == DBNull.Value ? "" : outputMsg.Value.ToString();
        }

        var data = dt.AsEnumerable().Select(r => new
        {
            ProductionIssueLineId = r["ProductionIssueLineId"].ToString(),
            ProductDescription = r.Table.Columns.Contains("name") ? r["name"].ToString() : "No Name",
         
            Quantity = r["Quantity"].ToString(),
           
        }).ToList();

        return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(data);
    }

    protected void btnpil_Click(object sender, EventArgs e)
    {
        // Redirect to invoice creation page (InvoiceHeader.aspx)
        Response.Redirect("ProductionIssueList.aspx");
    }

}


