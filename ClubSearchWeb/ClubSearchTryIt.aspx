<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ClubSearchTryIt.aspx.cs" Inherits="ClubSearchWeb.ClubSearchTryIt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Club Search Service TryIt</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Club Search Web Service - TryIt</h2>

            <p>Enter a search term to find matching clubs.</p>

            <asp:Label ID="lblSearch" runat="server" Text="Search:"></asp:Label>
            <br />

            <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>

            <br /><br />

            <asp:Button ID="btnSearch" runat="server"
                Text="Search Clubs"
                OnClick="btnSearch_Click" />

            <br /><br />

            <asp:Label ID="lblResult" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>