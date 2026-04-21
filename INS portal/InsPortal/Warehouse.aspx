<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Warehouse.aspx.cs" Inherits="Warehouse" %>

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

            $('#<%=ddlPinCode.ClientID%>').change(function () {

                var pinCode = $(this).val();

                if (pinCode !== '0') {
                    $.ajax({
                        type: 'POST',
                        url: 'Warehouse.aspx/GetCityStateByPinCode',
                        data: JSON.stringify({ pinCode: pinCode }),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',

                        success: function (response) {
                            var data = response.d;
                            if (data) {
                                $('#<%=ddlCity.ClientID%>').val(data.City).change();
                                $('#<%=ddlState.ClientID%>').val(data.State).change();
                            }
                        }
                    });
                }
                else {
                    $('#<%=ddlCity.ClientID%>').val('0');
                    $('#<%=ddlState.ClientID%>').val('0');
                }
            });

        });
    </script>



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb"></ul>

    <!-- PAGE TITLE -->
    <div class="page-title">
        <h2><span class="fa fa-building"></span>Warehouse Form</h2>
        <div class="btn-group pull-right" style="display: flex; gap: 5px;">
    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" ValidationGroup="a" />

</div>
    </div>
    
    <!-- PAGE CONTENT WRAPPER -->
    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">
                <div class="block">
                    <h4>GENERAL DETAILS</h4>

                    <div class="panel-body">
                        <!-- Row 1 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Warehouse Name :
                                <asp:RequiredFieldValidator
                                    ID="reqName"
                                    runat="server"
                                    ControlToValidate="txtName"
                                    ErrorMessage=" *"
                                    ForeColor="Red"
                                    Display="Dynamic"
                                    ValidationGroup="a" /></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <label class="col-md-2 control-label">
                                Warehouse Code :    
                                <asp:RequiredFieldValidator
                                    ID="reqWarehouseCode"
                                    runat="server"
                                    ControlToValidate="txtWarehouseCode"
                                    ErrorMessage=" *"
                                    ForeColor="Red"
                                    Display="Dynamic"
                                    ValidationGroup="a" /></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtWarehouseCode" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Row 2 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Contact Person :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtContactPerson" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">
                                Contact Number :
                                <asp:RequiredFieldValidator
                                    ID="reqtxtContactNumber"
                                    runat="server"
                                    ControlToValidate="txtContactNumber"
                                    ErrorMessage=" *"
                                    ForeColor="Red"
                                    Display="Dynamic"
                                    ValidationGroup="a" />

                            </label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtContactNumber" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <asp:RegularExpressionValidator ID="revtxtContactNumber"
                                runat="server"
                                ControlToValidate="txtContactNumber"
                                ValidationExpression="^[6-9]\d{9}$"
                                ErrorMessage="Invalid Contact Number"
                                ForeColor="Red"
                                Display="Dynamic"
                                ValidationGroup="a">
                            </asp:RegularExpressionValidator>
                            <!-- Regular Expression Validator -->


                        </div>
                        <!-- Row 2 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Pan Number :</label>
                            <div class="col-md-3">
                                <%--   <asp:TextBox ID="txtPanNumber" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                <asp:TextBox ID="txtPanNumber" runat="server" CssClass="form-control"
                                    oninput="this.value = this.value.toUpperCase();"
                                    MaxLength="10"
                                    Placeholder="Enter PAN Number (e.g., ABCDE1234F)">
                                </asp:TextBox>
                            </div>
                            <asp:RegularExpressionValidator
                                ID="revPanNumber"
                                runat="server"
                                ControlToValidate="txtPanNumber"
                                ValidationExpression="^$|^[A-Z]{5}[0-9]{4}[A-Z]{1}$"
                                ErrorMessage="Invalid PAN Number"
                                CssClass="help-block"
                                ValidationGroup="a">
                            </asp:RegularExpressionValidator>
                        </div>

                    </div>

                </div>

                <div class="block">
                    <h4>ADDRESS DETAILS</h4>

                    <div class="panel-body">
                        <!-- Row 1 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Address Line1 :
                                <asp:RequiredFieldValidator ID="reqAddressLine1" ControlToValidate="txtAddressLine1" runat="server"
                                    ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtAddressLine1" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>


                            <label class="col-md-2 control-label">
                                Address Line2 :<asp:RequiredFieldValidator ID="reqAddressLine2" ControlToValidate="txtAddressLine2" runat="server"
                                    ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtAddressLine2" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                        </div>

                        <!-- Row 2 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Landmark :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtLandmark" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>


                            <label class="col-md-2 control-label">
                                Pin Code :<asp:RequiredFieldValidator ID="reqPinCode" ControlToValidate="ddlPinCode" InitialValue="0"
                                    runat="server" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlPinCode" runat="server" CssClass="form-control select">
                                </asp:DropDownList>


                            </div>

                        </div>

                        <!-- Row 3 -->
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                City :
                                <asp:RequiredFieldValidator ID="reqCity" ControlToValidate="ddlCity" InitialValue="0"
                                    runat="server" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator>
                            </label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control select">
                                </asp:DropDownList>
                            </div>

                            <label class="col-md-2 control-label">
                                State :
                                <asp:RequiredFieldValidator ID="reqState" ControlToValidate="ddlState" InitialValue="0"
                                    runat="server" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control select">
                                </asp:DropDownList>
                            </div>

                        </div>

                    </div>
                  

                </div>
            </div>
        </div>

        <!-- Warehouse LIST GRID -->
        <div class="header_main">
            <h2>Warehouse List</h2>
        </div>
        <div class="uploadcontent">
            <asp:GridView ID="grdWarehouse" runat="server" AutoGenerateColumns="False" CssClass="grdcss" OnRowCommand="grdWarehouse_RowCommand"
                OnRowEditing="grdWarehouse_RowEditing" OnRowDataBound="grdWarehouse_RowDataBound" OnRowDeleting="grdWarehouse_RowDeleting">

                <Columns>
                    <asp:TemplateField HeaderText="Warehouse Code">
                        <ItemTemplate>
                            <asp:Label ID="lblWarehouseCode" runat="server" Text='<%# Bind("WarehouseCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Warehouse Name">
                        <ItemTemplate>
                            <asp:Label ID="lblName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Contact Number">
                        <ItemTemplate>
                            <asp:Label ID="lblContactNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="StateCode">
                        <ItemTemplate>
                            <asp:Label ID="lblStateCode" runat="server" Text='<%# Bind("StateCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnModify" CssClass="mainlogbtn editbtn" runat="server" CausesValidation="false"
                                Text="Modify" CommandArgument='<%# Bind("WarehouseId") %>' CommandName="Modify" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnActive" CssClass="mainlogbtn_active" runat="server" CausesValidation="false"
                                Text="Active" CommandName="Active" CommandArgument='<%# Bind("WarehouseId") %>' />
                            <asp:Button ID="btnInactive" CssClass="mainlogbtn_inactive" runat="server" CausesValidation="false"
                                Text="Inactive" CommandName="Inactive" CommandArgument='<%# Bind("WarehouseId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--  <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnDelete"
                                runat="server"
                                CssClass="btn btn-danger"
                                Text="Delete"
                                CommandName="Delete"
                                CommandArgument='<%# Eval("WarehouseId") %>'
                                CausesValidation="false"
                                OnClientClick="return confirm('Are you sure you want to delete this warehouse?');" />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>

