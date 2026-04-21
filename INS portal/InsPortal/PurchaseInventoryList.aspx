<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="PurchaseInventoryList.aspx.cs" Inherits="PurchaseInventoryList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Joli Admin - Responsive Bootstrap Admin Template</title>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link rel="icon" href="favicon.ico" type="image/x-icon" />
    <!-- END META SECTION -->

    <!-- CSS INCLUDE -->
    <link rel="stylesheet" type="text/css" id="theme" href="css/theme-default.css" />
    <!-- EOF CSS INCLUDE -->
    <!-- START PLUGINS -->
    <script type="text/javascript" src="js/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="js/plugins/jquery/jquery-ui.min.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap.min.js"></script>
    <!-- END PLUGINS -->

    <!-- THIS PAGE PLUGINS -->
    <script type='text/javascript' src='js/plugins/icheck/icheck.min.js'></script>
    <script type="text/javascript" src="js/plugins/mcustomscrollbar/jquery.mCustomScrollbar.min.js"></script>

    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap-datepicker.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap-timepicker.min.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap-colorpicker.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap-file-input.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap-select.js"></script>
    <script type="text/javascript" src="js/plugins/tagsinput/jquery.tagsinput.min.js"></script>
    <!-- END THIS PAGE PLUGINS -->
    <!-- START TEMPLATE -->
    <script type="text/javascript" src="js/plugins.js"></script>
    <script type="text/javascript" src="js/actions.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb"></ul>

    <!-- PAGE TITLE -->
    <div class="page-title">
        <h2><span class="fa fa-building"></span>Purchase List</h2>
        <!-- ✅ Create Order Button -->
        <div class="btn-group pull-right">
            <asp:Button ID="btnCreateOrder" runat="server" CssClass="btn btn-primary" Text="Create Purchase Inventory" OnClick="btnCreateOrder_Click" />
        </div>
    </div>

    <!-- PAGE CONTENT WRAPPER -->
    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">
                <div class="block">
                </div>
            </div>
        </div>
                <div class="page-content-wrap">
    <div class="row">
        <div class="col-md-12">
            <div class="block">
                <div class="form-inline">

                    <div class="form-group" style="margin-right: 15px;">
                        <label>Account:&nbsp;</label>
                          <asp:DropDownList ID = "ddlAccount" runat="server" CssClass="form-control"
      AutoPostBack="true" Style="min-width: 180px;"  OnSelectedIndexChanged="ddlAccount_SelectedIndexChanged">
  </asp:DropDownList>
                    </div>

                    <div class="form-group" style="margin-right: 15px;">
                        <label>Status:&nbsp;</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" Style="min-width: 120px;">
                            <asp:ListItem Text="-- All --" Value=""></asp:ListItem>
                            <asp:ListItem Text="Draft" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Approved" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Received" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="4"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="form-group" style="margin-right: 15px;">
                        <label>Purchase No:&nbsp;</label>
                        <asp:TextBox ID="txtpurchaseno" runat="server" CssClass="form-control"
                            placeholder="Purchase No" Style="width: 120px;"></asp:TextBox>
                    </div>

                    <div class="form-group" style="margin-right: 15px;">
                        <label>From:&nbsp;</label>
                        <asp:TextBox ID="txtFromDate" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                            Style="width: 110px;" oninput="this.value=this.value.replace(/[^0-9-]/g,'').replace(/^(\d{4})(\d)/,'$1-$2').replace(/^(\d{4}-\d{2})(\d)/,'$1-$2').substring(0,10);"></asp:TextBox>
                    </div>

                    <div class="form-group" style="margin-right: 15px;">
                        <label>To:&nbsp;</label>
                        <asp:TextBox ID="txtToDate" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                            Style="width: 110px;" oninput="this.value=this.value.replace(/[^0-9-9-]/g,'').replace(/^(\d{4})(\d)/,'$1-$2').replace(/^(\d{4}-\d{2})(\d)/,'$1-$2').substring(0,10);"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-info" Text="Search Orders" OnClick="btnSearch_Click" />

                </div>
            </div>
        </div>
    </div>
</div>

        <!-- ACCOUNT LIST GRID -->
        <div class="header_main">
            <h2>Purchase Inventory List</h2>
        </div>
        <div class="uploadcontent">
            <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
                OnRowCommand="grd_RowCommand" OnRowDeleting="grd_RowDeleting"
                OnRowEditing="grd_RowEditing" AllowPaging="True" OnRowDataBound="grd_RowDataBound"
                OnPageIndexChanging="grd_PageIndexChanging" PageSize="10">

                <Columns>
                    <asp:TemplateField HeaderText="Purchase Number">
                        <ItemTemplate>
                            <asp:Label ID="lblPurchaseNumber" runat="server" Text='<%# Bind("PurchaseNumber") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Account Code">
                        <ItemTemplate>
                            <asp:Label ID="lblAccountCode" runat="server" Text='<%# Bind("Accountcode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Account Name">
                        <ItemTemplate>
                            <asp:Label ID="lblAccountName" runat="server" Text='<%# Bind("SupplierName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Account Type">
                        <ItemTemplate>
                            <asp:Label ID="lblAccountType" runat="server" Text='<%# Bind("AccountType") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Warehouse Code">
                        <ItemTemplate>
                            <asp:Label ID="lblWarehouseCode" runat="server" Text='<%# Bind("WarehouseCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Warehouse CNameode">
                        <ItemTemplate>
                            <asp:Label ID="lblWarehouseName" runat="server" Text='<%# Bind("warehousename") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="PurchaseDate">
                        <ItemTemplate>
                            <asp:HyperLink ID="lbPurchaseDate" runat="server" Text='<%# Bind("PurchaseDate") %>'></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatusCode" runat="server" Text='<%# Bind("StatusCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="State Code">
                        <ItemTemplate>
                            <asp:Label ID="lblStateCode" runat="server" Text='<%# Bind("StateCode") %>'></asp:Label>
                            </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnModify" CssClass="mainlogbtn editbtn" runat="server" CausesValidation="false"
                                Text="Modify" CommandArgument='<%# Bind("PurchaseId") %>' CommandName="Modify" />
                        </ItemTemplate>
                    </asp:TemplateField>
                   

                      <asp:TemplateField ShowHeader="False">

      <ItemTemplate>
          <asp:Button ID="btnactive" CssClass="mainlogbtn_active" CausesValidation="false" CommandName="Active"
              runat="server" CommandArgument='<%# Bind("PurchaseId")%>' Text="Active"></asp:Button>


          <asp:Button ID="btninactive" CssClass="mainlogbtn_inactive" CausesValidation="false" CommandName="Inactive"
              runat="server" CommandArgument='<%# Bind("PurchaseId")%>' Text="Inactive"></asp:Button>

      </ItemTemplate>
  </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </div>
        </div>
</asp:Content>
