<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RegisterOrganization.aspx.cs" Inherits="RegisterOrganization" %>



<!DOCTYPE html>
<html lang="en" class="body-full-height">
<head>
    <!-- META SECTION -->
    <title>Register Organization</title>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link rel="icon" href="favicon.ico" type="image/x-icon" />
    <!-- END META SECTION -->

    <!-- CSS INCLUDE -->
    <link rel="stylesheet" type="text/css" id="theme" href="css/theme-default.css" />
    <!-- EOF CSS INCLUDE -->

</head>
<body>
    <form id="form1" class="form-horizontal" runat="server">
        <div class="login-container lightmode">
            <div class="login-box animated fadeInDown">
                <%-- <div class="login-logo"></div>--%>


                <div class="login-body">
                    <div class="login-title">
                        <strong>Register Organization</strong><br />
                        Create your account
                    </div>

                    <div class="form-group">
                        <div class="col-md-12">
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Organization Name"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-md-12">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-md-12">
                            <asp:TextBox ID="txtUserId" runat="server" CssClass="form-control" placeholder="User ID"></asp:TextBox>
                        </div>
                    </div>

                    <div class="form-group text-center">
                        <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-success btn-block" OnClick="btnRegister_Click"/>
                    </div>
                         <div class="form-group text-center">
                <asp:Label ID="lblMsg" runat="server" ForeColor="Green"></asp:Label>
            </div>
                </div>
                <div class="login-links text-center">
                    Already have an account? 
    <a href="Login.aspx"><b>Login</b></a>
                </div>
            </div>
            <div class="login-box animated fadeInDown" style="float: left; height: 290px;">
            </div>
        </div>
    </form>
</body>
</html>


