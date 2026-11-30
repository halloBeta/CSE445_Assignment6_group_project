<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="ClubSearchWeb.ChangePassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Change Password</title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Change Password</h1>
        <p>Please enter your current password and the new password you would like to set.</p>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        <table>
            <tr>
                <td><b>Current Password:</b></td>
                <td><asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password" Width="200px"></asp:TextBox></td>
            </tr>
            <tr>
                <td><b>New Password:</b></td>
                <td><asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" Width="200px"></asp:TextBox></td>
            </tr>
            <tr>
                <td><b>Confirm New Password:</b></td>
                <td><asp:TextBox ID="txtConfirmNewPassword" runat="server" TextMode="Password" Width="200px"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" OnClick="btnChangePassword_Click" />
                </td>
            </tr>
        </table>
        <p>
            <a href="Member.aspx">Return to Member Page</a>
        </p>
    </form>
</body>
</html>