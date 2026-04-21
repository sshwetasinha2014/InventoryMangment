<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/MasterPage.master" CodeFile="ViewPayments.aspx.cs" Inherits="ViewPayments" %>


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
        function printInvoice() {
            var printContents = document.getElementById('divInvoicePrintable').innerHTML;
            var w = window.open('', '', 'height=800,width=1000');
            w.document.write('<html><head><title>Invoice</title>');
            w.document.write('<link rel="stylesheet" href="css/theme-default.css" type="text/css" />');
            w.document.write('<style>body{font-family: Arial, Helvetica, sans-serif; padding:20px;} table{width:100%;border-collapse:collapse;} table th, table td{padding:8px;border:1px solid #ddd;text-align:left;} .no-border{border:none !important;}</style>');
            w.document.write('</head><body>');
            w.document.write(printContents);
            w.document.write('</body></html>');
            w.document.close();
            w.focus();
            w.print();
            w.close();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb"></ul>

    <div class="page-title">
        <h2><span class="fa fa-file-invoice"></span> Payment Details</h2>
        <div class="btn-group pull-right">
            <%--<asp:Button ID="btnPrint" runat="server" CssClass="btn btn-primary" Text="Print Invoice" OnClientClick="printInvoice(); return false;" />
            &nbsp;
            <asp:Button ID="btnExportPdf" runat="server" CssClass="btn btn-success" Text="Export PDF" />
            &nbsp;--%>
            <asp:Button ID="btnBack" runat="server" CssClass="btn btn-default" Text="Back to List" OnClick="btnBack_Click" />
        </div>
    </div>

    <div class="page-content-wrap">
        <!-- MAKE PRINTABLE DIV SERVER-SIDE -->
        <div id="divInvoicePrintable" runat="server">
            <!-- Header / basic info -->
           

            <!-- Invoice lines -->
            <div class="panel">
               
                <div class="panel-body">
                    <table id="tblInvoiceLines" class="table table-bordered table-striped">
                        <thead>
                            <tr>
                                <th style="width:5%;">#</th>
                                <th style="width:30%;">Invoice</th>
                                <th style="width:10%;">Payment Date</th>
                                 <th style="width:10%;">Mode Of Payment</th>
                                 <th style="width:10%;">Payment Status</th>
                                <th style="width:10%;">Total</th>
                                <th style="width:10%;">Received</th>
                                <th style="width:10%;">Outstanding</th>
                              
                            </tr>
                        </thead>
                        <tbody id="tblInvoiceBody" runat="server">
                            <!-- server-side populated -->
                        </tbody>
                        <tfoot>
                           
                        </tfoot>
                    </table>
                </div>
            </div>
        </div> <!-- printable div end -->
    </div>
</asp:Content>
