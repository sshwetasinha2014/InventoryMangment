using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StockInventory : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    string userName = "", organizationId = "", systemUserId = "";
    DataSet ds = new DataSet();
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

        if (!Page.IsPostBack)
        {
            LoadWarehouseFilter();
            BindGridData();
        }
    }
    private void LoadWarehouseFilter()
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            DataSet dsW = objmain.getAllWarehouses(organizationId); 
            if (dsW != null && dsW.Tables.Count > 0)
            {
                ddlWarehouseFilter.Items.Clear();
                ddlWarehouseFilter.Items.Add(new ListItem("All", "0"));
                foreach (DataRow r in dsW.Tables[0].Rows)
                {
                    string name = r["Name"] != DBNull.Value ? r["Name"].ToString() : "";
                    string id = r["WarehouseId"] != DBNull.Value ? r["WarehouseId"].ToString() : "";
                    ddlWarehouseFilter.Items.Add(new ListItem(name, id));
                }
            }
        }
    }
    public void BindGridData()
    {
        string selWarehouseId = ddlWarehouseFilter.SelectedValue;

        if (selWarehouseId == "0")
            ds = objmain.getAllstockInventory(null, organizationId);
        else
            ds = objmain.getAllstockInventory(selWarehouseId, organizationId);

        objcom.bindgrid(ds, ref grdInventory);
    }

    protected void grdInventory_RowCommand(object sender, GridViewCommandEventArgs e)
    {
       if (e.CommandName == "Active" || e.CommandName == "Inactive")
        {
            Guid pid = Guid.Parse(e.CommandArgument.ToString());
            string status = e.CommandName == "Active" ? "1" : "0";
            UpdateInventoryState(pid, status);
            BindGridData();
        }
    }

    
    private void UpdateInventoryState(Guid productInventoryId, string status)
    {
        // Implement this method in Main (or create a stored proc) that updates statecode/statuscode for inventory
        objmain.stateCode_active_inactive_StockInventory(productInventoryId, status);
    }

    protected void grdInventory_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdInventory.PageIndex = e.NewPageIndex;
        BindGridData();
    }

    protected void grdInventory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblState = (Label)e.Row.FindControl("lblState");
            Button btnActive = (Button)e.Row.FindControl("btnActive");
            Button btnInactive = (Button)e.Row.FindControl("btnInactive");

            if (lblState != null && lblState.Text == "1")
            {
                if (btnActive != null) btnActive.Visible = false;
                if (btnInactive != null) btnInactive.Visible = true;
            }
            else
            {
                if (btnActive != null) btnActive.Visible = true;
                if (btnInactive != null) btnInactive.Visible = false;
            }
        }
    }

    protected void grdInventory_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        // implement if deletion needed
    }

    protected void grdInventory_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdInventory.EditIndex = e.NewEditIndex;
        BindGridData();
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        BindGridData();
    }

    protected void btnCreateInventory_Click(object sender, EventArgs e)
    {
        Response.Redirect("PurchaseInventory.aspx", false); // create page to add inventory
    }

    protected void ddlWarehouseFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridData();
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        BindGridData();
    }
}