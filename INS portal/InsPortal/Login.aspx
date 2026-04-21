<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>
<html lang="en" class="body-full-height">
<head>
    <!-- META SECTION -->
    <title>Maa Durga Mineral Water Plant</title>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link rel="icon" href="favicon.ico" type="image/x-icon" />
    <!-- END META SECTION -->

    <!-- CSS INCLUDE -->
    <link rel="stylesheet" type="text/css" id="theme" href="css/theme-default.css" />
    <!-- EOF CSS INCLUDE -->
    <script type="text/javascript">
        function showErrorMessage() {
            var lbl = document.getElementById('<%= lblError.ClientID %>');
            if (lbl) {
                lbl.style.display = 'block';
                lbl.style.color = 'red';
                lbl.style.fontWeight = 'bold';

                setTimeout(function () {
                    lbl.style.display = 'none';
                }, 5000); // Hide after 5 seconds
            }
        }
    </script>
</head>
<body>
    <form id="form1" class="form-horizontal" runat="server">
        <div class="login-container lightmode">
            <div class="login-box animated fadeInDown">
                <%-- <div class="login-logo"></div>--%>


                <div class="login-body">
                    <div class="login-title"><strong>Maa Durga Mineral Water Plant</strong></div>
                    <div class="login-title"><strong>Log In</strong> to your account</div>

                    <div class="form-group">
                        <div class="col-md-12">
                            <%--<input type="text" class="form-control" placeholder="E-mail"/>--%>
                            <asp:TextBox ID="TxtUserName" class="form-control" placeholder="User Name" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-md-12">
                            <asp:TextBox ID="TxtPassword" class="form-control" TextMode="Password" placeholder="Password" runat="server"></asp:TextBox>
                            <%--<input type="password" class="form-control" placeholder="Password"/>--%>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-md-12">
                            <asp:Label ID="lblError" runat="server" Visible="false" Style="display: none;"></asp:Label>
                        </div>
                    </div>
                    <%--  <div class="form-group">
                        <div class="col-md-6">
                            <a href="#" class="btn btn-link btn-block">Forgot your password?</a>
                        </div>
                        <div class="col-md-6">
                            <asp:Button ID="BtnLogin" class="btn btn-info btn-block" Text="Log In" runat="server" OnClick="BtnLogin_Click" />
                            <%--<button class="btn btn-info btn-block">Log In</button>--%>
                    <%-- </div>
                    </div>--%--%>
                    <div class="form-group text-center">
                        <asp:Button ID="BtnLogin"
                            CssClass="btn btn-info"
                            Text="Log In"
                            runat="server"
                            OnClick="BtnLogin_Click"
                            Style="width: 120px; border-radius: 20px;" />
                    </div>
                    <div class="login-links text-center">
                        <a href="ForgotPassword.aspx">Forgot Password?</a>
                        <br />
                        Don't have an account? 
               
                        <a href="RegisterOrganization.aspx"><b>Register</b></a>
                    </div>
                    <%--<div class="login-or">OR</div>--%>
                    <%--<div class="form-group">
                        <div class="col-md-4">
                            <button class="btn btn-info btn-block btn-twitter"><span class="fa fa-twitter"></span> Twitter</button>
                        </div>
                        <div class="col-md-4">
                            <button class="btn btn-info btn-block btn-facebook"><span class="fa fa-facebook"></span> Facebook</button>
                        </div>
                        <div class="col-md-4">                            
                            <button class="btn btn-info btn-block btn-google"><span class="fa fa-google-plus"></span> Google</button>
                        </div>
                    </div>--%>
                    <%-- <div class="login-subtitle">
                        Don't have an account yet? <a href="#">Create an account</a>
                    </div>--%>
                </div>
        <div class="login-footer" style="font-family: Verdana">
                    <div class="pull-left">
                        <%: DateTime.Now.ToString("yyyy") %>   &copy;   Maa Durga Mineral Water Plant.
                    </div>
                    <%--   <div class="pull-right">
                        <a href="#">About</a> |
                        <a href="#">Privacy</a> |
                        <a href="#">Contact Us</a>
                    </div>--%>
                </div>
            </div>
            <div class="login-box animated fadeInDown" style="float: left; height: 290px;">
            </div>
        </div>
    </form>
</body>
</html>
