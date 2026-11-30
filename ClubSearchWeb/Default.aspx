<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ClubSearchWeb._Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Club Search - Home</title>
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

        <%-- Introduction --%>
        <h1>Club Search</h1>
        <p>
            Club Search helps students find campus clubs that match their interests, and helps
            club staff keep track of how their clubs are doing.
        </p>
        <ul>
            <li><b>Anyone (public):</b> search clubs by name or category.</li>
            <li><b>Members:</b> sign up for a free account to save favorite clubs and see their meeting days.</li>
            <li><b>Staff:</b> look up statistics for any club (number of members, category, totals for the
                category) and jump back to clubs they viewed earlier in the session.</li>
        </ul>

        <%-- Member / Staff access --%>
        <h2>Member and Staff areas</h2>
        <div class="nav-buttons">
            <asp:Button ID="btnMember" runat="server" Text="Member Page" OnClick="btnMember_Click" />
            <asp:Button ID="btnStaff" runat="server" Text="Staff Page" OnClick="btnStaff_Click" />
        </div>
        <p class="note">
            Both pages are protected. If you are not logged in, you are sent to the Login page first;
            if you are already logged in, you go straight to the page. (Login and access control are
            completed in Assignment 6.)
        </p>

        <h2>How to sign up</h2>
        <ul>
            <li><b>Members:</b> click <b>Member Page</b>, then choose <b>Sign Up</b> on the login screen. Enter a
                username and password and solve the image verifier (captcha). Your password is hashed before it
                is saved to <code>Member.xml</code>.</li>
            <li><b>Staff:</b> staff accounts are created by the administrator in <code>Staff.xml</code>.
                Graders can log in with username <code>TA</code> and password <code>Cse445!</code>.</li>
        </ul>

        <%-- Testing instructions --%>
        <h2>How to test this application</h2>
        <p>
            Every component is listed in the Service Directory below with a <b>TryIt</b> link. My components
            are tested on the <a href="StaffStatsTryIt.aspx">Staff Statistics TryIt page</a>:
        </p>
        <table>
            <tr><th>Test case</th><th>Input</th><th>Expected result</th></tr>
            <tr><td>Exact club name</td><td><code>Chess Club</code></td><td>Category Recreation, 30 members, meets Friday, plus Recreation category totals</td></tr>
            <tr><td>Name in different case</td><td><code>robotics club</code></td><td>Statistics for Robotics Club (search is not case-sensitive)</td></tr>
            <tr><td>Partial name</td><td><code>club</code></td><td>"No club named ..." message plus clickable "Did you mean" suggestions</td></tr>
            <tr><td>Category keyword</td><td><code>Technology</code></td><td>Suggestions for the 3 Technology clubs</td></tr>
            <tr><td>Unknown club</td><td><code>xyz</code></td><td>"No club named "xyz" was found."</td></tr>
            <tr><td>Empty input</td><td>(blank)</td><td>"Please enter a club name."</td></tr>
            <tr><td>Session history</td><td>Look up 2-3 clubs, then click one under "Recently viewed clubs"</td><td>That club's statistics reload; list keeps the last 5, newest first</td></tr>
            <tr><td>Category statistics (direct)</td><td><code>Cultural</code></td><td>2 clubs, 208 total members, average 104.0, largest Indian Students Association</td></tr>
        </table>

        <%-- Service Directory --%>
        <h2>Service Directory (Application and Components Summary Table)</h2>
        <p>
            <b>Percentage of overall contribution:</b> [Your Name]: __%, [Teammate 1]: __%, [Teammate 2]: __%
        </p>
        <table>
            <tr>
                <th>Provider</th>
                <th>Component type</th>
                <th>Operation</th>
                <th>Parameters (type)</th>
                <th>Return type</th>
                <th>Description</th>
                <th>TryIt</th>
            </tr>
            <tr>
                <td colspan="7">
                    <b>Deployment URL:</b>
                    <a href="<%= Request.Url.AbsoluteUri %>"><%= Request.Url.AbsoluteUri %></a><br />
                    <b>ClubStats service:</b> <asp:HyperLink ID="hlServiceUrl" runat="server" Target="_blank" />
                </td>
            </tr>
            <tr>
                <td>Divyesh Kotthakota</td>
                <td>WCF service (SVC)</td>
                <td>GetClubStatistics</td>
                <td><code>clubName</code> (string)</td>
                <td><code>ClubStats</code>: Found (bool), Name, Category, MemberCount (int), MeetingDay, YearFounded (int), Message</td>
                <td>Looks up one club in Clubs.xml and returns its statistics.</td>
                <td><a href="StaffStatsTryIt.aspx#controlTryIt">TryIt</a></td>
            </tr>
            <tr>
                <td>Divyesh Kotthakota</td>
                <td>WCF service (SVC)</td>
                <td>SearchClubs</td>
                <td><code>keyword</code> (string)</td>
                <td><code>string[]</code> (club names)</td>
                <td>Finds clubs whose name or category contains the keyword. Used for suggestions.</td>
                <td><a href="StaffStatsTryIt.aspx#directTryIt">TryIt</a></td>
            </tr>
            <tr>
                <td>Divyesh Kotthakota</td>
                <td>WCF service (SVC)</td>
                <td>GetCategoryStatistics</td>
                <td><code>category</code> (string)</td>
                <td><code>CategoryStats</code>: ClubCount (int), TotalMembers (int), AverageMembers (double), LargestClub, Message</td>
                <td>Totals for every club in a category.</td>
                <td><a href="StaffStatsTryIt.aspx#directTryIt">TryIt</a></td>
            </tr>
            <tr>
                <td>Divyesh Kotthakota</td>
                <td>User control (.ascx)</td>
                <td>ClubStatsSearch</td>
                <td>Club name typed in the search bar (string)</td>
                <td>Displays a statistics table (no return value)</td>
                <td>Search bar with a "View Statistics" button. Calls all three service operations. Will be placed on the Staff page.</td>
                <td><a href="StaffStatsTryIt.aspx#controlTryIt">TryIt</a></td>
            </tr>
            <tr>
                <td>Divyesh Kotthakota</td>
                <td>Session state</td>
                <td>SearchHistory.Add / Get / Clear</td>
                <td><code>session</code> (HttpSessionState), <code>clubName</code> (string)</td>
                <td><code>List&lt;string&gt;</code> (Get); void (Add, Clear)</td>
                <td>Saves the last 5 clubs viewed in <code>Session["RecentClubSearches"]</code> so staff can go back to them.</td>
                <td><a href="StaffStatsTryIt.aspx#controlTryIt">TryIt</a></td>
            </tr>
            <tr>
                <td>Christian Wilburn</td>
                <td>WCF Service(.svc)</td>
                <td>RecommendedClubs</td>
                <td>string interest</td>
                <td>string[]</td>
                <td>Displays recommended clubs based on student interests.</td>
                <td> <a href="Recommendation.aspx">TryIt</a></td>
            </tr>
            <tr>
                 <td>Christian Wilburn</td>
                 <td>Global.asax</td>
                 <td>Application Start</td>
                 <td>object sender, EventArgs e</td>
                 <td>void</td>
                 <td>The initializer of the recommened counter.</td>
                 <td> <a href="Recommendation.aspx">TryIt</a></td>
             </tr>
             <tr>
                 <td>Christian Wilburn</td>
                 <td>Session State</td>
                 <td>Previous Interest</td>
                 <td>string interest</td>
                 <td>string</td>
                 <td>Remembers and saves the user's previous interest.</td>
                 <td> <a href="Recommendation.aspx">TryIt</a></td>
             </tr>

            <tr>
                <td>Damian Valdiviezo</td>
                <td>WCF Service (.svc)</td>
                <td>SearchClubs</td>
                <td><code>keyword</code> (string)</td>
                <td><code>string[]</code></td>
                <td>Searches student clubs using a keyword and returns matching club names.</td>
                <td><a href="ClubSearchTryIt.aspx">TryIt</a></td>
            </tr>

            <tr>
                <td>Damian Valdiviezo</td>
                <td>DLL</td>
                <td>PasswordHasher.HashPassword</td>
                <td><code>password</code> (string)</td>
                <td><code>string</code> (SHA-256 hash)</td>
                <td>Hashes passwords before they are stored and is used during authentication and password changes.</td>
                <td><a href="Login.aspx">TryIt</a></td>
            </tr>

            <tr>
                <td>Damian Valdiviezo</td>
                <td>Session State</td>
                <td>Save / Read / Clear Username</td>
                <td><code>username</code> (string)</td>
                <td><code>string</code> / void</td>
                <td>Stores a username temporarily in ASP.NET Session state and allows it to be read or cleared.</td>
                <td><a href="Login.aspx">TryIt</a></td>
            </tr>

            <%-- Teammates: add your component rows here in the same format. --%>
        </table>

    </form>
</body>
</html>
