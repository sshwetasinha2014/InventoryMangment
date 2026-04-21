<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="Registration" %>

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
    <!-- DATA TABLE -->
    <script type="text/javascript" src="js/plugins/datatables/jquery.dataTables.min.js"></script>
    <!-- DATA TABLE -->
    <script type="text/javascript" src="js/plugins.js"></script>
    <script type="text/javascript" src="js/actions.js"></script>
    <!-- END TEMPLATE -->

    <%--  <script type="text/javascript">
            var jvalidate = $("#jvalidate").validate({
                ignore: [],
                rules: {
                    login: {
                        required: true,
                        minlength: 2,
                        maxlength: 8
                    },
                    password: {
                        required: true,
                        minlength: 5,
                        maxlength: 10
                    },
                    're-password': {
                        required: true,
                        minlength: 5,
                        maxlength: 10,
                        equalTo: "#password2"
                    },
                    age: {
                        required: true,
                        min: 18,
                        max: 100
                    },
                    email: {
                        required: true,
                        email: true
                    },
                    date: {
                        required: true,
                        date: true
                    },
                    credit: {
                        required: true,
                        creditcard: true
                    },
                    site: {
                        required: true,
                        url: true
                    }
                }
            });

        </script>--%>

    <!-- END SCRIPTS -->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <ul class="breadcrumb">
    </ul>
    <!-- END BREADCRUMB -->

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
                    <h4>CUSTOMER</h4>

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
                                <asp:TextBox ID="txtFirstName" runat="server" class="form-control"></asp:TextBox>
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
                                <asp:TextBox ID="txtPinCode" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ControlToValidate="txtPinCode" runat="server" CssClass="help-block"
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

                    <h4>PRODUCT</h4>

                    <div class="panel-body">
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Product Name :</label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlProductName" runat="server" class="form-control select" data-live-search="true">
                                    <asp:ListItem Text="Mr." Value="Mr."></asp:ListItem>
                                    <asp:ListItem Text="Mrs." Value="Mrs."></asp:ListItem>
                                    <asp:ListItem Text="Ms." Value="Ms."></asp:ListItem>
                                    <asp:ListItem Text="Dr." Value="Dr."></asp:ListItem>
                                    <asp:ListItem Text="M/S." Value="M/S."></asp:ListItem>

                                </asp:DropDownList>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ControlToValidate="txtSerialNo" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>

                            <label class="col-md-2 control-label">Serial Number :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtSerialNo" runat="server" class="form-control"></asp:TextBox>

                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ControlToValidate="txtSerialNo" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Installation Date :</label>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <asp:TextBox ID="txtTnsDate" runat="server" class="form-control datepicker"></asp:TextBox>
                                    <span class="input-group-addon add-on"><span class="glyphicon glyphicon-calendar"></span></span>

                                </div>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ControlToValidate="txtTnsDate" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>


                            <label class="col-md-2 control-label">Purchase Date :</label>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <asp:TextBox ID="txtPurchaseDate" runat="server" class="form-control datepicker"></asp:TextBox>
                                    <span class="input-group-addon add-on"><span class="glyphicon glyphicon-calendar"></span></span>
                                </div>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ControlToValidate="txtPurchaseDate" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>

                        </div>
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Raw Water TDS :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtRowTds" runat="server" class="form-control"></asp:TextBox>

                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" ControlToValidate="txtRowTds" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>

                            <label class="col-md-2 control-label">RO Water TDS :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtRoTds" runat="server" class="form-control"></asp:TextBox>

                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" ControlToValidate="txtRoTds" runat="server" CssClass="help-block"
                                ErrorMessage="*" ValidationGroup="a">
                            </asp:RequiredFieldValidator>
                        </div>

                    </div>

                    <div class="btn-group pull-right">

                        <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" Text="Submit" ValidationGroup="a"></asp:Button>
                    </div>
                </div>

                <!-- END JQUERY VALIDATION PLUGIN -->
            </div>
        </div>


    </div>
    <!-- END PAGE CONTENT WRAPPER -->

        <div class="header_main">
        <h2>
            
        </h2>
    </div>
         
    <div class="page-content-wrap">                
    
     <div class="row">
         <div class="col-md-12">
    
             <!-- START DEFAULT DATATABLE -->
             <div class="panel panel-default">
                 <div class="panel-heading">                                
                     <h3 class="panel-title">Default</h3>
                     <ul class="panel-controls">
                         <li><a href="#" class="panel-collapse"><span class="fa fa-angle-down"></span></a></li>
                         <li><a href="#" class="panel-refresh"><span class="fa fa-refresh"></span></a></li>
                         <li><a href="#" class="panel-remove"><span class="fa fa-times"></span></a></li>
                     </ul>                                
                 </div>
                 <div class="panel-body">
                     <table class="table datatable">
                         <thead>
                             <tr>
                                 <th>Name</th>
                                 <th>Position</th>
                                 <th>Office</th>
                                 <th>Age</th>
                                 <th>Start date</th>
                                 <th>Salary</th>
                             </tr>
                         </thead>
                         <tbody>
                             <tr>
                                 <td>Tiger Nixon</td>
                                 <td>System Architect</td>
                                 <td>Edinburgh</td>
                                 <td>61</td>
                                 <td>2011/04/25</td>
                                 <td>$320,800</td>
                             </tr>
                             <tr>
                                 <td>Garrett Winters</td>
                                 <td>Accountant</td>
                                 <td>Tokyo</td>
                                 <td>63</td>
                                 <td>2011/07/25</td>
                                 <td>$170,750</td>
                             </tr>
                             <tr>
                                 <td>Ashton Cox</td>
                                 <td>Junior Technical Author</td>
                                 <td>San Francisco</td>
                                 <td>66</td>
                                 <td>2009/01/12</td>
                                 <td>$86,000</td>
                             </tr>
                             <tr>
                                 <td>Cedric Kelly</td>
                                 <td>Senior Javascript Developer</td>
                                 <td>Edinburgh</td>
                                 <td>22</td>
                                 <td>2012/03/29</td>
                                 <td>$433,060</td>
                             </tr>
                             <tr>
                                 <td>Airi Satou</td>
                                 <td>Accountant</td>
                                 <td>Tokyo</td>
                                 <td>33</td>
                                 <td>2008/11/28</td>
                                 <td>$162,700</td>
                             </tr>
                             
                         </tbody>
                     </table>
                 </div>
             </div>
             <!-- END DEFAULT DATATABLE -->
             </div>
         </div>
     </div>
    


                      
                
</asp:Content>

