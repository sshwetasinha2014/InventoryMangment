<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="ProductionIssueList.aspx.cs" Inherits="ProductionIssueList" %>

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
        <h2><span class="fa fa-building"></span>Assembly Issue List</h2>
        <!-- ✅ Create Order Button -->
        <div class="btn-group pull-right">
            <asp:Button ID="btnCreateOrder" runat="server" CssClass="btn btn-primary" Text="Create Production Issue" OnClick="btnCreate_Click" />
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
                                <label>Warhouse:&nbsp;</label>
                                <asp:DropDownList ID="ddlWarehouseFilter" runat="server" CssClass="form-control"
                                    AutoPostBack="true" Style="min-width: 180px;" OnSelectedIndexChanged="ddlWarehouseFilter_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>



                            <div class="form-group" style="margin-right: 15px;">
                                <label>Issue No:&nbsp;</label>
                                <asp:TextBox ID="txtissueno" runat="server" CssClass="form-control"
                                    placeholder="Issue No" Style="width: 120px;"></asp:TextBox>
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
            <h2>Inventory  To Production List</h2>
        </div>
        <div class="uploadcontent">
            <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
                OnRowCommand="grd_RowCommand" OnRowDeleting="grd_RowDeleting" OnRowDataBound="grd_RowDataBound"
                OnRowEditing="grd_RowEditing" AllowPaging="True"
                OnPageIndexChanging="grd_PageIndexChanging" PageSize="10">

                <Columns>
                    <asp:TemplateField HeaderText="Issue Number">
                        <ItemTemplate>
                            <asp:Label ID="lblIssueNumber" runat="server" Text='<%# Bind("IssueNumber") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Warehouse Code">
                        <ItemTemplate>
                            <asp:Label ID="lblWarehouseCode" runat="server" Text='<%# Bind("WarehouseCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Warehouse CNameode">
                        <ItemTemplate>
                            <asp:Label ID="lblWarehouseName" runat="server" Text='<%# Bind("WarehouseName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Issue Date">
                        <ItemTemplate>
                            <asp:HyperLink ID="lblissuedate" runat="server" Text='<%# Bind("IssueDate") %>'></asp:HyperLink>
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
                                Text="Modify" CommandArgument='<%# Bind("ProductionIssueId") %>' CommandName="Modify" />
                        </ItemTemplate>
                    </asp:TemplateField>
                 <%--   <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnToggle" runat="server" CssClass="mainlogbtn_active"
                                Text='<%# Eval("StateCode").ToString() == "1" ? "Active" : "Inactive" %>'
                                CommandName="Toggle"
                                CommandArgument='<%# Bind("ProductionIssueId") %>'
                                OnCommand="btnToggle_Command" />
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                    <asp:TemplateField ShowHeader="False">

                        <ItemTemplate>
                            <asp:Button ID="btnactive" CssClass="mainlogbtn_active" CausesValidation="false" CommandName="Active"
                                runat="server" CommandArgument='<%# Bind("ProductionIssueId")%>' Text="Active"></asp:Button>


                            <asp:Button ID="btninactive" CssClass="mainlogbtn_inactive" CausesValidation="false" CommandName="Inactive"
                                runat="server" CommandArgument='<%# Bind("ProductionIssueId")%>' Text="Inactive"></asp:Button>

                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
