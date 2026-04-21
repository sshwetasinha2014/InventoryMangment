<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="ProductionIssue.aspx.cs" Inherits="ProductionIssue" %>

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

    <!-- CUSTOM JS -->
    <script type="text/javascript">
        $(document).ready(function () {

            // ---------- DATE PICKER ----------
            $('.datepicker').datepicker({
                format: 'yyyy-mm-dd',
                autoclose: true,
                todayHighlight: true
            });

            // ADD LINE
            $('#btnAddLineJS').click(function () {

                var issueId = '<%= ViewState["ProductionIssueId"] ?? ""%>';
               <%-- var issueId = $('#<%= hdnIssueId.ClientID %>').val();--%>
                if (!issueId) {
                    alert('Please save header first!');
                    return;
                }

                var productId = $('#<%= ddlProduct.ClientID %>').val();
                var productName = $('#<%= ddlProduct.ClientID %> option:selected').text();
                var qty = parseFloat($('#<%= txtQuantity.ClientID %>').val()) || 0;

                if (productId === "0" || qty <= 0) {
                    alert('Please select product and quantity');
                    return;
                }
                $.ajax({
                    type: "POST",
                    url: "ProductionIssue.aspx/AddIssueLine",
                    data: JSON.stringify({
                        issueId: issueId,
                        productId: productId,
                        productName: productName,
                        quantity: parseFloat(qty)
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (response) {
                        var data = response.d;
                        if (data.startsWith("ERROR:")) {
                            alert(data.replace("ERROR:", ""));
                            return;
                        }

                        try {
                           
                            var lines = JSON.parse(data);
                            bindLines(lines);
                            clearInputs();
                            // Optional: Success message
                            console.log("Line added successfully");
                        }
                        catch (e) {
                            console.error("Parsing error:", e);
                            alert("An error occurred while processing the data.");
                        }
                    },

                    error: function (xhr, status, error) {
                        console.error(xhr.responseText);
                        alert('Unable to connect to the server: ' + error);
                    }
                });

            });

        });

        function bindLines(lines) {

            var html = "";

            if (!lines || lines.length === 0) {
                $('#tblLines tbody').html("");
                return;
            }

            $.each(lines, function (i, line) {

                html += "<tr>"
                    + "<td>" + (line.ProductDescription || "") + "</td>"
                    + "<td>" + line.Quantity + "</td>"
                    + "<td><button class='btn btn-danger btn-xs' onclick='deleteLine(" + JSON.stringify(line.ProductionIssueLineId) + ")'>X</button></td>"
                    + "</tr>";
            });

            $('#tblLines tbody').html(html);
        }

        function clearInputs() {
            $('#<%= ddlProduct.ClientID %>').val('0');
            $('#<%= txtQuantity.ClientID %>').val('');
        }

        function deleteLine(lineId) {
            if (!confirm("Are you sure you want to delete this item?")) return;

            $.ajax({
                type: "POST",
                url: "ProductionIssue.aspx/DeleteLine",
                data: JSON.stringify({ lineId: lineId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var lines = JSON.parse(response.d);
                    bindLines(lines);
                    alert("Line deleted successfully.");
                },
                error: function (xhr) {
                    console.error(xhr.responseText);
                    alert("Error while deleting line.");
                }
            });
        }
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-title">
        <h2><span class="fa fa-cogs"></span>Inventory to Production Issue</h2>
         
        <div class="btn-group pull-right" style="display: flex; gap: 5px;">
           <asp:Button ID="btnSubmit" runat="server"
               CssClass="btn btn-primary"
               Text="Save"
               ValidationGroup="a"
               OnClick="btnSubmit_Click" />

              <asp:Button ID="btnpil" runat="server" CssClass="btn btn-info" 
Text="Assembly Issue List" OnClick="btnpil_Click" CausesValidation="false" />
       </div>
  
    </div>

    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">

                <!-- HEADER -->
                <div class="block">
                    <h4>PRODUCTION ISSUE DETAILS</h4>

                    <div class="panel-body">

                        <!-- ROW 1 -->
                        <div class="col-md-12">

                            <label class="col-md-2 control-label">
                                Warehouse :   
                                <asp:RequiredFieldValidator ID="reqddlWarehouse"
                                    ControlToValidate="ddlWarehouse"
                                    runat="server"
                                    ForeColor="Red"
                                    Display="Dynamic"
                                    ErrorMessage="*"
                                    ValidationGroup="a"
                                    InitialValue="0">
                                </asp:RequiredFieldValidator>
                            </label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlWarehouse" runat="server"
                                    CssClass="form-control select">
                                </asp:DropDownList>
                            </div>


                            <label class="col-md-2 control-label">
                                Issue Date :   
                                <asp:RequiredFieldValidator ID="reqtxtIssueDate" ControlToValidate="txtIssueDate" runat="server" ForeColor="Red"
                                    Display="Dynamic"
                                    ErrorMessage="*" ValidationGroup="a">
                                </asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <asp:TextBox ID="txtIssueDate" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                                        oninput="this.value=this.value
.replace(/[^0-9-]/g,'')
.replace(/^(\d{4})(\d)/,'$1-$2')
.replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
.substring(0,10);"></asp:TextBox>
                                    <span class="input-group-addon add-on"><span class="glyphicon glyphicon-calendar"></span></span>

                                </div>



                            </div>

                            <!-- ROW 2 -->
                            <div class="col-md-12">

                                <label class="col-md-2 control-label">
                                    Issue Number :    
                                    <asp:RequiredFieldValidator ID="reqIssueNumber"
                                        ControlToValidate="txtIssueNumber"
                                        runat="server"
                                        ForeColor="Red"
                                        Display="Dynamic"
                                        ErrorMessage="*"
                                        ValidationGroup="a">
                                    </asp:RequiredFieldValidator>
                                </label>
                                <div class="col-md-3">
                                    <asp:TextBox ID="txtIssueNumber" runat="server"
                                        CssClass="form-control"></asp:TextBox>
                                </div>


                            </div>
                        </div>

                        <!-- BUTTON -->
                     

                    </div>
                </div>

                <!-- ADD LINE -->
                <div runat="server" id="divLines" visible="false" class="block">
                    <h4>PRODUCTION ISSUE LINE ITEMS</h4>

                    <div class="panel-body form-horizontal">

                        <div class="form-group">

                            <label class="col-md-2 control-label">Product</label>

                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlProduct" runat="server"
                                    CssClass="form-control select">
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-2">
                                <asp:TextBox ID="txtQuantity" runat="server"
                                    CssClass="form-control" placeholder="Qty"></asp:TextBox>
                            </div>

                            <div class="col-md-2">
                                <button type="button" id="btnAddLineJS"
                                    class="btn btn-primary">
                                    Add</button>
                            </div>
                            <asp:HiddenField ID="hdnIssueId" runat="server" />
                        </div>
                    </div>
                </div>

                <!-- GRID -->
                <div class="block">
                    <h4>PRODUCTION ISSUE LINE ITEMS</h4>

                    <table id="tblLines" class="table table-bordered table-striped">
                        <thead>
                            <tr>
                                <th>Product</th>
                                <th>Qty</th>
                                <th>Delete</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>

            </div>
        </div>
</asp:Content>
