<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="PurchaseInventory.aspx.cs" Inherits="PurchaseInventory" %>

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

            // ---------- AUTO TOTAL ----------
            $('#<%= txtQuantity.ClientID %>, #<%= txtPricePerUnit.ClientID %>').on('keyup change input', function () {
                var qty = parseFloat($('#<%= txtQuantity.ClientID %>').val()) || 0;
                var price = parseFloat($('#<%= txtPricePerUnit.ClientID %>').val()) || 0;
                var total = qty * price;
                $('#<%= txtTotalPrice.ClientID %>').val(total.toFixed(2));
            });
            // ---------- PRODUCT CHANGE → GET PRICE ----------
            $('#<%= ddlProduct.ClientID %>').change(function () {
                var productId = $(this).val();
                if (productId === "0" || productId === null) {
                    $('#lblUnit').text('');
                    $('#<%= txtPricePerUnit.ClientID %>, #<%= txtTotalPrice.ClientID %>').val('');
                    return;
                }

                $.ajax({
                    type: "POST",
                    url: "PurchaseInventory.aspx/GetProductDetails",
                    data: JSON.stringify({ productId: productId }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (res) {
                        if (res.d) {
                          
                            var price = parseFloat(res.d.Price) || 0;
                            $('#<%= txtPricePerUnit.ClientID %>').val(price.toFixed(2));

                            //  (KG/PCS/NOS)
                            $('#lblUnit').text(res.d.Unit);

                            // 3. IMPORTANT:
                            var qty = parseFloat($('#<%= txtQuantity.ClientID %>').val()) || 0;
                            var total = qty * price;
                            $('#<%= txtTotalPrice.ClientID %>').val(total.toFixed(2));
                        }
                    }
                });
            });
            // ---------- ADD ORDER LINE ----------
            $('#btnAddLineJS').click(function () {

                var orderId = '<%= ViewState["PurchaseId"] ?? "" %>';
                if (!orderId) {
                    alert('Please save the order first!');
                    return;
                }

                var productId = $('#<%= ddlProduct.ClientID %>').val();
                var productName = $('#<%= ddlProduct.ClientID %> option:selected').text();
                var qty = parseFloat($('#<%= txtQuantity.ClientID %>').val()) || 0;
                var price = parseFloat($('#<%= txtPricePerUnit.ClientID %>').val()) || 0;

                if (productId === "0" || qty <= 0 || price <= 0) {
                    alert('Please select product, quantity and price');
                    return;
                }

                $.ajax({
                    type: "POST",
                    url: "PurchaseInventory.aspx/AddOrderLine",
                    data: JSON.stringify({
                        purchaseId: orderId,
                        productId: productId,
                        productName: productName,
                        quantity: qty,
                        price: price
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var lines = JSON.parse(response.d);
                        bindOrderLines(lines);
                        clearInputs();
                    },
                    error: function () {
                        alert('Add line error');
                    }
                });
            });

        });

        // ---------- FUNCTIONS ----------
        function bindOrderLines(lines) {
            var html = "";
            var totalAmount = 0;

            if (!lines || lines.length === 0) {
                $('#tblOrderLines tbody').html("");
                $('#<%= txtTotalAmount.ClientID %>').val("0.00");
                return;
            }

            $.each(lines, function (i, line) {
                var qty = parseFloat(line.Quantity) || 0;
                var price = parseFloat(line.PricePerUnit) || 0;
                var amount = parseFloat(line.ExtendedAmount) || 0;

                html += "<tr>"
                    + "<td>" + (line.ProductDescription || "") + "</td>"
                    + "<td>" + qty + "</td>"
                    + "<td>" + price.toFixed(2) + "</td>"
                    + "<td>" + amount.toFixed(2) + "</td>"
                    + "<td><button class='btn btn-danger btn-xs' onclick='deleteLine(" + JSON.stringify(line.PurchaseLineId) + ")'>X</button></td>"
                    + "</tr>";

                totalAmount += amount;
            });

            $('#tblOrderLines tbody').html(html);
            $('#<%= txtTotalAmount.ClientID %>').val(totalAmount.toFixed(2));
        }


        function clearInputs() {
            $('#<%= ddlProduct.ClientID %>').val('0');
            $('#<%= txtQuantity.ClientID %>').val('');
            $('#<%= txtPricePerUnit.ClientID %>').val('');
            $('#<%= txtTotalPrice.ClientID %>').val('');
        }

        function deleteLine(lineId) {
            if (!confirm("Delete this line?")) return;

            $.ajax({
                type: "POST",
                url: "PurchaseInventory.aspx/DeleteOrderLine",
                data: JSON.stringify({ purchaseLineId: lineId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var lines = JSON.parse(response.d);
                    bindOrderLines(lines);
                },
                error: function (xhr) {
                    alert('Delete error: ' + xhr.responseText);
                }
            });
        }

        $.ajax({
            type: "POST",
            url: "PurchaseInventory.aspx/ConsumeInventory",
            data: JSON.stringify({ productId: selectedProductId, usedQty: quantityToUse }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (res) {
                alert('Stock updated successfully');
            },
            error: function (xhr) {
                alert('Error: ' + xhr.responseText);
            }
        });
    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-title">
        <h2><span class="fa fa-shopping-cart"></span>Purchase Form</h2>
     
        <div class="btn-group pull-right" style="display: flex; gap: 5px;">
            <asp:Button ID="btnSubmit" runat="server"
                CssClass="btn btn-primary"
                Text="Save"
                ValidationGroup="a"
                OnClick="btnSubmit_Click" />

        <asp:Button ID="btnpil" runat="server" CssClass="btn btn-info" 
      Text="Purchase Inventory List" OnClick="btnpil_Click" CausesValidation="false" />
    </div>
    </div>

    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">

                <!-- ================= PURCHASE DETAILS ================= -->
                <div class="block">
                    <h4>PURCHASE DETAILS</h4>

                    <div class="panel-body">

                        <!-- ROW 1 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Supplier: 
                                <asp:RequiredFieldValidator ID="reqddlAccountId"
                                    ControlToValidate="ddlAccountId"
                                    runat="server"
                                    ForeColor="Red"
                                    Display="Dynamic"
                                    ErrorMessage="*"
                                    ValidationGroup="a"
                                    InitialValue="0">
                                </asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlAccountId" runat="server"
                                    CssClass="form-control select" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>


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
                                </asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlWarehouse" runat="server"
                                    CssClass="form-control select">
                                </asp:DropDownList>
                            </div>
                          

                        </div>


                        <!-- ROW 2 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Purchase Date : 
                                <asp:RequiredFieldValidator ID="reqtxtPurchaseDate" ControlToValidate="txtPurchaseDate" runat="server" ForeColor="Red"
                                    Display="Dynamic"
                                    ErrorMessage="*" ValidationGroup="a">
                                </asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <asp:TextBox ID="txtPurchaseDate" runat="server"
                                        CssClass="form-control datepicker"
                                        placeholder="yyyy-mm-dd"></asp:TextBox>
                                    <span class="input-group-addon">
                                        <span class="glyphicon glyphicon-calendar"></span>
                                    </span>
                                </div>
                            </div>



                            <label class="col-md-2 control-label">
                                Purchase Number : 
                                <asp:RequiredFieldValidator ID="RequiredtxtPuchaseNumber" ControlToValidate="txtPuchaseNumber" runat="server"
                                    ForeColor="Red"
                                    Display="Dynamic"
                                    ErrorMessage="*" ValidationGroup="a">
                                </asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtPuchaseNumber" runat="server"
                                    CssClass="form-control"></asp:TextBox>
                            </div>

                        </div>
                    </div>

                    <!-- ROW 3 -->
                    <div class="col-md-12">
                        <label class="col-md-2 control-label">Total Amount</label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtTotalAmount" runat="server"
                                CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>

                        <label class="col-md-2 control-label">Status</label>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlStatus" runat="server"
                                CssClass="form-control" Enabled="false">
                                <asp:ListItem Text="Draft" />
                                <asp:ListItem Text="Approved" />
                                <asp:ListItem Text="Received" />
                                <asp:ListItem Text="Cancelled" />
                            </asp:DropDownList>
                        </div>
                    </div>

                    <!-- BUTTON -->
                

                </div>
            </div>

            <!-- ================= ADD ORDER LINE ================= -->
            <div runat="server" id="divAddOrderItem" visible="false" class="block">
                <h4>ADD PURCHASE INVENTORY LINE</h4>

                <div class="panel-body form-horizontal">
                    <div class="form-group">

                        <label class="col-md-2 control-label">Product</label>

                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlProduct" runat="server"
                                CssClass="form-control select">
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-1">
                            <span id="lblUnit"
                                style="line-height: 34px; font-weight: bold; color: #1b5e20;"></span>
                        </div>

                        <div class="col-md-1">
                            <asp:TextBox ID="txtQuantity" runat="server"
                                CssClass="form-control" placeholder="Qty"></asp:TextBox>
                        </div>

                        <div class="col-md-2">
                            <asp:TextBox ID="txtPricePerUnit" runat="server"
                                CssClass="form-control" placeholder="Price"></asp:TextBox>
                        </div>

                        <div class="col-md-2">
                            <asp:TextBox ID="txtTotalPrice" runat="server"
                                CssClass="form-control" ReadOnly="true"
                                placeholder="Total"></asp:TextBox>
                        </div>

                        <div class="col-md-1">
                            <button type="button" id="btnAddLineJS"
                                class="btn btn-primary">
                                Add</button>
                        </div>

                    </div>
                </div>
            </div>

            <!-- ================= ORDER LIST ================= -->
            <div class="block">
                <h4>PURCHASE INVENTORY LINE ITEMS</h4>
                <table id="tblOrderLines" class="table table-bordered table-striped">
                    <thead>
                        <tr>
                            <th>Product</th>
                            <th>Qty</th>
                            <th>Unit Price</th>
                            <th>Total</th>
                            <th>Delete</th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            </div>

        </div>
    </div>
   
</asp:Content>


