<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="ClubSearchWeb.Signup" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Member Sign Up</title>
        <style>
            body { font-family: Segoe UI, Arial, sans-serif; margin: 30px; max-width: 1100px; line-height: 1.45; }
            h1 { color: #8c1d40; margin-bottom: 4px; }    
        </style>
    </head>
    <body>
        <form id ="form1" runat="server">
            <h1>Member Sign Up</h1>
            <p>
                Enter a username and password to create a new member account. 
            </p>
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
            <table>
                <tr>
                    <td><b>Username:</b></td>
                    <td><asp:TextBox ID="txtUsername" runat="server" Width="200px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td><b>Password:</b></td>
                    <td><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="200px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td><b>Confirm Password:</b></td>
                    <td><asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" Width="200px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td><b>Captcha:</b></td>
                    <td>
                        <asp:Image ID="imgCaptcha" runat="server" ImageUrl="~/Member/Signup_Captcha.ashx"  />
                    </td>
                </tr>
                <tr>
                    <td><b>Enter Code:</b></td>
                    <td>
                    <asp:TextBox ID="txtCaptchaCode" runat="server" Width="200px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="btnSignUp" runat="server" Text="Sign Up" OnClick="btnSignUp_Click" />
                    </td>
                </tr>
            </table>
        </form>
    </body>
</html>