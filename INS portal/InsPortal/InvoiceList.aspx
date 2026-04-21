<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="InvoiceList.aspx.cs" Inherits="InvoiceList" %>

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

    <!-- PAGE TITLE -->
    <div class="page-title">
        <%-- <h2><span class="fa fa-file-invoice"></span>Invoice List</h2>--%>
        <%--  <div class="btn-group pull-right">
            <asp:Button ID="btnCreateInvoice" runat="server" CssClass="btn btn-primary" Text="Create Invoice" OnClick="btnCreateInvoice_Click" />
        </div>--%>
    </div>

    <!-- PAGE CONTENT WRAPPER -->
    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">
                <div class="block">
                    <!-- optional filters or controls can go here -->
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
                                <asp:DropDownList ID="ddlAccount" runat="server" CssClass="form-control"
                                    AutoPostBack="true" Style="min-width: 180px;" OnSelectedIndexChanged="ddlAccount_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="form-group" style="margin-right: 15px;">
                                <label>Status:&nbsp;</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" Style="min-width: 120px;">
                                    <asp:ListItem Text="-- All --" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Draft" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Created" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Pending" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Paid" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Cancelled" Value="4"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="form-group" style="margin-right: 15px;">
                                <label>Invoice No:&nbsp;</label>
                                <asp:TextBox ID="txtinvno" runat="server" CssClass="form-control"
                                    placeholder="Invoice No" Style="width: 120px;"></asp:TextBox>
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
        <!-- INVOICE LIST GRID -->
        <div class="header_main">
            <h2>Invoice List</h2>
        </div>
        <div class="uploadcontent">
            <asp:GridView ID="grdInvoices" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
                OnRowCommand="grdInvoices_RowCommand" OnRowDeleting="grdInvoices_RowDeleting"
                OnRowEditing="grdInvoices_RowEditing" OnRowDataBound="grdInvoices_RowDataBound" AllowPaging="True"
                OnPageIndexChanging="grdInvoices_PageIndexChanging" PageSize="10">
                <Columns>
                    <asp:TemplateField HeaderText="Invoice Number">
                        <ItemTemplate>
                            <asp:Label ID="lblInvoiceNumber" runat="server" Text='<%# Bind("InvoiceNumber") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Name">
                        <ItemTemplate>
                            <asp:Label ID="lblName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Customer">
                        <ItemTemplate>
                            <asp:Label ID="lblCustomer" runat="server" Text='<%# Bind("AccountName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Total Amount">
                        <ItemTemplate>
                            <%--<asp:Label ID="lblTotalAmount" runat="server" Text='<%# Bind("TotalAmount", "{0:C}") %>'></asp:Label>--%>
                            <asp:Label ID="lblTotalAmount" runat="server" Text='<%# Bind("TotalAmount", "{0:N2}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Created On">
                        <ItemTemplate>
                            <asp:Label ID="lblCreatedOn" runat="server" Text='<%# Bind("CreatedOn") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("StatusCode1") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:HiddenField ID="hfState" runat="server"
                                Value='<%# Eval("StateCode") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnModify" CssClass="mainlogbtn editbtn" runat="server" CausesValidation="false"
                                Text="View" CommandArgument='<%# Bind("InvoiceId") %>' CommandName="Modify" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnActive" CssClass="mainlogbtn_active" runat="server" CausesValidation="false"
                                Text="Active" CommandName="Active" CommandArgument='<%# Bind("InvoiceId") %>' />
                            <asp:Button ID="btnInactive" CssClass="mainlogbtn_inactive" runat="server" CausesValidation="false"
                                Text="Inactive" CommandName="Inactive" CommandArgument='<%# Bind("InvoiceId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
