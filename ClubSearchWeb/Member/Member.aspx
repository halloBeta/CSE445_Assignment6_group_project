<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="ClubSearchWeb.Member.Member" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Club Search - Member Page</title>
</head>

<body style="font-family: Segoe UI, Arial, sans-serif; margin: 30px;">

    <h1>Member Page</h1>

    <!-- Display the logged-in member's username -->
    <p>Welcome, <%= Server.HtmlEncode(User.Identity.Name) %>!</p>

    <p>Members can explore student clubs and manage their accounts here.</p>

    <h3>Member Options</h3>

    <table>
        <tr>
            <td><b>Club Recommendations:</b></td>
            <td>
                <a href="../Recommendation.aspx">Find Recommended Clubs</a>
            </td>
        </tr>

        <tr>
            <td><b>Change Password:</b></td>
            <td>
                <a href="ChangePassword.aspx">Change Password</a>
            </td>
        </tr>

        <tr>
            <td><b>Home Page:</b></td>
            <td>
                <a href="../Default.aspx">Back to Home</a>
            </td>
        </tr>
    </table>

</body>
</html>
