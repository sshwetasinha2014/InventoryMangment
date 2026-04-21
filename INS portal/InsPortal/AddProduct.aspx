<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="AddProduct.aspx.cs" Inherits="AddProduct" %>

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
           
            toggleUnit();
         
            $('#<%= ddlProductType.ClientID %>').change(function () {
            toggleUnit();
        });

        // validator default OFF
            ValidatorEnable(document.getElementById('<%= RequiredFieldValidator3.ClientID %>'), false);


        //  validators
        $.validator.addMethod("guid", function (value, element) {
            if (value === "") return true;
            return /^[0-9a-fA-F-]{36}$/.test(value);
        }, "Please enter a valid GUID.");

        $.validator.addMethod("money", function (value, element) {
            return this.optional(element) || /^-?\d+(\.\d{1,2})?$/.test(value);
        }, "Please enter a valid amount.");

        $.validator.addMethod("validDate", function (value, element) {
            return this.optional(element) || !isNaN(Date.parse(value));
        }, "Please enter a valid date.");

        // datepicker
        $('.datepicker').datepicker({
            format: 'yyyy-mm-dd',
            autoclose: true,
            todayHighlight: true
        });

        }); 
        function toggleUnit() {

            var productType = $('#<%= ddlProductType.ClientID %>').val();
            var validator = document.getElementById('<%= RequiredFieldValidator3.ClientID %>');

    if (productType === "Raw Material") {

        $('#unitWrapper').show();

        ValidatorEnable(validator, true);

        //  refresh validation
        Page_ClientValidate('a');

    } else {

        $('#unitWrapper').hide();

        ValidatorEnable(validator, false);

        // clear selection
                $('#<%= ddlunit.ClientID %>').val('');
            }
        }
    </script>



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb"></ul>

    <!-- PAGE TITLE -->
    <div class="page-title">
        <h2><span class="fa fa-cube"></span>Product Form</h2>
        <div class="btn-group pull-right">
            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" ValidationGroup="a" />


        </div>
    </div>

    <!-- PAGE CONTENT WRAPPER -->
    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">
                <div class="block">
                    <h4>PRODUCT DETAILS</h4>

                    <div class="panel-body">
                        <!-- Row 1 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Product Name :<asp:RequiredFieldValidator ID="reqName" ControlToValidate="txtName" runat="server"
                                    ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtName" runat="server" class="form-control"></asp:TextBox>
                            </div>


                            <label class="col-md-2 control-label">
                                Product Code :
                                <asp:RequiredFieldValidator ID="reqProductCode" ControlToValidate="txtProductCode" runat="server"
                                    ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtProductCode" runat="server" class="form-control"></asp:TextBox>
                            </div>

                        </div>

                        <!-- Row 2 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Category :  
                                <asp:RequiredFieldValidator ID="reqCategory" ControlToValidate="txtCategory" runat="server"
                                    ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtCategory" runat="server" class="form-control"></asp:TextBox>
                            </div>


                            <label class="col-md-2 control-label">SKU :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtSKU" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 3 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Price :
                                <asp:RequiredFieldValidator ID="reqPrice" ControlToValidate="txtPrice" runat="server"
                                    ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">

                                <asp:TextBox ID="txtPrice" runat="server"
                                    CssClass="form-control"
                                    oninput="this.value=this.value.replace(/[^0-9.]/g,'').replace(/(\..*)\./g,'$1');"></asp:TextBox>
                            </div>



                            <label class="col-md-2 control-label">
                                Current Cost :<asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtCurrentCost" runat="server"
                                    ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtCurrentCost" runat="server" class="form-control" oninput="this.value=this.value.replace(/[^0-9.]/g,'').replace(/(\..*)\./g,'$1');"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 4 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Stock Volume :</label>
                            <div class="col-md-3">

                                <asp:TextBox ID="txtStockVolume" runat="server" class="form-control" oninput="this.value=this.value.replace(/[^0-9.]/g,'').replace(/(\..*)\./g,'$1');"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Stock Weight :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtStockWeight" runat="server" class="form-control" oninput="this.value=this.value.replace(/[^0-9.]/g,'').replace(/(\..*)\./g,'$1');"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 5 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Quantity On Hand :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtQuantityOnHand" runat="server" class="form-control" oninput="this.value=this.value.replace(/[^0-9.]/g,'').replace(/(\..*)\./g,'$1');"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Supplier Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtSupplierName" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 6 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Vendor Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtVendorName" runat="server" class="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">Vendor Part Number :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtVendorPartNumber" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 7 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Valid From :</label>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <asp:TextBox ID="txtValidFrom" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                                        oninput="this.value=this.value
                .replace(/[^0-9-]/g,'')
                .replace(/^(\d{4})(\d)/,'$1-$2')
                .replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
                .substring(0,10);"></asp:TextBox>
                                    <span class="input-group-addon add-on"><span class="glyphicon glyphicon-calendar"></span></span>
                                </div>
                            </div>

                            <label class="col-md-2 control-label">Valid To :</label>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <asp:TextBox ID="txtValidTo" runat="server" class="form-control datepicker" placeholder="yyyy-mm-dd"
                                        oninput="this.value=this.value
                .replace(/[^0-9-]/g,'')
                .replace(/^(\d{4})(\d)/,'$1-$2')
                .replace(/^(\d{4}-\d{2})(\d)/,'$1-$2')
                .substring(0,10);"></asp:TextBox>
                                    <span class="input-group-addon add-on"><span class="glyphicon glyphicon-calendar"></span></span>
                                </div>
                            </div>
                        </div>

                        <!-- Row 8 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Product URL :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtProductUrl" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <asp:RegularExpressionValidator ID="valUrl" runat="server" ControlToValidate="txtProductUrl"
                                ValidationExpression="https?://.+" ErrorMessage="*"
                                CssClass="help-block" ValidationGroup="a"></asp:RegularExpressionValidator>

                            <label class="col-md-2 control-label">Description :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtDescription" runat="server" class="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                            </div>
                        </div>
                        <label class="col-md-2 control-label">
                            Product Type :<asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddlProductType" runat="server"
                                ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlProductType" runat="server" CssClass="form-control">
                                <asp:ListItem Text="-- Select --" Value=""></asp:ListItem>
                                <asp:ListItem Text="FG" Value="FG"></asp:ListItem>
                                <asp:ListItem Text="Raw Material" Value="Raw Material"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div id="unitWrapper" style="display: none;">

                            <label class="col-md-2 control-label">
                                Unit :<asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="ddlunit" runat="server"
                                ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a"  EnableClientScript="true"></asp:RequiredFieldValidator>
   
                            </label>

                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlunit" runat="server" CssClass="form-control select"></asp:DropDownList>
                            </div>

                        </div>
                    </div>

                    <!-- SUBMIT BUTTON -->

                </div>
            </div>
        </div>
    </div>
    <div class="header_main">
        <h2>Product List</h2>
    </div>
    <div class="uploadcontent">
        <asp:GridView OnRowCreated="gvHover_RowCreated" AutoGenerateColumns="False" AllowPaging="false"
            ID="grdProducts" CssClass="grdcss" runat="server" OnRowCommand="grdProducts_RowCommand"
            OnRowEditing="grdProducts_RowEditing" OnPageIndexChanging="grdProducts_PageIndexChanging"
            OnRowDataBound="grdProducts_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Product Code">
                    <ItemTemplate>
                        <asp:Label ID="lblProductCode" runat="server" Text='<%# Bind("ProductCode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Name">
                    <ItemTemplate>
                        <asp:Label ID="lblName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Category">
                    <ItemTemplate>
                        <asp:Label ID="lblCategory" runat="server" Text='<%# Bind("Category") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SKU">
                    <ItemTemplate>
                        <asp:Label ID="lblSKU" runat="server" Text='<%# Bind("SKU") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Price">
                    <ItemTemplate>
                        <asp:Label ID="lblPrice" runat="server" Text='<%# Bind("Price") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Current Cost">
                    <ItemTemplate>
                        <asp:Label ID="lblCurrentCost" runat="server" Text='<%# Bind("CurrentCost") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Stock Volume">
                    <ItemTemplate>
                        <asp:Label ID="lblStockVolume" runat="server" Text='<%# Bind("StockVolume") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Stock Weight">
                    <ItemTemplate>
                        <asp:Label ID="lblStockWeight" runat="server" Text='<%# Bind("StockWeight") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantity On Hand">
                    <ItemTemplate>
                        <asp:Label ID="lblQuantityOnHand" runat="server" Text='<%# Bind("QuantityOnHand") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--            <asp:TemplateField HeaderText="Supplier">
                <ItemTemplate>
                    <asp:Label ID="lblSupplierName" runat="server" Text='<%# Bind("SupplierName") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Vendor">
                <ItemTemplate>
                    <asp:Label ID="lblVendorName" runat="server" Text='<%# Bind("VendorName") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Vendor Part Number">
                <ItemTemplate>
                    <asp:Label ID="lblVendorPartNumber" runat="server" Text='<%# Bind("VendorPartNumber") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Product URL">
                    <ItemTemplate>
                        <asp:HyperLink ID="hlProductUrl" runat="server" NavigateUrl='<%# Bind("ProductUrl") %>' Text="Link" Target="_blank"></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="State Code">
                    <ItemTemplate>
                        <asp:Label ID="lblStateCode" runat="server" Text='<%# Bind("StateCode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderText="Valid From">
                <ItemTemplate>
                    <asp:Label ID="lblValidFromDate" runat="server" Text='<%# Bind("ValidFromDate") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Valid To">
                <ItemTemplate>
                    <asp:Label ID="lblValidToDate" runat="server" Text='<%# Bind("ValidToDate") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>--%>
                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="btnModify" CssClass="mainlogbtn editbtn" runat="server" CausesValidation="false"
                            Text="Modify" CommandArgument='<%# Bind("ProductId") %>' CommandName="Modify" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ShowHeader="False">

                    <ItemTemplate>
                        <asp:Button ID="btnactive" CssClass="mainlogbtn_active" CausesValidation="false" CommandName="Active"
                            runat="server" CommandArgument='<%# Bind("ProductId")%>' Text="Active"></asp:Button>


                        <asp:Button ID="btninactive" CssClass="mainlogbtn_inactive" CausesValidation="false" CommandName="Inactive"
                            runat="server" CommandArgument='<%# Bind("ProductId")%>' Text="Inactive"></asp:Button>

                    </ItemTemplate>
                </asp:TemplateField>
                <%--<asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="btnDelete"
                            runat="server"
                            CssClass="btn btn-danger"
                            Text="Delete"
                            CommandName="Delete"
                            CommandArgument='<%# Eval("ProductId") %>'
                            CausesValidation="false"
                            OnClientClick="return confirm('Are you sure you want to delete this Product?');" />
                    </ItemTemplate>
                </asp:TemplateField>--%>
            </Columns>
            <PagerSettings Position="TopAndBottom" />
            <PagerStyle VerticalAlign="Bottom" HorizontalAlign="Right" />
        </asp:GridView>
    </div>


</asp:Content>


