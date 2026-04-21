<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderList.aspx.cs" Inherits="OrderList" %>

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
        <h2><span class="fa fa-building"></span>Order List</h2>
        <!-- ✅ Create Order Button -->
        <div class="btn-group pull-right">
            <asp:Button ID="btnCreateOrder" runat="server" CssClass="btn btn-primary" Text="Create Order" OnClick="btnCreateOrder_Click" />
        </div>
    </div>

    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">
                <div class="block">
                    <div class="form-inline">

                        <div class="form-group" style="margin-right: 15px;">
                            <label>Account:&nbsp;</label>
                            <asp:DropDownList ID="ddlAccount" runat="server" CssClass="form-control"
                                AutoPostBack="true" Style="min-width: 180px;" OnSelectedIndexChanged="ddlAccount_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>

                        <div class="form-group" style="margin-right: 15px;">
                            <label>Status:&nbsp;</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" Style="min-width: 120px;">
                                <asp:ListItem Text="-- All --" Value=""></asp:ListItem>
                                <asp:ListItem Text="New" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Invoiced" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Pending" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Processing" Value="4"></asp:ListItem>
                                <asp:ListItem Text="Shipped" Value="5"></asp:ListItem>
                                <asp:ListItem Text="Delivered" Value="7"></asp:ListItem>
                                <asp:ListItem Text="Cancelled" Value="8"></asp:ListItem>
                                <asp:ListItem Text="On Hold" Value="9"></asp:ListItem>
                                <asp:ListItem Text="Completed" Value="10"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="form-group" style="margin-right: 15px;">
                            <label>Order No:&nbsp;</label>
                            <asp:TextBox ID="txtorderno" runat="server" CssClass="form-control"
                                placeholder="Order No" Style="width: 120px;"></asp:TextBox>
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
        <h2>Order List</h2>
    </div>
    <div class="uploadcontent">
        <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
            OnRowCommand="grd_RowCommand" OnRowDeleting="grd_RowDeleting"
            OnRowEditing="grd_RowEditing" OnRowDataBound="grd_RowDataBound" PageSize="10" OnPageIndexChanging="grd_PageIndexChanging">

            <Columns>
                <asp:TemplateField HeaderText="Order Number">
                    <ItemTemplate>
                        <asp:Label ID="lblOrderNumber" runat="server" Text='<%# Bind("OrderNumber") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Name">
                    <ItemTemplate>
                        <asp:Label ID="lblName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Account Code">
                    <ItemTemplate>
                        <asp:Label ID="lblAccountCode" runat="server" Text='<%# Bind("AccountCode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Account Name">
                    <ItemTemplate>
                        <asp:Label ID="lblAccountName" runat="server" Text='<%# Bind("AccountName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Account Type">
                    <ItemTemplate>
                        <asp:Label ID="lblAccountType" runat="server" Text='<%# Bind("AccountType") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CreatedOn">
                    <ItemTemplate>
                        <asp:HyperLink ID="lblCreatedOn" runat="server" Text='<%# Bind("CreatedOn") %>'></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblStateCode" runat="server" Text='<%# Bind("StatusCode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:HiddenField ID="hfState" runat="server"
                            Value='<%# Eval("StateCodedata") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="btnModify" CssClass="mainlogbtn editbtn" runat="server" CausesValidation="false"
                            Text="Modify" CommandArgument='<%# Bind("OrderId") %>' CommandName="Modify" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="btnActive" CssClass="mainlogbtn_active" runat="server" CausesValidation="false"
                            Text="Active" CommandName="Active" CommandArgument='<%# Bind("OrderId") %>' />
                        <asp:Button ID="btnInactive" CssClass="mainlogbtn_inactive" runat="server" CausesValidation="false"
                            Text="Inactive" CommandName="Inactive" CommandArgument='<%# Bind("OrderId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>



