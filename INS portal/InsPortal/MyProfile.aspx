<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MyProfile.aspx.cs" Inherits="MyProfile" %>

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
            $("input[type=text]").prop("disabled",true).css("background","#F9F9F9");
            $("button[data-toggle='dropdown']").prop("disabled", true);
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <ul class="breadcrumb">
    </ul>

    <!-- PAGE TITLE -->
    <div class="page-title">
        <h2><span class="fa fa-arrow-circle-o-left"></span>Form Elements</h2>
    </div>
    <!-- END PAGE TITLE -->
    <!-- PAGE CONTENT WRAPPER -->
    <div class="page-content-wrap">

        <div class="row">
            <div class="col-md-12">

                <!-- START JQUERY VALIDATION PLUGIN -->
                <div class="block">
                    <h4>USER DETAILS</h4>

                    <div class="panel-body">
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Default</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlSalutation" runat="server" class="form-control select" Style="width: 200px">
                                    <asp:ListItem Text="Mr." Value="Mr."></asp:ListItem>
                                    <asp:ListItem Text="Mrs." Value="Mrs."></asp:ListItem>
                                    <asp:ListItem Text="Ms." Value="Ms."></asp:ListItem>
                                    <asp:ListItem Text="Dr." Value="Dr."></asp:ListItem>
                                    <asp:ListItem Text="M/S." Value="M/S."></asp:ListItem>

                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">First Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtFirstName" runat="server" class="form-control" ></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtFirstName" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>

                            <label class="col-md-2 control-label">Last Name :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtLastName" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtLastName" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Emai Id :</label>
                            <div class="col-md-8">
                                <asp:TextBox ID="txtEmaiId" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmaiId" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Mobile Number :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtMobileNo" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtMobileNo" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>

                            <label class="col-md-2 control-label">Phone Number :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtPhoneNo" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="txtPhoneNo" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <h4>ADDRESS</h4>

                    <div class="panel-body">
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Address Line 1 :</label>
                            <div class="col-md-8">
                                <asp:TextBox ID="txtAddress1" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ControlToValidate="txtAddress1" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Address Line 2 :</label>
                            <div class="col-md-8">
                                <asp:TextBox ID="txtAddress2" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ControlToValidate="txtAddress2" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Pin Code :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlPinCode" runat="server" class="form-control select" data-live-search="true">
                                    <asp:ListItem Text="11011" Value="11011"></asp:ListItem>
                                    <asp:ListItem Text="11012" Value="11012"></asp:ListItem>
                                    <asp:ListItem Text="11013" Value="11013"></asp:ListItem>
                                    <asp:ListItem Text="11014" Value="11014"></asp:ListItem>
                                    <asp:ListItem Text="11015" Value="11015"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ControlToValidate="ddlPinCode" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">City :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlCity" runat="server" class="form-control select" data-live-search="true">
                                    <asp:ListItem Text="Mr." Value="Mr."></asp:ListItem>
                                    <asp:ListItem Text="Mrs." Value="Mrs."></asp:ListItem>
                                    <asp:ListItem Text="Ms." Value="Ms."></asp:ListItem>
                                    <asp:ListItem Text="Dr." Value="Dr."></asp:ListItem>
                                    <asp:ListItem Text="M/S." Value="M/S."></asp:ListItem>

                                </asp:DropDownList>
                            </div>

                            <label class="col-md-2 control-label">State :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlState" runat="server" class="form-control select" data-live-search="true">
                                    <asp:ListItem Text="Mr." Value="Mr."></asp:ListItem>
                                    <asp:ListItem Text="Mrs." Value="Mrs."></asp:ListItem>
                                    <asp:ListItem Text="Ms." Value="Ms."></asp:ListItem>
                                    <asp:ListItem Text="Dr." Value="Dr."></asp:ListItem>
                                    <asp:ListItem Text="M/S." Value="M/S."></asp:ListItem>

                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div style="display:none;" class="btn-group pull-right">
                        <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" Text="Submit" ValidationGroup="a"></asp:Button>
                    </div>
                </div>

                <!-- END JQUERY VALIDATION PLUGIN -->
            </div>
        </div>


    </div>
    <!-- END PAGE CONTENT WRAPPER -->

</asp:Content>

