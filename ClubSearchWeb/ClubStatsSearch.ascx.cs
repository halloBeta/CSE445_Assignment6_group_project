using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;

namespace ClubSearchWeb
{
    /// <summary>
    /// User control (2d): club statistics search bar for staff.
    /// Author / provider: [Your Name]
    ///
    /// How it works:
    ///   1. Staff types a club name and clicks "View Statistics".
    ///   2. The control calls GetClubStatistics on the ClubStats web service.
    ///   3. If found, it also calls GetCategoryStatistics for the club's category
    ///      and shows both sets of numbers.
    ///   4. If not found, it calls SearchClubs to offer "Did you mean...?" links.
    ///   5. Every club that is found is saved in Session state (SearchHistory),
    ///      and shown as clickable links so staff can go back to it.
    ///
    /// To use it on any page:
    ///   &lt;%@ Register Src="~/ClubStatsSearch.ascx" TagPrefix="uc" TagName="ClubStatsSearch" %&gt;
    ///   &lt;uc:ClubStatsSearch ID="clubStats" runat="server" /&gt;
    /// </summary>
    public partial class ClubStatsSearch : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Show any history saved earlier in this session.
                BindHistory();
            }
        }

        // ---------------- Event handlers ----------------

        /// <summary>"View Statistics" button.</summary>
        protected void btnViewStats_Click(object sender, EventArgs e)
        {
            ShowStatistics(txtClubName.Text);
        }

        /// <summary>A "Did you mean" suggestion was clicked.</summary>
        protected void blSuggestions_Click(object sender, BulletedListEventArgs e)
        {
            ShowStatistics(blSuggestions.Items[e.Index].Text);
        }

        /// <summary>A previously viewed club was clicked.</summary>
        protected void blHistory_Click(object sender, BulletedListEventArgs e)
        {
            ShowStatistics(blHistory.Items[e.Index].Text);
        }

        /// <summary>"Clear history" link.</summary>
        protected void lnkClearHistory_Click(object sender, EventArgs e)
        {
            SearchHistory.Clear(Session);
            BindHistory();
        }

        // ---------------- Core logic ----------------

        /// <summary>
        /// Calls the web service for the given club and fills in the results panel.
        /// </summary>
        private void ShowStatistics(string clubName)
        {
            ResetDisplay();
            string name = (clubName ?? string.Empty).Trim();
            txtClubName.Text = name;

            if (name.Length == 0)
            {
                lblMessage.Text = "Please enter a club name.";
                BindHistory();
                return;
            }

            try
            {
                Uri endpoint = ClubStatsServiceProxy.ResolveEndpoint(Request);

                // Service call 1: statistics for the club.
                ClubStats stats = ClubStatsServiceProxy.Call(endpoint, svc => svc.GetClubStatistics(name));

                if (stats.Found)
                {
                    lblName.Text = Encode(stats.Name);
                    lblCategory.Text = Encode(stats.Category);
                    lblMembers.Text = stats.MemberCount.ToString();
                    lblMeetingDay.Text = Encode(stats.MeetingDay);
                    lblFounded.Text = stats.YearFounded > 0 ? stats.YearFounded.ToString() : "Unknown";

                    // Service call 2: totals for the club's category.
                    CategoryStats cat = ClubStatsServiceProxy.Call(endpoint, svc => svc.GetCategoryStatistics(stats.Category));
                    lblCatClubs.Text = cat.ClubCount.ToString();
                    lblCatTotal.Text = cat.TotalMembers.ToString();
                    lblCatAverage.Text = cat.AverageMembers.ToString("0.0");
                    lblCatLargest.Text = Encode(cat.LargestClub);

                    pnlResults.Visible = true;

                    // Save the club (using its official spelling) in Session state.
                    SearchHistory.Add(Session, stats.Name);
                }
                else
                {
                    lblMessage.Text = Encode(stats.Message);

                    // Service call 3: partial matches to suggest.
                    string[] matches = ClubStatsServiceProxy.Call(endpoint, svc => svc.SearchClubs(name));
                    if (matches != null && matches.Length > 0)
                    {
                        blSuggestions.DataSource = matches;
                        blSuggestions.DataBind();
                        pnlSuggestions.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Service unreachable, XML file missing, etc.
                lblMessage.Text = "Could not get statistics from the service: " + Encode(ex.Message);
            }

            BindHistory();
        }

        /// <summary>Shows the Session-state search history as clickable links.</summary>
        private void BindHistory()
        {
            List<string> history = SearchHistory.Get(Session);
            blHistory.DataSource = history;
            blHistory.DataBind();
            pnlHistory.Visible = history.Count > 0;
        }

        /// <summary>Hides old results before a new search.</summary>
        private void ResetDisplay()
        {
            lblMessage.Text = string.Empty;
            pnlResults.Visible = false;
            pnlSuggestions.Visible = false;
            blSuggestions.Items.Clear();
        }

        /// <summary>HTML-encodes text from the XML file before putting it in a Label.</summary>
        private static string Encode(string value)
        {
            return HttpUtility.HtmlEncode(value ?? string.Empty);
        }
    }
}
