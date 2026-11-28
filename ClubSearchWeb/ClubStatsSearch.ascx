<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ClubStatsSearch.ascx.cs" Inherits="ClubSearchWeb.ClubStatsSearch" %>

<%-- User control (2d): staff club-statistics search bar.
     Calls the ClubStats web service and keeps recent searches in Session state. --%>

<div class="club-stats">
    <h3>Club Statistics</h3>

    <%-- DefaultButton lets the user press Enter in the text box to search --%>
    <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnViewStats">
        <asp:TextBox ID="txtClubName" runat="server" Width="260px" placeholder="Enter a club name, e.g. Chess Club" />
        <asp:Button ID="btnViewStats" runat="server" Text="View Statistics" OnClick="btnViewStats_Click" />
    </asp:Panel>

    <p><asp:Label ID="lblMessage" runat="server" ForeColor="DarkRed" /></p>

    <%-- Shown when there is no exact match but similar clubs exist --%>
    <asp:Panel ID="pnlSuggestions" runat="server" Visible="false">
        Did you mean:
        <asp:BulletedList ID="blSuggestions" runat="server" DisplayMode="LinkButton" OnClick="blSuggestions_Click" />
    </asp:Panel>

    <%-- Statistics returned by the service --%>
    <asp:Panel ID="pnlResults" runat="server" Visible="false">
        <table class="stats-table">
            <tr><th colspan="2">Club</th></tr>
            <tr><td>Name</td><td><asp:Label ID="lblName" runat="server" /></td></tr>
            <tr><td>Category</td><td><asp:Label ID="lblCategory" runat="server" /></td></tr>
            <tr><td>Number of members</td><td><asp:Label ID="lblMembers" runat="server" /></td></tr>
            <tr><td>Meeting day</td><td><asp:Label ID="lblMeetingDay" runat="server" /></td></tr>
            <tr><td>Year founded</td><td><asp:Label ID="lblFounded" runat="server" /></td></tr>
            <tr><th colspan="2">Category overview</th></tr>
            <tr><td>Clubs in this category</td><td><asp:Label ID="lblCatClubs" runat="server" /></td></tr>
            <tr><td>Total members in category</td><td><asp:Label ID="lblCatTotal" runat="server" /></td></tr>
            <tr><td>Average members per club</td><td><asp:Label ID="lblCatAverage" runat="server" /></td></tr>
            <tr><td>Largest club in category</td><td><asp:Label ID="lblCatLargest" runat="server" /></td></tr>
        </table>
    </asp:Panel>

    <%-- Recent searches, stored in Session state (see SearchHistory.cs) --%>
    <asp:Panel ID="pnlHistory" runat="server" Visible="false">
        <h4>Recently viewed clubs (this session)</h4>
        <asp:BulletedList ID="blHistory" runat="server" DisplayMode="LinkButton" OnClick="blHistory_Click" />
        <asp:LinkButton ID="lnkClearHistory" runat="server" Text="Clear history" OnClick="lnkClearHistory_Click" />
    </asp:Panel>
</div>
