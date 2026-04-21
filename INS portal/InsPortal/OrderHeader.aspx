<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderHeader.aspx.cs" Inherits="OrderHeader" %>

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
    <script type="text/javascript">
        $(document).ready(function () {
            // Custom method to validate GUID (uniqueidentifier)
            $.validator.addMethod("guid", function (value, element) {
                if (value === "") return true; // allow empty, use required for mandatory
                return /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/.test(value);
            }, "Please enter a valid GUID.");

            // Custom method for money/decimal (allow comma and dot)
            $.validator.addMethod("money", function (value, element) {
                return this.optional(element) || /^-?\d+(\.\d{1,2})?$/.test(value);
            }, "Please enter a valid amount.");

            // Custom method for date (basic yyyy-mm-dd or mm/dd/yyyy format)
            $.validator.addMethod("date", function (value, element) {
                return this.optional(element) || !isNaN(Date.parse(value));
            }, "Please enter a valid date.");
        }
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {

            // Auto calculate total
            $('#<%= txtQuantity.ClientID %>, #<%= txtPricePerUnit.ClientID %>').on('input', function () {
                let qty = parseFloat($('#<%= txtQuantity.ClientID %>').val()) || 0;
                let price = parseFloat($('#<%= txtPricePerUnit.ClientID %>').val()) || 0;
                $('#<%= txtTotalPrice.ClientID %>').val((qty * price).toFixed(2));
            });

            // Handle Add Line click (AJAX)
            $('#btnAddLineJS').click(function () {

                let orderId = '<%= ViewState["OrderId"] ?? "" %>';
                if (!orderId) {
                    alert('Please save the order first!');
                    return;
                }

                let productId = $('#<%= ddlProduct.ClientID %>').val();
                let productName = $('#<%= ddlProduct.ClientID %> option:selected').text();
                let qty = parseFloat($('#<%= txtQuantity.ClientID %>').val()) || 0;
                let price = parseFloat($('#<%= txtPricePerUnit.ClientID %>').val()) || 0;

                if (productId === "0" || qty <= 0 || price <= 0) {
                    alert('Please select a product and enter valid quantity and price.');
                    return;
                }

                $.ajax({
                    type: "POST",
                    url: "OrderHeader.aspx/AddOrderLine",
                    data: JSON.stringify({
                        orderId: orderId,
                        productId: productId,
                        productName: productName,
                        quantity: qty,
                        price: price
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        let lines = JSON.parse(response.d);
                        bindOrderLines(lines);
                        clearInputs();
                    },
                    error: function (xhr, status, error) {
                        alert('Error adding line: ' + error);
                    }
                });
            });
        });

        // Rebuild table dynamically
        function bindOrderLines(lines) {
            let html = "";
            $.each(lines, function (i, line) {
                html += `
            <tr>
                <td>${line.ProductDescription}</td>
                <td>${line.Quantity}</td>
                <td>${line.PricePerUnit}</td>
                <td>${line.ExtendedAmount}</td>
                <td><button type="button" class="btn btn-danger btn-xs" onclick="deleteLine('${line.OrderLineId}')">X</button></td>
            </tr>`;
            });
            $('#tblOrderLines tbody').html(html);
        }

        // Clear inputs after add
        function clearInputs() {

            $('#<%= ddlProduct.ClientID %>').val('0');
            $('#<%= txtQuantity.ClientID %>').val('');
            $('#<%= txtPricePerUnit.ClientID %>').val('');
            $('#<%= txtTotalPrice.ClientID %>').val('');
        }

        // Optional: Delete Line (AJAX)
        function deleteLine(lineId) {
            if (!confirm("Delete this line item?")) return;

            $.ajax({
                type: "POST",
                url: "OrderHeader.aspx/DeleteOrderLine",
                data: JSON.stringify({ orderLineId: lineId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    let lines = JSON.parse(response.d);
                    bindOrderLines(lines);
                },
                error: function (xhr, status, error) {
                    alert('Error deleting line: ' + error);
                }
            });
        }

        // ✅ Auto-load Order Lines if OrderId exists
        $(document).ready(function () {
            let orderId = '<%= ViewState["OrderId"] ?? "" %>';

            if (orderId && orderId !== "") {
                loadOrderLines(orderId);
            }
        });
        window.onload = function () {
            var txt = document.getElementById('<%= txtOrderNumber.ClientID %>');
            if (txt) txt.readOnly = true;

            var datepicker = document.getElementById('<%= txtRequestDeliveryBy.ClientID %>');
            if (datepicker) $(datepicker).datepicker('disable'); // disables calendar popup
        };


        // ✅ Function to fetch and bind order lines via AJAX (on page load)
        function loadOrderLines(orderId) {
            $.ajax({
                type: "POST",
                url: "OrderHeader.aspx/GetOrderLines",
                data: JSON.stringify({ orderId: orderId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    let lines = JSON.parse(response.d);
                    bindOrderLines(lines);
                },
                error: function (xhr, status, error) {
                    console.error("Error loading order lines:", error);
                }
            });
        }

        // ✅ Auto-fill Product Price on selection
        $(document).on('change', '#<%= ddlProduct.ClientID %>', function () {
            let productId = $(this).val();

            if (productId === "0" || productId === "") {
                $('#<%= txtPricePerUnit.ClientID %>').val('');
                $('#<%= txtTotalPrice.ClientID %>').val('');
                return;
            }

            $.ajax({
                type: "POST",
                url: "OrderHeader.aspx/GetProductPrice",
                data: JSON.stringify({ productId: productId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    let price = parseFloat(response.d) || 0;
                    $('#<%= txtPricePerUnit.ClientID %>').val(price.toFixed(2));

                    // auto calculate total if qty is already entered
                    let qty = parseFloat($('#<%= txtQuantity.ClientID %>').val()) || 0;
                    $('#<%= txtTotalPrice.ClientID %>').val((qty * price).toFixed(2));
                },
                error: function (xhr, status, error) {
                    console.error("Error fetching price: ", error);
                    alert('Could not fetch product price.');
                }
            });
        });



    </script>
    <style>
        .no-edit {
    background-color: #e9ecef;
    pointer-events: none;
}
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb"></ul>

    <!-- PAGE TITLE -->
    <div class="page-title">
        <h2><span class="fa fa-shopping-cart"></span>Order Form</h2>
        <!-- ✅ Create Order Button -->
        <div class="btn-group pull-right" style="display: flex; gap: 5px;">
            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" ValidationGroup="a" />

            <asp:Button ID="btnCreateInvoice" runat="server" CssClass="btn btn-primary" Text="Create Invoice" OnClick="btnCreateInvoice_Click" />
        </div>

    </div>

    <!-- PAGE CONTENT WRAPPER -->
    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">

                <!-- ORDER DETAILS SECTION -->
                <div class="block">
                    <h4>ORDER DETAILS</h4>
                    <div class="panel-body">

                        <!-- Row 1 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Order Number :</label>
                            <div class="col-md-3">
                                <asp:TextBox ReadOnly="true" ID="txtOrderNumber" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Order Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ReadOnly="true" ID="txtOrderName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 2 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Order Type :
     <asp:RequiredFieldValidator ID="reqddlOrderType"
         ControlToValidate="ddlOrderType"
         runat="server"
         ForeColor="Red"
         Display="Dynamic"
         ErrorMessage="*"
         ValidationGroup="a"
         InitialValue="0">
     </asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlOrderType" runat="server" CssClass="form-control"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlOrderType_SelectedIndexChanged">
                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sales" Value="Sales"></asp:ListItem>
                                    <asp:ListItem Text="Production" Value="Production"></asp:ListItem>
                                    <asp:ListItem Text="Purchase" Value="Purchase"></asp:ListItem>
                                </asp:DropDownList>
                            </div>



                            <label class="col-md-2 control-label">
                                Contact Id :
                            <asp:RequiredFieldValidator ID="reqddlContactId"
                                ControlToValidate="ddlContactId"
                                runat="server"
                                ForeColor="Red"
                                Display="Dynamic"
                                ErrorMessage="*"
                                ValidationGroup="a"
                                InitialValue="0">
                            </asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlContactId" runat="server" CssClass="form-control">
                                </asp:DropDownList>

                            </div>

                        </div>

                        <!-- Row 3 -->
                        <div class="col-md-12">




                            <label class="col-md-2 control-label">
                                Account Id : 
    <asp:RequiredFieldValidator ID="RequiredFieldValidator1"
        ControlToValidate="ddlAccountId"
        runat="server"
        ForeColor="Red"
        Display="Dynamic"
        ErrorMessage="*"
        ValidationGroup="a"
        InitialValue="0">
    </asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlAccountId" runat="server" CssClass="form-control select" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlAccountId_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>


                            <label class="col-md-2 control-label">Shipping Method :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlShippingMethod" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Standard" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Express" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <!-- Row 4 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label" id="lblError" runat="server">
                                Request Delivery By :       
                                <asp:RequiredFieldValidator ID="reqtxtRequestDeliveryBy" ControlToValidate="txtRequestDeliveryBy" runat="server" ForeColor="Red"
                                    Display="Dynamic"
                                    ErrorMessage="*" ValidationGroup="a">
                                </asp:RequiredFieldValidator>
                            </label>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <asp:TextBox ID="txtRequestDeliveryBy" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                                        oninput="this.value=this.value
                .replace(/[^0-9-]/g,'')
                .replace(/^(\d{4})(\d)/,'$1-$2')
                .replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
                .substring(0,10);"></asp:TextBox>
                                    <span class="input-group-addon add-on"><span class="glyphicon glyphicon-calendar"></span></span>

                                </div>
                            </div>

                            <label class="col-md-2 control-label">Total Amount :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control no-edit" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>


                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Status :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" Enabled="false">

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
                        </div>



                        <%--<!-- Row 5 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Tax :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtTotalTax" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Freight Amount :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtFreightAmount" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 6 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Is Price Locked :</label>
                            <div class="col-md-3">
                                <asp:CheckBox ID="chkIsPriceLocked" runat="server" CssClass="form-control" />
                            </div>

                            <label class="col-md-2 control-label">Customer :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>
                        </div>--%>

                        <!-- Row 7 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Description :</label>
                            <div class="col-md-8">
                                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                            </div>
                        </div>

                    </div>
                </div>

                <!-- BILLING ADDRESS DETAILS -->
                <div runat="server" id="divBullingAddress" visible="true" class="block">
                    <h4>BILLING ADDRESS DETAILS</h4>
                    <div class="panel-body">

                        <!-- Row 1 -->
                        <%--<div class="col-md-12">
                            <label class="col-md-2 control-label">Bill To Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Contact Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToContactName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>--%>

                        <!-- Row 2 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Address Line1 :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToLine1" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Address Line2 :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToLine2" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 3 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">City :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToCity" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">State :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToState" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 4 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Country :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToCountry" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Postal Code :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToPostalCode" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 5 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Telephone :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToTelephone" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                    </div>
                </div>
                <div class="col-md-12">
                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="chkSameAsBilling" runat="server" Text="Shipping address same as Billing address" AutoPostBack="true" OnCheckedChanged="chkSameAsBilling_CheckedChanged" />
                        </label>
                    </div>
                </div>

                <!-- SHIPPING ADDRESS DETAILS -->
                <div runat="server" id="divShipiingAddressAndButtons" visible="true" class="block">
                    <h4>SHIPPING ADDRESS DETAILS</h4>
                    <div class="panel-body">

                        <!-- Row 1 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Ship To Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Contact Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToContactName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 2 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Address Line1 :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToLine1" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Address Line2 :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToLine2" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 3 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">City :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToCity" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">State :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToState" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 4 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Country :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToCountry" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Postal Code :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToPostalCode" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 5 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Telephone :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToTelephone" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <!-- Buttons -->
                    <%--   <div class="btn-group pull-right">
                        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" ValidationGroup="a" />
                        <%-- <asp:Button ID="btnUpdate" runat="server" CssClass="btn btn-warning" Text="Update" OnClick="btnUpdate_Click" ValidationGroup="a" />
                        <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger" Text="Delete" OnClick="btnDelete_Click" />--%>
                    <%--    </div>--%>
                </div>

                <!-- ADD ORDER LINE -->
                <div runat="server" id="divAddOrderItem" visible="false" class="block">
                    <h4>ADD ORDER LINE</h4>
                    <div class="panel-body">

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Products :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlProduct" runat="server" CssClass="form-control select">
                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Om" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Vipul" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="RO" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-1">
                                <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                                <asp:TextBox ID="txtPricePerUnit" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtTotalPrice" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                <button type="button" id="btnAddLineJS" class="btn btn-primary">Add Line</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- GRID SECTION -->
        <div class="header_main">
            <h2>Order List</h2>
        </div>
        <div class="uploadcontent">
            <%--<asp:GridView ID="grdOrders" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
                OnRowCommand="grdOrders_RowCommand" OnRowDeleting="grdOrders_RowDeleting"
                OnRowEditing="grdOrders_RowEditing" OnRowDataBound="grdOrders_RowDataBound">

                <Columns>
                    <asp:TemplateField HeaderText="Order Number">
                        <ItemTemplate><%# Eval("OrderNumber") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Customer">
                        <ItemTemplate><%# Eval("CustomerId") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total Amount">
                        <ItemTemplate><%# Eval("TotalAmount", "{0:C}") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# Eval("StatusCode") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Modify">
                        <ItemTemplate>
                            <asp:Button ID="btnModify" runat="server" CssClass="btn btn-info" Text="Edit"
                                CommandName="Modify" CommandArgument='<%# Eval("OrderId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>--%>
            <div class="block">
                <h4>ORDER LINE ITEMS</h4>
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



