<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="AddUser.aspx.cs" Inherits="AddUser" %>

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


    <style>
        .block {
            margin-bottom: 30px;
            padding: 20px;
            border: 1px solid #ddd;
            border-radius: 5px;
            background-color: #fff;
        }

        .header_main {
            margin-top: 40px;
            margin-bottom: 20px;
        }

        .grdcss th, .grdcss td {
            padding: 8px 12px;
            border: 1px solid #ddd;
        }

        .grdcss {
            border-collapse: collapse;
            width: 100%;
            background-color: #fff;
        }

        .btn {
            margin-right: 5px;
        }
    </style>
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
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- PAGE TITLE -->
    <div class="page-title">
        <h2><span class="fa fa-user"></span>User Form</h2>
            <div class="btn-group pull-right" style="display: flex; gap: 5px;">
      
            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" ValidationGroup="a" />
      
    </div>
    </div>

    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">

                <!-- USER DETAILS BLOCK -->
                <!-- USER DETAILS BLOCK -->
                <div class="block">
                    <h4>USER DETAILS</h4>
                    <div class="panel-body">

                        <!-- Row 1: Profile Photo + Salutation + First Name + Middle Name -->
                        <!-- Row 1: Profile Photo + Salutation + First Name + Middle Name -->
                        <!-- Row 1: Profile Photo + Salutation + First Name + Middle Name -->
                        <div class="form-group row align-items-center">

                            <label class="col-md-2 col-form-label">Profile Photo :</label>
                            <div class="col-md-4">
                                <asp:Image ID="imgProfile" runat="server"
                                    Width="120"
                                    Height="120"
                                    Style="border: 1px solid #ccc; margin-bottom: 5px;"
                                    Visible="false" />
                                <asp:HiddenField ID="hdnOldPhoto" runat="server" />
                                <asp:FileUpload ID="fuProfilePhoto" runat="server" CssClass="form-control" />
                            </div>
                            <label class="col-md-2 col-form-label">Salutation :</label>
                            <div class="col-md-4">
                                <asp:DropDownList ID="ddlSalutation" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Mr." />
                                    <asp:ListItem Text="Mrs." />
                                    <asp:ListItem Text="Ms." />
                                    <asp:ListItem Text="Dr." />
                                </asp:DropDownList>
                            </div>




                        </div>



                        <!-- Row 2: Last Name + Full Name -->
                        <div class="form-group row">
                            <label class="col-md-2 col-form-label">First Name :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
                                <asp:RequiredFieldValidator
                                    ID="RequiredFieldValidator4"
                                    runat="server"
                                    ControlToValidate="txtFirstName"
                                    ErrorMessage="First Name is required"
                                    CssClass="help-block"
                                    ValidationGroup="a"
                                    Display="Dynamic">
                                </asp:RequiredFieldValidator>
                            </div>

                            <label class="col-md-2 col-form-label">Last Name :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" />
                                <!-- Required Field Validator -->
                                <asp:RequiredFieldValidator
                                    ID="RequiredFieldValidator3"
                                    runat="server"
                                    ControlToValidate="txtLastName"
                                    ErrorMessage="Last Name is required"
                                    CssClass="help-block"
                                    ValidationGroup="a">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <!-- Row 3: Mobile + Home Phone -->
                        <div class="form-group row">
                            <label class="col-md-2 col-form-label">Mobile :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtMobilePhone" runat="server" CssClass="form-control" />

                                <!-- Required Field Validator -->
                                <asp:RequiredFieldValidator ID="reqtxtMobilePhone"
                                    runat="server"
                                    ControlToValidate="txtMobilePhone"
                                    CssClass="help-block"
                                    ErrorMessage="Mobile No is required"
                                    ValidationGroup="a">
                                </asp:RequiredFieldValidator>

                                <!-- Regular Expression Validator -->
                                <asp:RegularExpressionValidator ID="revtxtMobilePhone"
                                    runat="server"
                                    ControlToValidate="txtMobilePhone"
                                    ValidationExpression="^[6-9]\d{9}$"
                                    ErrorMessage="Invalid Mobile Number"
                                    CssClass="help-block"
                                    ValidationGroup="a">
                                </asp:RegularExpressionValidator>
                            </div>



                            <label class="col-md-2 col-form-label">Home Phone :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtHomePhone" runat="server" CssClass="form-control" />
                            </div>
                        </div>

                        <!-- Row 4: Email + Mobile Alert Email -->
                        <div class="form-group row">
                            <label class="col-md-2 col-form-label">Email :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
                                <asp:RegularExpressionValidator
                                    ID="revEmail"
                                    runat="server"
                                    ControlToValidate="txtEmail"
                                    ErrorMessage="Please enter a valid email address"
                                    CssClass="text-danger"
                                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                    ValidationGroup="a">
                                </asp:RegularExpressionValidator>
                            </div>

                            <label class="col-md-2 col-form-label">Mobile Alert Email :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtMobileAlertEmail" runat="server" CssClass="form-control" />
                            </div>
                        </div>

                        <!-- Row 5: Password + Skills -->
                        <div class="form-group row">
                            <label class="col-md-2 col-form-label">Password :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" />
                            </div>

                            <label class="col-md-2 col-form-label">Skills :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtSkills" runat="server" CssClass="form-control" />
                            </div>
                        </div>

                        <!-- Row 6: Employee Code + Gov ID -->
                        <div class="form-group row">
                            <label class="col-md-2 col-form-label">Employee Code :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtEmployeeCode" runat="server" CssClass="form-control" />
                                <asp:RequiredFieldValidator
                                    ID="RequiredFieldValidator1"
                                    runat="server"
                                    ControlToValidate="txtEmployeeCode"
                                    ErrorMessage="Employee Code is required"
                                    CssClass="help-block"
                                    ValidationGroup="a">
                                </asp:RequiredFieldValidator>
                            </div>

                            <label class="col-md-2 col-form-label">Gov ID :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtGovernmentId" runat="server" CssClass="form-control" />
                            </div>
                        </div>

                        <!-- Row 7: Disabled Reason + Is Disabled -->
                        <div class="form-group row">
                            <label class="col-md-2 col-form-label">User ID :</label>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtUserId" runat="server" CssClass="form-control" />
                                <asp:RequiredFieldValidator
                                    ID="RequiredFieldValidator2"
                                    runat="server"
                                    ControlToValidate="txtUserId"
                                    ErrorMessage="User Id is required"
                                    CssClass="help-block"
                                    ValidationGroup="a">
                                </asp:RequiredFieldValidator>
                            </div>

                            <label class="col-md-2 col-form-label">Is Disabled :</label>
                            <div class="col-md-2">
                                <asp:CheckBox ID="chkIsDisabled" runat="server" />
                            </div>
                        </div>

                        <div class="form-group row">
                            <label class="col-md-2 col-form-label">Disabled Reason :</label>
                            <div class="col-md-6">
                                <asp:TextBox ID="txtDisabledReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                            </div>


                        </div>

                        <!-- Submit Button -->
                    

                    </div>
                </div>


                <!-- USER LIST GRID -->
                <div class="header_main">
                    <h2>User List</h2>
                </div>
                <div class="uploadcontent">

                    <asp:GridView ID="grdUsers" runat="server" CssClass="grdcss"
                        AutoGenerateColumns="False"
                        OnRowDataBound="grdUsers_RowDataBound"
                        OnRowCommand="grdUsers_RowCommand"
                        OnRowDeleting="grdUsers_RowDeleting">

                        <Columns>
                            <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                            <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:BoundField DataField="MobilePhone" HeaderText="Mobile" />
                            <asp:TemplateField ShowHeader="False">
                                <ItemTemplate>
                                    <asp:Button ID="btnModify" runat="server" CssClass="btn btn-info" Text="Modify" CommandName="Modify" CommandArgument='<%# Bind("SystemUserId") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                           <%-- <asp:TemplateField ShowHeader="False">
                                <ItemTemplate>
                                    <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger" Text="Delete" CommandName="Delete" CommandArgument='<%# Bind("SystemUserId") %>' OnClientClick="return confirm('Are you sure you want to delete this user?');" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:TemplateField ShowHeader="False">
                                <ItemTemplate>
                                    <asp:Button ID="btnActive" runat="server"
                                        Text="Active"
                                        CssClass="mainlogbtn_active"
                                        CommandName="Active"
                                        CommandArgument='<%# Eval("SystemUserId") %>' />

                                    <asp:Button ID="btnInactive" runat="server"
                                        Text="Inactive"
                                        CssClass="mainlogbtn_inactive"
                                        CommandName="Inactive"
                                        CommandArgument='<%# Eval("SystemUserId") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                    </asp:GridView>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
