<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="Recommendation.aspx.cs" Inherits="ClubSearchWeb.RecommendationPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Club Search - Recommendation</title>
    <style>
        body { font-family: Segoe UI, Arial, sans-serif; margin: 30px; max-width: 1100px; line-height: 1.45; }
        h1 { color: #8c1d40; margin-bottom: 4px; }
        table { border-collapse: collapse; margin: 10px 0 20px 0; width: 100%; }
        th, td { border: 1px solid #999; padding: 6px 10px; text-align: left; vertical-align: top; }
        th { background: #8c1d40; color: white; }
        code { background: #eee; padding: 1px 4px; }
        .nav-buttons input { font-size: 15px; padding: 8px 18px; margin-right: 10px; cursor: pointer; }
        .note { color: #555; font-size: 13px; }
    </style>
    </head>
<body>
<form id="form1" runat="server">
<h2>Club Recommendation</h2>

<p> Enter your interest to find the best recommended clubs.</p>

<asp:TextBox ID="txtInterest" runat="server" />

<asp:Button ID="btnRecommend" runat="server"
    Text="Recommedations"
    OnClick="btnRecommend_Clicked" />

<asp:Label ID="lblRecommendations" runat="server" />

<br />
<asp:Label ID= "lblRecommendationCount" runat= "server" />
</form>
</body>
</html>
