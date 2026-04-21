<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/MasterPage.master"
    CodeFile="AccountLedger.aspx.cs"
    Inherits="AccountLedger" %>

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
    <script type="text/javascript" src="js/plugins.js"></script>
    <script type="text/javascript" src="js/actions.js"></script>
    <script type="text/javascript">
        $(function () {

            $('.datepicker').datepicker({
                format: 'yyyy-mm-dd',
                autoclose: true,
                todayHighlight: true
            });
        });
        function validateDates() {

            var fromDate = document.getElementById('<%= txtFromDate.ClientID %>').value;
            var toDate = document.getElementById('<%= txtToDate.ClientID %>').value;

            if (fromDate !== "" && toDate !== "") {
                var f = new Date(fromDate);
                var t = new Date(toDate);

                if (f > t) {
                    alert("From Date cannot be greater than To Date");
                    return false;
                }
            }
            return true;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-title">
        <h2><span class="fa fa-book"></span>Account Ledger</h2>
    </div>

    <div class="page-content-wrap">

        <!-- SEARCH PANEL -->
        <div class="row">
            <div class="col-md-12 block">
                <div class="form-inline">

                    <label>Account:&nbsp;</label>
                    <asp:DropDownList ID="ddlAccount" runat="server"
                        CssClass="form-control">
                        <asp:ListItem Text="-- Select Account --" Value="0" />
                    </asp:DropDownList>

                    &nbsp;&nbsp;
                    <label>From Date:&nbsp;</label>
                    <asp:TextBox ID="txtFromDate" runat="server" placeholder="yyyy-mm-dd"
                        CssClass="form-control datepicker" Width="120px" oninput="this.value=this.value
.replace(/[^0-9-]/g,'')
.replace(/^(\d{4})(\d)/,'$1-$2')
.replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
.substring(0,10);" />

                    &nbsp;&nbsp;
                    <label>To Date:&nbsp;</label>
                    <asp:TextBox ID="txtToDate" runat="server" placeholder="yyyy-mm-dd"
                        CssClass="form-control datepicker" Width="120px" oninput="this.value=this.value
.replace(/[^0-9-]/g,'')
.replace(/^(\d{4})(\d)/,'$1-$2')
.replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
.substring(0,10);" />

                    &nbsp;&nbsp;
                  <asp:Button ID="btnSearch" runat="server"
                      CssClass="btn btn-info"
                      Text="Search"
                      OnClick="btnSearch_Click"
                      OnClientClick="return validateDates();" />
                </div>
            </div>
        </div>

        <!-- SUMMARY PANEL -->
        <div class="row">
            <div class="col-md-12">
                <div class="panel panel-default">
                    <div class="panel-body text-center">
                        <div class="col-md-3">
                            <h4>Total Advance Amount</h4>
                            <asp:Label ID="lbltam" runat="server"
                                CssClass="label label-success"
                                Style="font-size: 18px; padding: 10px 20px;" />
                        </div>
                        <div class="col-md-3">
                            <h4>Total Invoice Amount</h4>
                            <asp:Label ID="lblTotalInvoice" runat="server"
                                CssClass="label label-primary"
                                Style="font-size: 18px; padding: 10px 20px;" />
                        </div>

                        <div class="col-md-3">
                            <h4>Total Payment Received</h4>
                            <asp:Label ID="lblTotalPaid" runat="server"
                                CssClass="label label-success"
                                Style="font-size: 18px; padding: 10px 20px;" />
                        </div>

                        <div class="col-md-3">
                            <h4>Total Outstanding</h4>
                            <asp:Label ID="lblTotalOutstanding" runat="server"
                                CssClass="label label-danger"
                                Style="font-size: 18px; padding: 10px 20px;" />
                        </div>

                    </div>
                </div>
            </div>
        </div>

        <!-- LEDGER GRID -->
        <div class="header_main">
            <h2>Ledger Details</h2>
        </div>

        <div class="uploadcontent block">
           <asp:GridView ID="grdLedger" runat="server"
    AutoGenerateColumns="False"
    CssClass="grdcss"
    AllowPaging="true"
    PageSize="15"    OnPageIndexChanging="grdLedger_PageIndexChanging">

    <Columns>

     
        <asp:TemplateField HeaderText="Type">
            <ItemTemplate>
                <asp:Label runat="server"
                    Text='<%# Eval("InvoiceId") == DBNull.Value ? "Advance" : "Invoice" %>'
                    CssClass='<%# Eval("InvoiceId") == DBNull.Value 
                        ? "label label-info" 
                        : "label label-default" %>' />
            </ItemTemplate>
        </asp:TemplateField>

        
        <asp:TemplateField HeaderText="Invoice No">
            <ItemTemplate>
                <asp:Label runat="server"
                    Text='<%# Eval("InvoiceNumber") == DBNull.Value 
                        ? "-" 
                        : Eval("InvoiceNumber") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Invoice Date">
            <ItemTemplate>
                <asp:Label runat="server"
                    Text='<%# Eval("InvoiceDate") == DBNull.Value 
                        ? "-" 
                        : Convert.ToDateTime(Eval("InvoiceDate")).ToString("yyyy-MM-dd") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Payment Mode">
    <ItemTemplate>
        <asp:Label runat="server" 
            Text='<%# Eval("PaymentMode") == DBNull.Value || string.IsNullOrEmpty(Eval("PaymentMode").ToString()) 
                ? "N/A" 
                : Eval("PaymentMode") %>' />
    </ItemTemplate>
</asp:TemplateField>
     
        <asp:TemplateField HeaderText="Total Amount">
            <ItemTemplate>
                <asp:Label runat="server"
                    Text='<%# Eval("TotalAmount") == DBNull.Value 
                        ? "0.00" 
                        : Convert.ToDecimal(Eval("TotalAmount")).ToString("0.00") %>' />
            </ItemTemplate>
        </asp:TemplateField>

      
        <asp:TemplateField HeaderText="Payment Amount">
            <ItemTemplate>
                <asp:Label runat="server"
                    Text='<%# Convert.ToDecimal(Eval("PaidAmount")).ToString("0.00") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Outstanding">
            <ItemTemplate>
                <asp:Label runat="server"
                    Text='<%# Eval("Balance") == DBNull.Value 
                        ? "0.00" 
                        : Convert.ToDecimal(Eval("Balance")).ToString("0.00") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
                <asp:Label runat="server"
                    Text='<%# Eval("InvoiceId") == DBNull.Value 
                        ? "Advance Received" 
                        : Eval("InvoiceStatus") %>'
                    CssClass='<%# Eval("InvoiceId") == DBNull.Value 
                        ? "label label-primary" 
                        : Eval("InvoiceStatus").ToString()=="Paid" 
                            ? "label label-success" 
                            : "label label-warning" %>' />
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>
        </div>

    </div>
</asp:Content>
