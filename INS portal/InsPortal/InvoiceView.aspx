<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="InvoiceView.aspx.cs" Inherits="InvoiceView" %>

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
        <%--  function printInvoice() {
           
            var printContents = document.getElementById('<%= divInvoicePrintable.ClientID %>').innerHTML;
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
        }--%>
        <%--  var isPrinting = false;
        function printInvoice() {
            if (typeof isPrinting !== 'undefined' && isPrinting) return false;
            isPrinting = true;

            // --- DATA EXTRACTION ---
            var invNo = document.querySelector('[id*="txtInvoiceNumber"]')?.value || "N/A";
            var invDate = document.querySelector('[id*="txtCreatedOn"]')?.value || "N/A";
            var accName = document.querySelector('[id*="txtAccount"]')?.value || "BYDLD Group Ltd.";

            // Address extraction
            var billToFull = document.querySelector('[id*="txtBillToAddress"]')?.value || "N/A";
            var shipToFull = document.querySelector('[id*="txtShipToAddress"]')?.value || "N/A";
            // Table extraction (Sirf line items wala table lena hai)
            var tableElement = document.querySelector('.invoice-table-container table') || document.querySelector('#<%= divInvoicePrintable.ClientID %> table');
           var tableRows = tableElement ? tableElement.innerHTML : "";

           var w = window.open('', '', 'height=900,width=1050');
           w.document.write('<html><head><title>Tax Invoice</title>');

           w.document.write('<style>' +
               '* { box-sizing: border-box; -webkit-print-color-adjust: exact; }' +
               'body { font-family: Arial, sans-serif; margin: 0; padding: 20px; font-size: 11px; }' +
               '.outer-border { border: 2px solid #000; width: 100%; border-collapse: collapse; }' +
               '.border-td { border: 1px solid #000; padding: 10px; vertical-align: top; }' +
               '.bold { font-weight: bold; }' +
               '.header-box { width: 100%; border-collapse: collapse; margin-top: 5px; }' +
               '.header-box td { border: 1px solid #000; padding: 5px; }' +
               '.item-table { width: 100%; border-collapse: collapse; margin-top: -1px; }' +
               '.item-table th { border: 1px solid #000; background: #fff; padding: 8px; text-align: left; }' +
               '.item-table td { border: 1px solid #000; padding: 8px; height: 30px; }' +
               '.total-section td { text-align: right; padding: 5px 15px; font-weight: bold; border: 1px solid #000; }' +
               '</style>');

           w.document.write('</head><body>');
           w.document.write('<table class="outer-border">');

           // SECTION 1: TOP HEADER
           w.document.write('<tr>' +
               '<td class="border-td" style="width:55%;">' +
               '<div class="bold" style="font-size:14px;">' + accName + '</div>' +
               '<div>2nd and 3rd Floor, Plot No. 48, opp. EPF Regional Office, Sector 44, NOIDA, UP - 201301</div>' +
               '<div><span class="bold">PHONE :</span> 9877890006</div>' +
               '<div><span class="bold">Email :</span> byld@gmail.com</div>' +
               '</td>' +
               '<td class="border-td" style="width:45%; background:#f9f9f9;">' +
               '<div class="bold" style="font-size:13px; border-bottom:1px solid #000; padding-bottom:5px;">TAX INVOICE <span style="float:right; font-weight:normal; font-size:9px;">(ASSESSEE COPY)</span></div>' +
               '<table class="header-box">' +
               '<tr><td class="bold">INVOICE NO</td><td>: ' + invNo + '</td></tr>' +
               '<tr><td class="bold">DATE</td><td>: ' + invDate + '</td></tr>' +
               '<tr><td class="bold">PAGE NO</td><td>: 1</td></tr>' +
               '</table>' +
               '<div style="margin-top:5px; font-size:10px;">' +
               '<div><span class="bold">PLACE OF SUPPLY :</span> Gujarat (24)</div>' +
               '<div><span class="bold">Reverse Charge :</span> NO</div>' +
               '</div>' +
               '</td>' +
               '</tr>');

           // SECTION 2: BILL TO & SHIP TO
           w.document.write('<tr>' +
               '<td class="border-td"><div class="bold">BILL TO</div>' + billToFull + '</td>' +
               '<td class="border-td"><div class="bold">SHIP TO</div>' + shipToFull + '</td>' +
               '</tr>');

           // SECTION 3: ITEMS TABLE (Clean Structure)
           w.document.write('<tr><td colspan="2" style="padding:0;">' +
               '<table class="item-table">' +
               '<thead><tr>' +
               '<th>#</th><th>Product</th><th>Qty</th><th>Unit Price</th><th>Discount</th><th>Tax</th><th>Total</th>' +
               '</tr></thead>' +
               '<tbody>');

           // Yahan sirf table ke rows aayenge, extra heading nahi
           w.document.write(tableRows || '<tr><td colspan="7" style="text-align:center;">No Data</td></tr>');

           w.document.write('</tbody>');

           // SECTION 4: TOTALS
           w.document.write('<tr class="total-section"><td colspan="6">Sub Total</td><td>1,000.00</td></tr>' +
               '<tr class="total-section"><td colspan="6">IGST (18%)</td><td>180.00</td></tr>' +
               '<tr class="total-section"><td colspan="6">Grand Total</td><td>₹1,180.00</td></tr>');

           w.document.write('</table></td></tr>');

           // SECTION 5: BANK DETAILS
           w.document.write('<tr><td colspan="2" class="border-td">' +
               '<div class="bold">BANK DETAILS</div>' +
               'Bank: Axis Bank | <span class="bold">A/C No:</span> 924030012750166 | <span class="bold">IFSC:</span> UTIB0003981' +
               '</td></tr>');

           w.document.write('</table></body></html>');
           w.document.close();

           setTimeout(function () {
               w.focus();
               w.print();
               w.close();
               isPrinting = false;
           }, 700);

           return false;
       }--%>
        var isPrinting = false;

        function printInvoice() {
            if (isPrinting) return false;
            isPrinting = true;

            // BASIC DETAILS
            var invNo = document.querySelector('[id*="txtInvoiceNumber"]')?.value || "";
            var invDate = document.querySelector('[id*="txtCreatedOn"]')?.value || "";
            var accName = document.querySelector('[id*="txtAccount"]')?.value || "";


            // BILL TO
            var billName = document.querySelector('[id*="txtBillToName"]')?.value || "";
            var billLine1 = document.querySelector('[id*="txtBillToLine1"]')?.value || "";
            var billCity = document.querySelector('[id*="txtBillToCityState"]')?.value || "";
            var billCountry = document.querySelector('[id*="txtBillToCountryPostal"]')?.value || "";
            var billPhone = document.querySelector('[id*="txtBillToTelephone"]')?.value || "";

            var billToFull = billName + "<br>" + billLine1 + "<br>" + billCity + "<br>" + billCountry + "<br>Ph: " + billPhone;

            // SHIP TO
            var shipName = document.querySelector('[id*="txtShipToName"]')?.value || "";
            var shipLine1 = document.querySelector('[id*="txtShipToLine1"]')?.value || "";
            var shipCity = document.querySelector('[id*="txtShipToCityState"]')?.value || "";
            var shipCountry = document.querySelector('[id*="txtShipToCountryPostal"]')?.value || "";
            var shipPhone = document.querySelector('[id*="txtShipToTelephone"]')?.value || "";

            var shipToFull = shipName + "<br>" + shipLine1 + "<br>" + shipCity + "<br>" + shipCountry + "<br>Ph: " + shipPhone;

            // TOTALS
            var grandTotal = document.querySelector('[id*="lblGrandTotal"]')?.innerText || "0.00";
            var totalTax = document.querySelector('[id*="txtTotalTax"]')?.value || "0.00";
            var subTotal = document.querySelector('[id*="txtTotalAmount"]')?.value || "0.00";

            // TABLE ROWS
            var table = document.querySelector('#tblInvoiceLines tbody');
            var tableRows = table ? table.innerHTML : "";

            var w = window.open('', '', 'height=900,width=1050');
            w.document.write('<html><head><title>Tax Invoice</title>');

            w.document.write('<style>' +
                '* { box-sizing: border-box; }' +
                'body { font-family: Arial; padding: 20px; font-size: 11px; }' +
                '.outer-border { border: 2px solid #000; width: 100%; border-collapse: collapse; }' +
                '.border-td { border: 1px solid #000; padding: 10px; vertical-align: top; }' +
                '.bold { font-weight: bold; }' +
                '.item-table { width: 100%; border-collapse: collapse; }' +
                '.item-table th, .item-table td { border: 1px solid #000; padding: 8px; }' +
                '.total-section td { text-align: right; font-weight: bold; border: 1px solid #000; padding: 6px; }' +
                '</style>');

            w.document.write('</head><body>');
            w.document.write('<table class="outer-border">');

            // HEADER
            w.document.write('<tr>' +
                '<td class="border-td" style="width:55%;">' +
                '<div class="bold" style="font-size:14px;">' + accName + '</div>' +
                '</td>' +
                '<td class="border-td" style="width:45%;">' +
                '<div class="bold">TAX INVOICE</div>' +
                '<div>Invoice No : ' + invNo + '</div>' +
                '<div>Date : ' + invDate + '</div>' +
                '</td>' +
                '</tr>');

            // BILL / SHIP
            w.document.write('<tr>' +
                '<td class="border-td"><div class="bold">BILL TO</div>' + billToFull + '</td>' +
                '<td class="border-td"><div class="bold">SHIP TO</div>' + shipToFull + '</td>' +
                '</tr>');

            // ITEMS
            w.document.write('<tr><td colspan="2" style="padding:0;">' +
                '<table class="item-table">' +
                '<thead><tr>' +
                '<th>#</th><th>Product</th><th>Qty</th><th>Unit Price</th><th>Discount</th><th>Tax</th><th>Total</th>' +
                '</tr></thead>' +
                '<tbody>' + tableRows + '</tbody>');

            // TOTALS (DYNAMIC)
            w.document.write('<tr class="total-section"><td colspan="6">Sub Total</td><td>' + subTotal + '</td></tr>');
            w.document.write('<tr class="total-section"><td colspan="6">Total Tax</td><td>' + totalTax + '</td></tr>');
            w.document.write('<tr class="total-section"><td colspan="6">Grand Total</td><td>' + grandTotal + '</td></tr>');

            w.document.write('</table></td></tr>');
            w.document.write('</table></body></html>');
            w.document.close();

            setTimeout(function () {
                w.print();
                w.close();
                isPrinting = false;
            }, 500);

            return false;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb"></ul>

    <div class="page-title">
        <h2><span class="fa fa-file-invoice"></span> Invoice Details</h2>
        <div class="btn-group pull-right">
            <asp:Button ID="btnPrint" runat="server" CssClass="btn btn-primary" Text="Print Invoice" OnClientClick="return printInvoice();" />
            &nbsp;
            <asp:Button ID="btnExportPdf" runat="server" CssClass="btn btn-success" Text="Export PDF" OnClick="btnExportPdf_Click" />
            &nbsp;
            <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger" Text="Cancel Invoice" OnClick="btnCancel_Click"  />
             &nbsp;
            <asp:Button ID="btnBack" runat="server" CssClass="btn btn-default" Text="Back to List" OnClick="btnBack_Click" />
        </div>
    </div>

    <div class="page-content-wrap">
        <!-- MAKE PRINTABLE DIV SERVER-SIDE -->
        <div id="divInvoicePrintable" runat="server">
            <!-- Header / basic info -->
            <div class="panel">
                <h4>INVOICE DETAILS</h4>
                <div class="row">
                    <div class="col-md-4">
                        <label>Invoice Number :</label>
                        <asp:TextBox ID="txtInvoiceNumber" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-4">
                        <label>Invoice Name :</label>
                        <asp:TextBox ID="txtInvoiceName" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-4">
                        <label>Account :</label>
                        <asp:TextBox ID="txtAccount" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                </div>

                <div class="row" style="margin-top:10px;">
                    <div class="col-md-4">
                        <label>Created On :</label>
                        <asp:TextBox ID="txtCreatedOn" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-4">
                        <label>Total Amount :</label>
                        <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                    <div class="col-md-4">
                        <label>Total Tax :</label>
                        <asp:TextBox ID="txtTotalTax" runat="server" CssClass="form-control" ReadOnly="true" />
                    </div>
                </div>
            </div>

            <!-- Billing and Shipping side-by-side -->
            <div class="panel">
                <div class="row">
                    <!-- BILL TO -->
                    <div class="col-md-6">
                        <div class="panel panel-default">
                            <div class="panel-heading"><strong>BILL TO</strong></div>
                            <div class="panel-body">
                                <div class="form-group">
                                    <asp:TextBox ID="txtBillToName" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                                <div class="form-group" style="margin-top:5px;">
                                    <asp:TextBox ID="txtBillToLine1" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                                <div class="form-group" style="margin-top:5px;">
                                    <asp:TextBox ID="txtBillToCityState" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                                <div class="form-group" style="margin-top:5px;">
                                    <asp:TextBox ID="txtBillToCountryPostal" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                                <div class="form-group" style="margin-top:5px;">
                                    <asp:TextBox ID="txtBillToTelephone" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- SHIP TO -->
                    <div class="col-md-6">
                        <div class="panel panel-default">
                            <div class="panel-heading"><strong>SHIP TO</strong></div>
                            <div class="panel-body">
                                <div class="form-group">
                                    <asp:TextBox ID="txtShipToName" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                                <div class="form-group" style="margin-top:5px;">
                                    <asp:TextBox ID="txtShipToLine1" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                                <div class="form-group" style="margin-top:5px;">
                                    <asp:TextBox ID="txtShipToCityState" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                                <div class="form-group" style="margin-top:5px;">
                                    <asp:TextBox ID="txtShipToCountryPostal" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                                <div class="form-group" style="margin-top:5px;">
                                    <asp:TextBox ID="txtShipToTelephone" runat="server" CssClass="form-control" ReadOnly="true" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div> <!-- row -->
            </div>

            <!-- Invoice lines -->
            <div class="panel">
                <h4>INVOICE LINE ITEMS</h4>
                <div class="panel-body">
                    <table id="tblInvoiceLines" class="table table-bordered table-striped">
                        <thead>
                            <tr>
                                <th style="width:5%;">#</th>
                                <th style="width:45%;">Product</th>
                                <th style="width:10%;">Qty</th>
                                <th style="width:10%;">Unit Price</th>
                                <th style="width:10%;">Discount</th>
                                <th style="width:10%;">Tax</th>
                                <th style="width:10%;">Total</th>
                            </tr>
                        </thead>
                        <tbody id="tblInvoiceBody" runat="server">
                            <!-- server-side populated -->
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colspan="6" style="text-align:right;"><strong>Grand Total</strong></td>
                                <td><asp:Label ID="lblGrandTotal" runat="server" Text="0.00" /></td>
                            </tr>
                        </tfoot>
                    </table>
                </div>
            </div>
        </div> <!-- printable div end -->
    </div>
</asp:Content>
