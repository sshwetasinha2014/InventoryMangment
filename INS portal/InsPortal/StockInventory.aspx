<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="StockInventory.aspx.cs" Inherits="StockInventory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Joli Admin - Responsive Bootstrap Admin Template</title>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link rel="icon" href="favicon.ico" type="image/x-icon" />
    <!-- CSS INCLUDE -->
    <link rel="stylesheet" type="text/css" id="theme" href="css/theme-default.css" />
    <!-- START PLUGINS -->
    <script type="text/javascript" src="js/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="js/plugins/jquery/jquery-ui.min.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap.min.js"></script>
    <!-- THIS PAGE PLUGINS -->
    <script type='text/javascript' src='js/plugins/icheck/icheck.min.js'></script>
    <script type="text/javascript" src="js/plugins/mcustomscrollbar/jquery.mCustomScrollbar.min.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap-datepicker.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap-select.js"></script>
    <!-- START TEMPLATE -->
    <script type="text/javascript" src="js/plugins.js"></script>
    <script type="text/javascript" src="js/actions.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb"></ul>

    <div class="page-title">
        <h2><span class="fa fa-database"></span>StockInventory Details</h2>
        <div class="btn-group pull-right">
            <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-default" Text="Refresh" OnClick="btnRefresh_Click" />
            <asp:Button ID="btnCreateInventory" runat="server" CssClass="btn btn-primary" Text="Create Purchase Inventory" OnClick="btnCreateInventory_Click" />
        </div>
    </div>

    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">
                <div class="block">
                    <!-- Filters: Warehouse -->
                    <div class="form-inline">
                        <label>Warehouse:&nbsp;</label>
                        <asp:DropDownList ID="ddlWarehouseFilter" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlWarehouseFilter_SelectedIndexChanged">
                            <asp:ListItem Text="All" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;&nbsp;
                        <asp:Button ID="btnFilter" runat="server" CssClass="btn btn-info" Text="Apply" OnClick="btnFilter_Click" />
                    </div>
                </div>
            </div>
        </div>

        <div class="header_main">
            <h2>StockInventory List</h2>
        </div>

        <div class="uploadcontent">
            <asp:GridView ID="grdInventory" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
                OnRowCommand="grdInventory_RowCommand" OnRowDeleting="grdInventory_RowDeleting"
                OnRowEditing="grdInventory_RowEditing"
                AllowPaging="True" OnPageIndexChanging="grdInventory_PageIndexChanging" PageSize="15">
                <Columns>


                    <%-- <asp:TemplateField HeaderText="Warehouse">
                        <ItemTemplate>
                            <asp:Label ID="lblWarehouse" runat="server" Text='<%# Eval("WarehouseName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                    <asp:TemplateField HeaderText="Product">
                        <ItemTemplate>
                            <asp:Label ID="lblProduct" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Stock Qty">
                        <ItemTemplate>
                            <asp:Label ID="lblstockqty" runat="server" Text='<%# Eval("StockQty") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Warehouse Name">
                        <ItemTemplate>
                            <asp:Label ID="lblwar" runat="server" Text='<%# Eval("Warehousename") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Modified On">
                        <ItemTemplate>
                            <asp:Label ID="lblModifiedOn" runat="server" Text='<%# Eval("ModifiedOn") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="StateCode">
                        <ItemTemplate>
                            <%-- <asp:Label ID="lblState" runat="server" Text='<%# Eval("StateCode") %>'></asp:Label>--%>
                            <asp:Label ID="lblState" runat="server"
                                Text='<%# Eval("StateCode").ToString() == "1" ? "Active" : "InActive" %>'>
                               </asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>



                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnActive" CssClass="mainlogbtn_active" runat="server" CausesValidation="false"
                                Text="Active" CommandName="Active" CommandArgument='<%# Bind("InventoryId") %>' />
                            <asp:Button ID="btnInactive" CssClass="mainlogbtn_inactive" runat="server" CausesValidation="false"
                                Text="Inactive" CommandName="Inactive" CommandArgument='<%# Bind("InventoryId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
