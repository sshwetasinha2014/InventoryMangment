<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ProductInventoryList.aspx.cs" Inherits="ProductInventoryList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
        <h2><span class="fa fa-database"></span>Inventory Details</h2>
        <div class="btn-group pull-right">
            <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-default" Text="Refresh" OnClick="btnRefresh_Click" />
            <asp:Button ID="btnCreateInventory" runat="server" CssClass="btn btn-primary" Text="Create Order" OnClick="btnCreateInventory_Click" />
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
            <h2>Inventory List</h2>
        </div>

        <div class="uploadcontent">
            <asp:GridView ID="grdInventory" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
                OnRowCommand="grdInventory_RowCommand" OnRowDeleting="grdInventory_RowDeleting"
                OnRowEditing="grdInventory_RowEditing" OnRowDataBound="grdInventory_RowDataBound"
                AllowPaging="True" OnPageIndexChanging="grdInventory_PageIndexChanging" PageSize="15">
                <Columns>
                    <asp:TemplateField HeaderText="Record">
                        <ItemTemplate>
                            <asp:Label ID="lblName" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                   <%-- <asp:TemplateField HeaderText="Warehouse">
                        <ItemTemplate>
                            <asp:Label ID="lblWarehouse" runat="server" Text='<%# Eval("WarehouseName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                   <%-- <asp:TemplateField HeaderText="Product">
                        <ItemTemplate>
                            <asp:Label ID="lblProduct" runat="server" Text='<%# Eval("ProductName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                    <asp:TemplateField HeaderText="Qty On Hand">
                        <ItemTemplate>
                            <asp:Label ID="lblQty" runat="server" Text='<%# Eval("QuantityOnHand") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                   <%-- <asp:TemplateField HeaderText="Owner">
                        <ItemTemplate>
                            <asp:Label ID="lblOwner" runat="server" Text='<%# Eval("OwnerName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                    <asp:TemplateField HeaderText="Modified On">
                        <ItemTemplate>
                            <asp:Label ID="lblModifiedOn" runat="server" Text='<%# Eval("ModifiedOn") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="StateCode">
                        <ItemTemplate>
                            <asp:Label ID="lblState" runat="server" Text='<%# Eval("StateCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                  <%--  <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnView" runat="server" CssClass="mainlogbtn editbtn" CausesValidation="false"
                                Text="View" CommandArgument='<%# Eval("ProductInventoryId") %>' CommandName="View" />
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnActive" runat="server" CssClass="mainlogbtn_active" CausesValidation="false"
                                Text="Active" CommandName="Activate" CommandArgument='<%# Eval("ProductInventoryId") %>' />
                            <asp:Button ID="btnInactive" runat="server" CssClass="mainlogbtn_inactive" CausesValidation="false"
                                Text="Inactive" CommandName="Deactivate" CommandArgument='<%# Eval("ProductInventoryId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
