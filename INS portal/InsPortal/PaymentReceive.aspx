<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PaymentReceive.aspx.cs" Inherits="PaymentReceive" %>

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
    <script type="text/javascript">   
     
            function isNumberKey(evt) {
                var charCode = (evt.which) ? evt.which : evt.keyCode;
                // Allow only numbers and dot (.)
                if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode != 46)
                    return false;
                return true;
            }

        function toggleAdvanceSection() {
            var ddl = document.getElementById('<%= ddlAccount.ClientID %>');
            var advanceDiv = document.getElementById('advanceSection');

            if (ddl && ddl.value !== "" && ddl.value !== "0") {
                advanceDiv.style.display = "block";
            } else {
                advanceDiv.style.display = "none";
            }
        }

        
        window.onload = function () {
            toggleAdvanceSection();
        };

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb"></ul>

    <div class="page-title">
        <h2><span class="fa fa-money-bill"></span>Receive Payment</h2>
        <div class="btn-group pull-right">
            <asp:Button ID="btnSavePayments" runat="server" CssClass="btn btn-success" Text="Save Payments" OnClick="btnSavePayments_Click" />
            <asp:Button ID="btnClearStaged" runat="server" CssClass="btn btn-default" Text="Clear Staged" OnClick="btnClearStaged_Click" />
        </div>
    </div>

    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12 block">
                <div class="form-inline">

                    <!-- Account -->
                    <label>Account:&nbsp;</label>
                    <asp:DropDownList ID="ddlAccount" runat="server" CssClass="form-control"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlAccount_SelectedIndexChanged" onchange="toggleAdvanceSection();">
                    </asp:DropDownList>

                    &nbsp;&nbsp;

                <!-- Invoice No -->
                    <label>Invoice No:&nbsp;</label>
                    <asp:TextBox ID="txtInvoiceNo" runat="server" CssClass="form-control"
                        placeholder="Invoice No"></asp:TextBox>

                    &nbsp;&nbsp;

                <!-- From Date -->
                    <label>From Date:&nbsp;</label>

                    <asp:TextBox ID="txtFromDate" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                        oninput="this.value=this.value
.replace(/[^0-9-]/g,'')
.replace(/^(\d{4})(\d)/,'$1-$2')
.replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
.substring(0,10);"></asp:TextBox>

                    &nbsp;&nbsp;

                <!-- To Date -->
                    <label>To Date:&nbsp;</label>

                    <asp:TextBox ID="txtToDate" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                        oninput="this.value=this.value
.replace(/[^0-9-]/g,'')
.replace(/^(\d{4})(\d)/,'$1-$2')
.replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
.substring(0,10);"></asp:TextBox>

                    &nbsp;&nbsp;

                <!-- Search Button -->
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-info"
                        Text="Search Pending Invoices" OnClick="btnSearch_Click" />

                </div>
            </div>
        </div>
    </div>

    <!-- ================= ADVANCE PAYMENT OPTION (NEW - ADDED ONLY) ================= -->
    <%--   <div class="header_main">
        <h2>Advance Payment</h2>
    </div>

    <div class="uploadcontent block">
        <div class="form-inline">

            <label>Date:&nbsp;</label>
            <div class="input-group">
                <asp:TextBox ID="txtdate" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                    oninput="this.value=this.value
.replace(/[^0-9-]/g,'')
.replace(/^(\d{4})(\d)/,'$1-$2')
.replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
.substring(0,10);"></asp:TextBox>
                <span class="input-group-addon add-on"><span class="glyphicon glyphicon-calendar"></span></span>

            </div>

            &nbsp;&nbsp;

        <label>Mode:&nbsp;</label>
            <asp:DropDownList ID="ddladvancePaymentMode" runat="server" CssClass="form-control input-sm">
                <asp:ListItem Text="Cash" Value="Cash" />
                <asp:ListItem Text="Bank Transfer" Value="Bank" />
                <asp:ListItem Text="Cheque" Value="Cheque" />
                <asp:ListItem Text="Online" Value="Online" />
            </asp:DropDownList>

            &nbsp;&nbsp;

        <asp:TextBox ID="txtAdvanceReference" runat="server"
            CssClass="form-control input-sm"
            Placeholder="Reference No" />

            &nbsp;&nbsp;

        <asp:TextBox ID="txtAdvanceAmount" runat="server"
            CssClass="form-control input-sm"
            Width="100px"
            Placeholder="Amount" onkeypress="return isNumberKey(event)" />

            &nbsp;&nbsp;

        <asp:Button ID="btnAddAdvance" runat="server"
            CssClass="btn btn-primary btn-sm"
            Text="Add Advance" OnClick="btnAddAdvance_Click" />
        </div>
    </div>--%>

    <div id="advanceSection" style="display: none;">
        <div class="header_main">
            <h2>Advance Payment</h2>
        </div>

        <div class="uploadcontent block">
            <div class="form-inline">

                <label>Date:&nbsp;</label>
                <div class="input-group">
                    <asp:TextBox ID="txtdate" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                        oninput="this.value=this.value
