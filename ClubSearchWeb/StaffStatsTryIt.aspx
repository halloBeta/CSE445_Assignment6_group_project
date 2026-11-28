<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StaffStatsTryIt.aspx.cs" Inherits="ClubSearchWeb.StaffStatsTryIt" %>
<%@ Register Src="~/ClubStatsSearch.ascx" TagPrefix="uc" TagName="ClubStatsSearch" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Club Search - Staff Statistics TryIt</title>
    <style>
        body { font-family: Segoe UI, Arial, sans-serif; margin: 30px; max-width: 1000px; }
        h1 { color: #8c1d40; }
        table { border-collapse: collapse; margin: 10px 0 20px 0; }
        th, td { border: 1px solid #999; padding: 6px 10px; text-align: left; vertical-align: top; }
        th { background: #8c1d40; color: white; }
        .stats-table td:first-child { font-weight: bold; width: 220px; }
        .club-stats, .direct { border: 1px solid #ccc; padding: 15px; border-radius: 6px; background: #fafafa; margin-bottom: 20px; }
        code { background: #eee; padding: 1px 4px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Staff Statistics - TryIt</h1>
        <p>
            You are currently on this page:
            <a href="<%= Request.Url.AbsoluteUri %>"><%= Request.Url.AbsoluteUri %></a><br />
            <a href="Default.aspx">Back to home page and Service Directory</a>
        </p>

        <%-- 1. User control + Session state (the staff feature as users will see it) --%>
        <h2 id="controlTryIt">1. Club statistics search (user control + Session state)</h2>
        <p>
            Type a club name and click <b>View Statistics</b>. Clubs you look up are saved in Session state
            and listed under "Recently viewed clubs". Try <code>Chess Club</code>, <code>robotics club</code>,
            <code>club</code>, <code>xyz</code>, or leave the box empty.
        </p>
        <uc:ClubStatsSearch ID="clubStats" runat="server" />
        <p><asp:Label ID="lblSessionInfo" runat="server" ForeColor="Gray" /></p>

        <%-- 2. Direct calls to each service operation --%>
        <h2 id="directTryIt">2. Call each web service operation directly</h2>
        <div class="direct">
            <p><b>SearchClubs(keyword) &rarr; string[]</b> &nbsp; e.g. <code>club</code>, <code>Technology</code>, or blank for all clubs</p>
            <asp:TextBox ID="txtKeyword" runat="server" Width="240px" />
            <asp:Button ID="btnSearchClubs" runat="server" Text="Invoke SearchClubs" OnClick="btnSearchClubs_Click" />
            <br />
            <asp:Label ID="lblSearchResult" runat="server" />

            <hr />

            <p><b>GetCategoryStatistics(category) &rarr; CategoryStats</b> &nbsp; e.g. <code>Cultural</code>, <code>Technology</code>, <code>Sports</code></p>
            <asp:TextBox ID="txtCategory" runat="server" Width="240px" />
            <asp:Button ID="btnCategoryStats" runat="server" Text="Invoke GetCategoryStatistics" OnClick="btnCategoryStats_Click" />
            <br />
            <asp:Label ID="lblCategoryResult" runat="server" />

            <hr />

            <p><b>GetClubStatistics(clubName) &rarr; ClubStats</b> &nbsp; (raw output, without the user control)</p>
            <asp:TextBox ID="txtRawClub" runat="server" Width="240px" />
            <asp:Button ID="btnClubStats" runat="server" Text="Invoke GetClubStatistics" OnClick="btnClubStats_Click" />
            <br />
            <asp:Label ID="lblClubResult" runat="server" />
        </div>
    </form>
</body>
</html>
