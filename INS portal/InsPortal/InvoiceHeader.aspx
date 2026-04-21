<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="true" CodeFile="InvoiceHeader.aspx.cs" Inherits="InvoiceHeader" %>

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
        $(function () {
            $('.datepicker').datepicker({
                format: 'yyyy-mm-dd',
                autoclose: true
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- PAGE TITLE -->
    <div class="page-title">
        <h2><span class="fa fa-file-text"></span>Invoice Form</h2>
    </div>

    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">

                <!-- ================= INVOICE DETAILS ================= -->
                <div class="block">
                    <h4>INVOICE DETAILS</h4>
                    <div class="panel-body">

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Invoice Number :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtInvoiceNumber" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Sales Order :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlSalesOrderId" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>

                            <label class="col-md-2 control-label">Customer :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlCustomerId" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Priority :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlPriorityCode" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="High" Value="1" />
                                    <asp:ListItem Text="Medium" Value="2" />
                                    <asp:ListItem Text="Low" Value="3" />
                                </asp:DropDownList>
                            </div>

                            <label class="col-md-2 control-label">Status :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlStatusCode" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Draft" Value="0" />
                                    <asp:ListItem Text="Created" Value="1" />
                                    <asp:ListItem Text="Pending" Value="2" />
                                    <asp:ListItem Text="Paid" Value="3" />
                                    <asp:ListItem Text="Cancelled" Value="4" />
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Payment Terms :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlPaymentTermsCode" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Immediate" Value="1" />
                                    <asp:ListItem Text="15 Days" Value="2" />
                                    <asp:ListItem Text="30 Days" Value="3" />
                                </asp:DropDownList>
                            </div>

                            <label class="col-md-2 control-label">Shipping Method :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlShippingMethodCode" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Standard" Value="1" />
                                    <asp:ListItem Text="Express" Value="2" />
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-12">


                            <label class="col-md-2 control-label">Due Date :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtDueDate" runat="server" CssClass="form-control datepicker"></asp:TextBox>
                            </div>
                            <label class="col-md-2 control-label">Total Amount :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Total Tax :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtTotalTax" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Discount Amount :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtDiscountAmount" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Discount % :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtDiscountPercentage" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Freight Amount :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtFreightAmount" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Price Locked :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="chkIsPriceLocked" runat="server"  CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">chkIsPriceLocked</label>
                            <div class="col-md-3">
                                <asp:CheckBox ID="chkIsPriceLocked1" runat="server" />
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">chkIsPriceLocked :</label>
                            <div class="col-md-8">
                                <asp:TextBox ID="txtDescription" runat="server"
                                    CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                            </div>
                        </div>

                    </div>
                </div>

                <!-- ================= BILLING ADDRESS ================= -->
                <div class="block">
                    <h4>BILLING ADDRESS DETAILS</h4>
                    <div class="panel-body">

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Bill To Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Telephone :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToTelephone" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Address Line 1 :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToLine1" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Address Line 2 :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToLine2" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">City :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToCity" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">State :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtBillToStateOrProvince" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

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

                    </div>
                </div>

                <!-- ================= SHIPPING ADDRESS ================= -->
                <div class="block">
                    <h4>SHIPPING ADDRESS DETAILS</h4>
                    <div class="panel-body">

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Ship To Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Telephone :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToTelephone" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Address Line 1 :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToLine1" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Address Line 2 :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToLine2" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">City :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToCity" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">State :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtShipToStateOrProvince" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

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

                    </div>
                </div>

                <!-- ================= BUTTONS ================= -->
                <div class="block">
                    <div class="btn-group pull-right">
                        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Save" />
                        <asp:Button ID="btnUpdate" runat="server" CssClass="btn btn-warning" Text="Update" />
                        <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger" Text="Delete" />
                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>