.replace(/[^0-9-]/g,'')
.replace(/^(\d{4})(\d)/,'$1-$2')
.replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
.substring(0,10);"></asp:TextBox>
                    <span class="input-group-addon add-on">
                        <span class="glyphicon glyphicon-calendar"></span>
                    </span>
                </div>

                &nbsp;&nbsp;

            <label>Mode:&nbsp;</label>
                <asp:DropDownList ID="ddladvancePaymentMode" runat="server"
                    CssClass="form-control input-sm">
                    <asp:ListItem Text="Cash" Value="Cash" />
                    <asp:ListItem Text="Bank Transfer" Value="Bank" />
                    <asp:ListItem Text="Cheque" Value="Cheque" />
                    <asp:ListItem Text="Online" Value="Online" />
                </asp:DropDownList>

                &nbsp;&nbsp;

            <asp:TextBox ID="txtAdvanceReference" runat="server"
                CssClass="form-control input-sm"
                Placeholder="Reference No" />


                &nbsp;&nbsp;

            <asp:TextBox ID="txtAdvanceAmount" runat="server"
                CssClass="form-control input-sm"
                Width="100px"
                Placeholder="Amount" onkeypress="return isNumberKey(event)" />


                &nbsp;&nbsp;

            <asp:Button ID="btnAddAdvance" runat="server"
                  CssClass="btn btn-primary btn-sm" OnClick="btnAddAdvance_Click" Text="Add Advance"  />
       
            </div>
        </div>
    </div>


    <div class="header_main">
        <h2>Pending Invoices</h2>
    </div>
    <div class="uploadcontent block">
        <asp:GridView ID="grdPendingInvoices" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
            OnRowCommand="grdPendingInvoices_RowCommand" OnRowDataBound="grdPendingInvoices_RowDataBound"
            AllowPaging="True" PageSize="10" OnPageIndexChanging="grdPendingInvoices_PageIndexChanging">
            <Columns>
                <asp:TemplateField HeaderText="Invoice Number">
                    <ItemTemplate>
                        <asp:Label ID="lblInvNo" runat="server" Text='<%# Eval("InvoiceNumber") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Date">
                    <ItemTemplate>
                        <asp:Label ID="lblInvDate" runat="server" Text='<%# Eval("CreatedOn") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Total">
                    <ItemTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text='<%# Eval("TotalAmount", "{0:0.00}") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Received">
                    <ItemTemplate>
                        <asp:Label ID="lblReceived" runat="server" Text='<%# Eval("TotalReceived", "{0:0.00}") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <%--<asp:TemplateField HeaderText="Outstanding">
                        <ItemTemplate>
                            <asp:Label ID="lblOutstanding" runat="server"
                                Text='<%# (Convert.ToDecimal(Eval("TotalAmount")) - Convert.ToDecimal(Eval("TotalReceived"))).ToString("0.00") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Outstanding">
                    <ItemTemplate>
                        <asp:Label ID="lblOutstanding" runat="server"
                            Text='<%# GetOutstanding(Eval("TotalAmount"), Eval("TotalReceived")) %>' />
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Add Payment">
                    <ItemTemplate>
                        <div class="form-inline">
                            <asp:TextBox ID="txtPaymentDate" runat="server" CssClass="form-control input-sm" Text='<%# DateTime.Now.ToString("yyyy-MM-dd") %>' />
                            <asp:DropDownList ID="ddlPaymentMode" runat="server" CssClass="form-control input-sm">
                                <asp:ListItem Text="Cash" Value="Cash" />
                                <asp:ListItem Text="Bank Transfer" Value="Bank" />
                                <asp:ListItem Text="Cheque" Value="Cheque" />
                                <asp:ListItem Text="Online" Value="Online" />
                            </asp:DropDownList>
                            <asp:TextBox ID="txtReference" runat="server" CssClass="form-control input-sm" Placeholder="Ref" />
                            <asp:TextBox ID="txtPayAmount" runat="server" CssClass="form-control input-sm" Width="90px" />
                            <asp:Button ID="btnAddPayment" runat="server" CssClass="btn btn-primary btn-xs" Text="Add" CommandName="AddPayment" CommandArgument='<%# Eval("InvoiceId") %>' />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="btnView" runat="server" CssClass="mainlogbtn editbtn" Text="View" CommandName="View" CommandArgument='<%# Eval("InvoiceId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="header_main">
        <h2>Staged Payments (to be saved)</h2>
    </div>
    <div class="uploadcontent block">
        <asp:GridView ID="grdStagedPayments" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
            OnRowCommand="grdStagedPayments_RowCommand" ShowFooter="false">
            <Columns>
                <asp:BoundField HeaderText="Invoice Number" DataField="InvoiceNumber" />
                <asp:BoundField HeaderText="Payment Date" DataField="PaymentDate" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField HeaderText="Mode" DataField="PaymentMode" />
                <asp:BoundField HeaderText="Reference" DataField="Reference" />
                <asp:BoundField HeaderText="Amount" DataField="Amount" DataFormatString="{0:0.00}" />
                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="btnRemove" runat="server" CssClass="btn btn-danger btn-xs" Text="Remove" CommandName="RemoveStaged" CommandArgument='<%# Container.DataItemIndex %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                </Columns>
            </asp:GridView>
    </div>

</asp:Content>
