<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/MasterPage.master"
    CodeFile="Ledger.aspx.cs"
    Inherits="Ledger" %>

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
    <style type="text/css">
        
        .table th {
            position: sticky;
            top: 0;
            background-color: #f1f5f9 !important; /* Halka gray/white color */
            z-index: 10;
            box-shadow: 0 2px 2px -1px rgba(0,0,0,0.4);
            border-bottom: 2px solid #ddd !important;
        }

        /* 2. Opening Balance wali row ko highlight karne ke liye */
        .opening-row-style {
            background-color: #fff9e6 !important; /* Light yellow background */
            font-weight: bold;
        }

        /* 3. Scrollbar ko thoda sundar banane ke liye (Optional) */
        div::-webkit-scrollbar {
            width: 8px;
        }
        div::-webkit-scrollbar-thumb {
            background: #888; 
            border-radius: 4px;
        }
        div::-webkit-scrollbar-thumb:hover {
            background: #555; 
        }
    </style>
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
        <h2><span class="fa fa-book"></span>Ledger</h2>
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

        <div class="header_main">
            <h2>Ledger Details</h2>
        </div>
        <!-- SUMMARY PANEL -->
      <%--  <div class="row">
            <div class="col-md-12">
                <div class="panel panel-default">
                    <div class="panel-body text-center">
                        
                        <div class="col-md-3">
                            <h4>Total Debit</h4>
                            <asp:Label ID="lblTotalPaid" runat="server"
                                CssClass="label label-success"
                                Style="font-size: 18px; padding: 10px 20px;" />
                        </div>
                        <div class="col-md-3">
                            <h4>Total Credit</h4>
                            <asp:Label ID="lblTotalInvoice" runat="server"
                                CssClass="label label-primary"
                                Style="font-size: 18px; padding: 10px 20px;" />
                        </div>



                        <div class="col-md-3">
                            <h4>Closing Balance</h4>
                            <asp:Label ID="lblTotalOutstanding" runat="server"
                                CssClass="label label-danger"
                                Style="font-size: 18px; padding: 10px 20px;" />
                        </div>

                    </div>
                </div>
            </div>
        </div>--%>
   <div class="row">
    <div class="panel panel-default">
        <div class="panel-body text-center">
            
            <div class="col-md-3">
                <h4 style="font-weight:bold;">Advance Received</h4>
                <asp:Label ID="lblTotalAdvance" runat="server" CssClass="label label-info" Style="font-size: 18px; padding: 10px 20px; background-color: #17a2b8; display:inline-block; min-width:130px;" />
            </div>

            <div class="col-md-3">
                <h4 style="font-weight:bold;">Total Bill (Debit)</h4>
                <asp:Label ID="lblTotalPaid" runat="server" CssClass="label label-warning" Style="font-size: 18px; padding: 10px 20px; display:inline-block; min-width:130px;" />
            </div>

            <div class="col-md-3">
                <h4 style="font-weight:bold;">Total Received (Credit)</h4>
                <asp:Label ID="lblTotalInvoice" runat="server" CssClass="label label-success" Style="font-size: 18px; padding: 10px 20px; display:inline-block; min-width:130px;" />
            </div>

            <div class="col-md-3">
                <h4 style="font-weight:bold;"><asp:Literal ID="lblClosingStatus" runat="server" Text="Closing Balance" /></h4>
                <asp:Label ID="lblTotalOutstanding" runat="server" CssClass="label label-danger" Style="font-size: 18px; padding: 10px 20px; display:inline-block; min-width:130px;" />
            </div>

        </div>
    </div>
</div>
        <div style="height: 500px; overflow-y: auto; border: 1px solid #ddd; border-radius: 4px; background: #fff;">
        <asp:GridView ID="grdLedger" runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered table-striped"
            OnPageIndexChanging="grdLedger_PageIndexChanging" OnRowDataBound="grdLedger_RowDataBound">
             
            <Columns>

                <asp:TemplateField HeaderText="Date">
                    <ItemTemplate>
                        <%# Eval("EntryDate") == DBNull.Value ? "" : Convert.ToDateTime(Eval("EntryDate")).ToString("yyyy-MM-dd") %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Account Name">
                    <ItemTemplate>
                        <%# Eval("Name") == DBNull.Value ? "" : Eval("Name") %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Type">
                    <ItemTemplate>
                        <span class="label label-default">
                            <%# Eval("RefType") == DBNull.Value ? "" : Eval("RefType") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description">
                    <ItemTemplate>
                        <%# Eval("Description") == DBNull.Value ? "" : Eval("Description") %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Debit">
                    <ItemTemplate>
                        <span style="color: red;">
                            <%# Eval("Debit") == DBNull.Value ? "0.00" : Convert.ToDecimal(Eval("Debit")).ToString("0.00") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Credit">
                    <ItemTemplate>
                        <span style="color: green;">
                            <%# Eval("Credit") == DBNull.Value ? "0.00" : Convert.ToDecimal(Eval("Credit")).ToString("0.00") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Balance">
                    <ItemTemplate>
                        <b>
                            <%# Eval("Balance") == DBNull.Value ? "0.00" : Convert.ToDecimal(Eval("Balance")).ToString("0.00") %>
                        </b>
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
            </div>
</asp:Content>
