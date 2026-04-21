<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master"  CodeFile="AddContact.aspx.cs" Inherits="AddContact" %>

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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<div class="page-title">
    <h2>Contacts Form</h2>
        <div class="btn-group pull-right">
    <asp:Button ID="btnSubmit" runat="server" Text="Save Contact" CssClass="btn btn-primary"  OnClick="btnSubmit_Click"
        ValidationGroup="a" />
</div>
</div>
    
               
<div class="page-content-wrap">
    <div class="row">
        <div class="col-md-12">
            <div class="block">
                <h4>CONTACT DETAILS</h4>
                <div class="panel-body">
                    <div class="col-md-12">
                        <label class="col-md-2 control-label">Salutation:</label>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlSalutation" runat="server" CssClass="form-control select">
                                <asp:ListItem Text="Mr." Value="Mr."></asp:ListItem>
                                <asp:ListItem Text="Ms." Value="Ms."></asp:ListItem>
                                <asp:ListItem Text="Mrs." Value="Mrs."></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <label class="col-md-2 control-label">
                            First Name: <asp:RequiredFieldValidator ID="reqFirstName" runat="server" ControlToValidate="txtFirstName" 
                                ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a" />
                        </label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-md-12">
                        <label class="col-md-2 control-label">Middle Name:</label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtMiddleName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <label class="col-md-2 control-label">Last Name:</label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-md-12">
                        <label class="col-md-2 control-label">
                            Mobile Phone: <asp:RequiredFieldValidator ID="reqMobile" runat="server" ControlToValidate="txtMobilePhone" 
                                ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a" />
                        </label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtMobilePhone" runat="server" CssClass="form-control" onkeypress="return allowNumbersOnly(event)"></asp:TextBox>
                        </div>

                        <label class="col-md-2 control-label">Email ID:<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEmailId" 
                                ForeColor="Red" Display="Dynamic" ErrorMessage="*" ValidationGroup="a" /></label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtEmailId" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmailId" 
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" 
                                ErrorMessage="Invalid Email" ForeColor="Red" Display="Dynamic" ValidationGroup="a" />
                        </div>
                    </div>

                    <div class="col-md-12">
                        <label class="col-md-2 control-label">Job Title:</label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtJobTitle" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <label class="col-md-2 control-label">Department:</label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtDepartment" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>

            <div class="block">
                <h4>ADDITIONAL INFORMATION</h4>
                <div class="panel-body">
                    <div class="col-md-12">
                        <label class="col-md-2 control-label">Account Name:<asp:RequiredFieldValidator ID="reqAccount" runat="server" ControlToValidate="ddlAccountId" 
       InitialValue="0" ForeColor="Red" ErrorMessage="*" ValidationGroup="a" /></label>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlAccountId" runat="server" CssClass="form-control select" data-live-search="true">
                            </asp:DropDownList>
                         
                        </div>

                        <label class="col-md-2 control-label">Birth Date:</label>
                        <div class="col-md-3">
                            <div class="input-group">
                                <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control datepicker"></asp:TextBox>
                                <span class="input-group-addon"><span class="glyphicon glyphicon-calendar"></span></span>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-12">
                        <label class="col-md-2 control-label">Gender:</label>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control select">
                                <asp:ListItem Text="Male" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Female" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Other" Value="3"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <label class="col-md-2 control-label">Annual Income:</label>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtAnnualIncome" runat="server" CssClass="form-control" onkeypress="return allowNumbersOnly(event)"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-md-12">
                        <label class="col-md-2 control-label">Description:</label>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
    <!-- ACCOUNT LIST GRID -->
<div class="header_main">
    <h2>Contact List</h2>
</div>
<div class="uploadcontent">
    <asp:GridView ID="grdContact" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
        OnRowCommand="grdContact_RowCommand" OnRowDataBound="grdContact_RowDataBound" AllowPaging="True" PageSize="10"
        OnPageIndexChanging="grdContact_PageIndexChanging">
        <Columns>
            <asp:BoundField DataField="CustomerCode" HeaderText="Customer Code" />
               <asp:BoundField DataField="ContactPersonName" HeaderText="Contact Name" />
            <asp:BoundField DataField="MobilePhone" HeaderText="Mobile Phone" />
  
            <asp:BoundField DataField="EmailId" HeaderText="Email" />
         
         
            <asp:TemplateField HeaderText="State Code">
                <ItemTemplate>
                    <asp:Label ID="lblStateCode" runat="server" Text='<%# Bind("StateCode") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField ShowHeader="False">
                <ItemTemplate>
                    <asp:Button ID="btnModify"  CssClass="mainlogbtn editbtn"  runat="server" Text="Modify" CommandName="Modify" CommandArgument='<%# Bind("ContactId") %>' />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField ShowHeader="False">

                <ItemTemplate>
                    <asp:Button ID="btnactive" CssClass="mainlogbtn_active" CausesValidation="false" CommandName="Active"
                        runat="server" CommandArgument='<%# Bind("ContactId")%>' Text="Active"></asp:Button>


                    <asp:Button ID="btninactive" CssClass="mainlogbtn_inactive" CausesValidation="false" CommandName="Inactive"
                        runat="server" CommandArgument='<%# Bind("ContactId")%>' Text="Inactive"></asp:Button>

                </ItemTemplate>
            </asp:TemplateField>
            <%-- <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="btnDelete" CssClass="btn btn-danger" runat="server" Text="Delete" CommandName="Delete" CommandArgument='<%# Bind("AccountId") %>' OnClientClick="return confirm('Are you sure you want to delete this Account?');" />
                    </ItemTemplate>
                </asp:TemplateField>--%>
        </Columns>
    </asp:GridView>
</div>
    </asp:Content>