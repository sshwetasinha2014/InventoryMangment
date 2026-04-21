<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="AddAccount.aspx.cs" Inherits="AddAccount" %>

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


        function bindPinCodeChange(pinDDL, cityDDL, stateDDL) {
            $(pinDDL).change(function () {
                var pinCode = $(this).val();
                if (pinCode !== '0') {
                    $.ajax({
                        type: 'POST',
                        url: 'AddAccount.aspx/GetCityStateByPinCode',
                        data: JSON.stringify({ pinCode: pinCode }),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        success: function (response) {
                            var data = response.d;
                            if (data) {
                                $(cityDDL).val(data.City).change();
                                $(stateDDL).val(data.State).change();
                            }
                        }
                    });
                } else {
                    $(cityDDL).val('');
                    $(stateDDL).val('');
                }
            });
        }

        $(document).ready(function () {
            $('.select').selectpicker();
            bindPinCodeChange('#<%=ddlPinCode.ClientID%>', '#<%=ddlCity.ClientID%>', '#<%=ddlState.ClientID%>');
    bindPinCodeChange('#<%=ddlshipPinCode.ClientID%>', '#<%=ddlshipCity.ClientID%>', '#<%=ddlshipState.ClientID%>');
});

        function allowNumbersOnly(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;

            // Allow Backspace
            if (charCode == 8)
                return true;

            // Allow numbers 0-9
            if (charCode >= 48 && charCode <= 57)
                return true;

            return false;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   
    <div class="page-title">
    <h2><span class="fa fa-file-invoice"></span> Accounts Form</h2>
    <div class="btn-group pull-right" style="display: flex; gap: 5px;">
        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" 
            Text="Save" OnClick="btnSubmit_Click" ValidationGroup="a" />
        
        <asp:Button ID="btnaddcontact" runat="server" CssClass="btn btn-info" 
            Text="Add Contact" OnClick="btnaddcontact_Click" CausesValidation="false" />
    </div>
</div>
    <div class="page-content-wrap">
        <div class="row">
            <div class="col-md-12">
                <!-- ACCOUNT DETAILS -->
                <div class="block">
                    <h4>ACCOUNT DETAILS</h4>
                    <div class="panel-body">
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Account Name :<asp:RequiredFieldValidator ID="reqName" runat="server" ControlToValidate="txtName" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a" /></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>


                            <asp:Label ID="lblAccountCode" runat="server"
                                CssClass="col-md-2 control-label" Text="Account Code :" />
                            <div class="col-md-3">
                                <asp:TextBox ID="txtAccountCode" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="reqAccountNumber" runat="server" ControlToValidate="txtAccountCode" CssClass="help-block" ErrorMessage="*" ValidationGroup="a" />
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Revenue :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtRevenue" runat="server" CssClass="form-control" onkeypress="return allowNumbersOnly(event)"></asp:TextBox>

                            </div>

                            <label class="col-md-2 control-label">
                                Mobile Number :<asp:RequiredFieldValidator ID="reqtxtMobileNumber" runat="server" ControlToValidate="txtMobileNumber" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a" /></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtMobileNumber" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <asp:RegularExpressionValidator ID="revtxtMobileNumber" runat="server" ControlToValidate="txtMobileNumber" ValidationExpression="^[6-9]\d{9}$" ErrorMessage="Invalid Mobile Number" CssClass="help-block" ValidationGroup="a" />
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Website URL :   
                                <asp:RegularExpressionValidator ID="valUrl" runat="server" ControlToValidate="txtWebSiteURL" ValidationExpression="https?://.+" ErrorMessage="*" ForeColor="Red"
                                    Display="Dynamic" ValidationGroup="a" /></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtWebSiteURL" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>


                            <label class="col-md-2 control-label">Email ID :</label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtEmailId" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <asp:RegularExpressionValidator ID="valEmail" runat="server" ControlToValidate="txtEmailId" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="Invalid Email" CssClass="help-block" ValidationGroup="a" />
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Account Type :<asp:RequiredFieldValidator ID="RequiredFieldValidator6" ControlToValidate="ddlAccountType"
                                    runat="server" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a" />
                            </label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlAccountType" runat="server" class="form-control select" data-live-search="true">
                                    <asp:ListItem Text="Vendor" Value="Vendor"></asp:ListItem>
                                    <asp:ListItem Text="Dealer" Value="Dealer"></asp:ListItem>
                                    <asp:ListItem Text="Distributor" Value="Distributor"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <label class="col-md-2 control-label">Is Private :</label>
                            <div class="col-md-3">
                                <asp:CheckBox ID="chkIsPrivate" runat="server" CssClass="form-control" />
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">Description :</label>
                            <div class="col-md-8">
                                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- ADDRESS DETAILS -->
                <div class="block">
                    <h4>BILLING ADDRESS DETAILS</h4>
                    <div class="panel-body">
                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                Address Line1 :<asp:RequiredFieldValidator ID="reqAddressLine1" ControlToValidate="txtAddressLine1" runat="server" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a" />
                            </label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtAddressLine1" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <label class="col-md-2 control-label">
                                Address Line2 :
                                <asp:RequiredFieldValidator ID="reqAddressLine2" ControlToValidate="txtAddressLine2" runat="server" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a" /></label>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtAddressLine2" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                        </div>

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
                                <asp:DropDownList ID="ddlPinCode" runat="server" CssClass="form-control select" data-live-search="true"></asp:DropDownList>
                            </div>

                        </div>

                        <div class="col-md-12">
                            <label class="col-md-2 control-label">
                                City :<asp:RequiredFieldValidator ID="reqCity" ControlToValidate="ddlCity" InitialValue="0" runat="server" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a" />
                            </label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control select"></asp:DropDownList>
                            </div>

                            <label class="col-md-2 control-label">
                                State :<asp:RequiredFieldValidator ID="reqState" ControlToValidate="ddlState" InitialValue="0" runat="server" ForeColor="Red"
                                    Display="Dynamic" ErrorMessage="*" ValidationGroup="a" /></label>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control select"></asp:DropDownList>
                            </div>
                        </div>
                    </div>

                 
                </div>
                  <div class="col-md-12">
      <div class="checkbox">
          <label>
              <asp:CheckBox ID="chkSameAsBilling" runat="server" Text="Shipping address same as Billing address" AutoPostBack="true" OnCheckedChanged="chkSameAsBilling_CheckedChanged"  />
          </label>
      </div>
  </div>
                  <div class="block">
      <h4>SHIPPING ADDRESS DETAILS</h4>
      <div class="panel-body">
          <div class="col-md-12">
              <label class="col-md-2 control-label">
                  Address Line1 :<asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtshipAddressLine1" runat="server" ForeColor="Red"
                      Display="Dynamic" ErrorMessage="*" ValidationGroup="a" />
              </label>
              <div class="col-md-3">
                  <asp:TextBox ID="txtshipAddressLine1" runat="server" CssClass="form-control"></asp:TextBox>
              </div>

              <label class="col-md-2 control-label">
                  Address Line2 :
                  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtshipAddressLine2" runat="server" ForeColor="Red"
                      Display="Dynamic" ErrorMessage="*" ValidationGroup="a" /></label>
              <div class="col-md-3">
                  <asp:TextBox ID="txtshipAddressLine2" runat="server" CssClass="form-control"></asp:TextBox>
              </div>

          </div>

          <div class="col-md-12">
              <label class="col-md-2 control-label">Landmark :</label>
              <div class="col-md-3">
                  <asp:TextBox ID="txtshiplandmaek" runat="server" CssClass="form-control"></asp:TextBox>
              </div>

              <label class="col-md-2 control-label">
                  Pin Code :<asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="ddlshipPinCode" InitialValue="0"
                      runat="server" ForeColor="Red"
                      Display="Dynamic" ErrorMessage="*" ValidationGroup="a"></asp:RequiredFieldValidator></label>
              <div class="col-md-3">
                  <asp:DropDownList ID="ddlshipPinCode" runat="server" CssClass="form-control select"></asp:DropDownList>
              </div>

          </div>

          <div class="col-md-12">
              <label class="col-md-2 control-label">
                  City :<asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="ddlshipCity" InitialValue="0" runat="server" ForeColor="Red"
                      Display="Dynamic" ErrorMessage="*" ValidationGroup="a" />
              </label>
              <div class="col-md-3">
                  <asp:DropDownList ID="ddlshipCity" runat="server" CssClass="form-control select"></asp:DropDownList>
              </div>

              <label class="col-md-2 control-label">
                  State :<asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="ddlshipState" InitialValue="0" runat="server" ForeColor="Red"
                      Display="Dynamic" ErrorMessage="*" ValidationGroup="a" /></label>
              <div class="col-md-3">
                  <asp:DropDownList ID="ddlshipState" runat="server" CssClass="form-control select"></asp:DropDownList>
              </div>
          </div>
      </div>

   
  </div>
            </div>
        </div>
    </div>
    <!-- ACCOUNT LIST GRID -->
    <div class="header_main">
        <h2>Account List</h2>
    </div>
    <div class="uploadcontent">
        <asp:GridView ID="grdAccounts" runat="server" AutoGenerateColumns="False" CssClass="grdcss"
            OnRowCommand="grdAccounts_RowCommand" OnRowDataBound="grdAccounts_RowDataBound" AllowPaging="True" PageSize="10"
            OnPageIndexChanging="grdAccounts_PageIndexChanging">
            <Columns>
                <asp:BoundField DataField="AccountCode" HeaderText="Account Code" />
                   <asp:BoundField DataField="ContactPersonName" HeaderText="Contact Name" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="MobilePhone" HeaderText="Mobile Phone" />
                <asp:BoundField DataField="Revenue" HeaderText="Revenue" />
                <asp:BoundField DataField="EmailId" HeaderText="Email" />
                <asp:TemplateField HeaderText="Website">
                    <ItemTemplate>
                        <asp:HyperLink ID="hlWebsite" runat="server" NavigateUrl='<%# Bind("WebSiteURL") %>' Text="Link" Target="_blank"></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="State Code">
                    <ItemTemplate>
                        <asp:Label ID="lblStateCode" runat="server" Text='<%# Bind("StateCode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="btnModify"  CssClass="mainlogbtn editbtn"  runat="server" Text="Modify" CommandName="Modify" CommandArgument='<%# Bind("AccountId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ShowHeader="False">

                    <ItemTemplate>
                        <asp:Button ID="btnactive" CssClass="mainlogbtn_active" CausesValidation="false" CommandName="Active"
                            runat="server" CommandArgument='<%# Bind("AccountId")%>' Text="Active"></asp:Button>


                        <asp:Button ID="btninactive" CssClass="mainlogbtn_inactive" CausesValidation="false" CommandName="Inactive"
                            runat="server" CommandArgument='<%# Bind("AccountId")%>' Text="Inactive"></asp:Button>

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
