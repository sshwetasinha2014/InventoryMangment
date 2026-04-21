using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddProduct : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string userName = "", organizationId = "", systemUserId = "";
    DataSet ds = new DataSet();
    Main objmain = new Main();
    Common objcom = new Common();
    string adminid = "", productId = "";


    protected void Page_Load(object sender, EventArgs e)
    {
        //  Session check
        if (Session["ManageSession"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        // Get session values
        string[] sessionValues = Session["ManageSession"].ToString().Split(';');
        if (sessionValues.Length == 3)
        {
            userName = sessionValues[0];
            organizationId = sessionValues[1];
            systemUserId = sessionValues[2];
        }

        //  DELETE MESSAGE (ADDED)
        if (Session["DeleteMsg"] != null)
        {
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "alert",
                "alert('" + Session["DeleteMsg"].ToString() + "');",
                true);

            Session.Remove("DeleteMsg");
        }

        if (!IsPostBack)
        {
            Page.Validate("a");
            bindgriddata();
            bindDropDownUnit();

            //  Edit mode
            if (Request.QueryString["ProductId"] != null)
            {
                productId = Request.QueryString["ProductId"].ToString();
                ViewState["ProductId"] = productId;

                LoadProduct(productId);
                   foreach (BaseValidator validator in Page.Validators)
                    {
                        if (validator.ValidationGroup == "a")
                        {
                            validator.Enabled = false;
                        }
                    }
               
                btnSubmit.Text = "Update";
            }
            else
            {
                btnSubmit.Text = "Save";
            }

        }
    }


    public void bindgriddata()
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            ds = objmain.getAllProducts(organizationId);
            objcom.bindgrid(ds, ref grdProducts);
        }
    }
    public void bindDropDownloadRegion()
    {
        //ds = objmain.stateGetAllData();
        //objcom.Bind_State_DropDownList(ds, ref ddlCity);
        ds.Clear();

        DataSet dsCourse = new DataSet();
        //dsCourse = objmain.courseGetAllDate();
        //objcom.Bind_Course_DropDownList(dsCourse, ref ddlCourse);
        dsCourse.Clear();

        DataSet dsRefferal = new DataSet();
        //dsRefferal = objmain.refferalGetAllDate();
        //objcom.Bind_Refferal_DropDownList(dsRefferal, ref ddlRefferal);
        dsRefferal.Clear();

    }
    public void bindDropDownUnit()
    {

        DataSet dsunit = objmain.GetAllUnit();
        objcom.Bind_Unit_DropDownList(dsunit, ref ddlunit);
        dsunit.Clear();

    }
    // Insert Product
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            bool isUpdate = ViewState["ProductId"] != null;

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("ProductsManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (isUpdate)
                {
                    //UPDATE
                    cmd.Parameters.AddWithValue("@Action", "UPDATE");
                    cmd.Parameters.AddWithValue("@ProductId", ViewState["ProductId"].ToString());
                }
                else
                {
                    // INSERT
                    cmd.Parameters.AddWithValue("@Action", "INSERT");
                    cmd.Parameters.AddWithValue("@ProductId", Guid.NewGuid());
                    cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                    cmd.Parameters.AddWithValue("@CreatedBy", systemUserId);
                }

                // 🔹 Common fields (Insert + Update dono me same)
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@ProductCode", txtProductCode.Text.Trim());
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
                cmd.Parameters.AddWithValue("@SKU", txtSKU.Text.Trim());
                cmd.Parameters.AddWithValue("@Price", GetNullableMoney(txtPrice.Text));
                cmd.Parameters.AddWithValue("@CurrentCost", GetNullableMoney(txtCurrentCost.Text));
                cmd.Parameters.AddWithValue("@StockVolume", GetNullableDecimal(txtStockVolume.Text));
                cmd.Parameters.AddWithValue("@StockWeight", GetNullableDecimal(txtStockWeight.Text));
                cmd.Parameters.AddWithValue("@QuantityOnHand", GetNullableDecimal(txtQuantityOnHand.Text));
                cmd.Parameters.AddWithValue("@SupplierName", txtSupplierName.Text.Trim());
                cmd.Parameters.AddWithValue("@VendorName", txtVendorName.Text.Trim());
                cmd.Parameters.AddWithValue("@VendorPartNumber", txtVendorPartNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@ProductUrl", txtProductUrl.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@ValidFromDate", GetNullableDate(txtValidFrom.Text));
                cmd.Parameters.AddWithValue("@ValidToDate", GetNullableDate(txtValidTo.Text));
                cmd.Parameters.AddWithValue("@ProductType", ddlProductType.SelectedValue);
                //cmd.Parameters.AddWithValue("@Unit", new Guid(ddlunit.SelectedValue));
                cmd.Parameters.AddWithValue("@Unit", (ddlunit.SelectedValue != "0" && !string.IsNullOrEmpty(ddlunit.SelectedValue)) ? (object)new Guid(ddlunit.SelectedValue) : DBNull.Value);

                cmd.Parameters.AddWithValue("@ModifiedOn", DateTime.Now);
                cmd.Parameters.AddWithValue("@ModifiedBy", systemUserId);
                cmd.Parameters.AddWithValue("@OrganizationId", organizationId);
                cmd.Parameters.AddWithValue("@SubjectId", DBNull.Value);
                cmd.Parameters.AddWithValue("@PriceLevelId", DBNull.Value);
                cmd.Parameters.AddWithValue("@ProductTypeCode", DBNull.Value);
                cmd.Parameters.AddWithValue("@IsKit", DBNull.Value);
                cmd.Parameters.AddWithValue("@Size", DBNull.Value);
                cmd.Parameters.AddWithValue("@StandardCost", DBNull.Value);
                cmd.Parameters.AddWithValue("@QuantityDecimal", DBNull.Value);
                cmd.Parameters.AddWithValue("@IsStockItem", DBNull.Value);
                cmd.Parameters.AddWithValue("@ExchangeRate", DBNull.Value);

                cmd.Parameters.AddWithValue("@VendorID", DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentProductId", DBNull.Value);
                cmd.Parameters.AddWithValue("@StateCode", "1");
                cmd.Parameters.AddWithValue("@StatusCode", "1");

                con.Open();
                cmd.ExecuteNonQuery();
            }

            //string msg = isUpdate ? "Product updated successfully!" : "Product inserted successfully!";
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + msg + "');", true);

            string msg = isUpdate ? "Product Updated Successfully!" : "Product Saved Successfully!";
            string script = "alert('" + msg + "'); window.location.href='AddProduct.aspx';";
            ClientScript.RegisterStartupScript(this.GetType(), "alertRedirect", script, true);



            ClearFields();
            ViewState["ProductId"] = null;
            btnSubmit.Text = "Save";
            bindgriddata();
            //Response.Redirect("AddProduct.aspx");
        }
        catch (Exception ex)
        {
            // handle error
        }
    }

   
  


    //  Load single product (for Edit)
    private void LoadProduct(string productId)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("ProductsManagement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "SELECT");
                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.Parameters.AddWithValue("@OrganizationId ", organizationId);

                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        //hfProductId.Value = rdr["ProductId"].ToString();
                        txtName.Text = rdr["Name"].ToString();
                        txtProductCode.Text = rdr["ProductCode"].ToString();
                        txtCategory.Text = rdr["Category"].ToString();
                        txtSKU.Text = rdr["SKU"].ToString();
                        txtPrice.Text = rdr["Price"].ToString();
                        txtCurrentCost.Text = rdr["CurrentCost"].ToString();
                        txtStockVolume.Text = rdr["StockVolume"].ToString();
                        txtStockWeight.Text = rdr["StockWeight"].ToString();
                        txtQuantityOnHand.Text = rdr["QuantityOnHand"].ToString();
                        txtSupplierName.Text = rdr["SupplierName"].ToString();
                        txtVendorName.Text = rdr["VendorName"].ToString();
                        txtVendorPartNumber.Text = rdr["VendorPartNumber"].ToString();
                        txtProductUrl.Text = rdr["ProductUrl"].ToString();
                        txtDescription.Text = rdr["Description"].ToString();
                        txtValidFrom.Text = rdr["ValidFromDate"] == DBNull.Value ? "" : Convert.ToDateTime(rdr["ValidFromDate"]).ToString("yyyy-MM-dd");
                        txtValidTo.Text = rdr["ValidToDate"] == DBNull.Value ? "" : Convert.ToDateTime(rdr["ValidToDate"]).ToString("yyyy-MM-dd");
                        if (rdr["ProductType"] != DBNull.Value)
                        {
                            ddlProductType.SelectedValue = rdr["ProductType"].ToString();
                        }
                        ddlunit.SelectedValue = rdr["Unitid"].ToString();
                    }
                }
            }
        }
    }
    private void ClearFields()
    {
        txtName.Text = "";
        txtProductCode.Text = "";
        txtCategory.Text = "";
        txtSKU.Text = "";
        txtPrice.Text = "";
        txtCurrentCost.Text = "";
        txtStockVolume.Text = "";
        txtStockWeight.Text = "";
        txtQuantityOnHand.Text = "";
        txtSupplierName.Text = "";
        txtVendorName.Text = "";
        txtVendorPartNumber.Text = "";
        txtProductUrl.Text = "";
        txtDescription.Text = "";
        txtValidFrom.Text = "";
        txtValidTo.Text = "";
        ddlProductType.SelectedValue = "";
    }



    // Helper methods for null-safe conversions
    private object GetNullableMoney(string text)
    {
        decimal val;
        return decimal.TryParse(text, out val) ? (object)val : DBNull.Value;
    }

    private object GetNullableDecimal(string text)
    {
        decimal val;
        return decimal.TryParse(text, out  val) ? (object)val : DBNull.Value;
    }

    private object GetNullableDate(string text)
    {
        DateTime date;
        return DateTime.TryParse(text, out date) ? (object)date : DBNull.Value;
    }
    protected void gvHover_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f2f2f2';";
            e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='';";
        }
    }

    // Row Data Bound Event - Used to manipulate data after binding
    protected void grdProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Example: Hide Product URL if empty
            HyperLink hl = (HyperLink)e.Row.FindControl("hlProductUrl");
            if (hl != null && string.IsNullOrEmpty(hl.NavigateUrl))
            {
                hl.Visible = false;
            }

        }
        for (int i = 0; i < grdProducts.Rows.Count; i++)
        {
            //Label lbllogoimg = (Label)grdProducts.Rows[i].FindControl("lbllogo");
            Label lblStateCode = (Label)grdProducts.Rows[i].FindControl("lblStateCode");
            //Image logoimg = (Image)grdProducts.Rows[i].FindControl("logoimg");
            Button btnactive = (Button)grdProducts.Rows[i].FindControl("btnactive");
            Button btninactive = (Button)grdProducts.Rows[i].FindControl("btninactive");
            //logoimg.ImageUrl = objcom.getfilepath(lbllogoimg.Text);
            if (lblStateCode.Text == "Active")
            {
                btnactive.Visible = false;
                btninactive.Visible = true;
            }
            else
            {
                btnactive.Visible = true;
                btninactive.Visible = false;
            }
        }
    }

    // Row Command Event - Handle Modify or Active/Inactive commands
    protected void grdProducts_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Modify")
        {
            Guid productId = Guid.Parse(e.CommandArgument.ToString());
            // Redirect to edit page or open modal
            Response.Redirect("AddProduct.aspx?ProductId=" + productId);
        }
        else if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid productId = Guid.Parse(e.CommandArgument.ToString());
            string status = e.CommandName == "Active" ? "1" : "0";
            // Call method to update product status
            UpdateProductStatus(productId, status);
            bindgriddata();
        }
        else if (e.CommandName == "Delete")
        {
            Guid ProductId = Guid.Parse(e.CommandArgument.ToString());

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("ProductsManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    cmd.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = ProductId;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                // Success message
                Session["DeleteMsg"] = "Product deleted successfully.";
                Response.Redirect("AddProduct.aspx");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    // FK constraint handled properly
                    Session["DeleteMsg"] =
                        "This product is being used in inventory and cannot be deleted.";
                    Response.Redirect("AddProduct.aspx");
                }
                else
                {
                    throw;
                }
            }
        }


    }

    private void UpdateProductStatus(Guid productId, string status)
    {
        objmain.stateCode_active_inactive(productId, status);
    }

    // Row Editing Event
    protected void grdProducts_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdProducts.EditIndex = e.NewEditIndex;
        bindgriddata();
    }

    // Row Deleting Event
    protected void grdProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
    }

    private void DeleteProduct(Guid productId)
    {
        // Delete product from database
    }

    // Page Index Changing Event - for pagination
    protected void grdProducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdProducts.PageIndex = e.NewPageIndex;
        bindgriddata();
    }


}
