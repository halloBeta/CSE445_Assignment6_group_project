using System;
using System.Web;

namespace ClubSearchWeb
{
    /// <summary>
    /// TryIt page for the staff club-statistics components.
    /// Author / provider: [Your Name]
    ///
    /// Section 1 hosts the ClubStatsSearch user control (which uses Session state).
    /// Section 2 calls each ClubStats web service operation directly and prints
    /// the raw return values, so every operation can be tested on its own.
    /// </summary>
    public partial class StaffStatsTryIt : System.Web.UI.Page
    {
        // PreRender runs after the user control's button handlers, so the
        // count below always reflects the latest search.
        protected void Page_PreRender(object sender, EventArgs e)
        {
            int saved = SearchHistory.Get(Session).Count;
            lblSessionInfo.Text = "Session ID: " + Session.SessionID +
                                  " | Clubs saved in Session state: " + saved +
                                  " (max " + SearchHistory.MaxItems + ")";
        }

        /// <summary>Direct TryIt for SearchClubs.</summary>
        protected void btnSearchClubs_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtKeyword.Text;
                string[] names = ClubStatsServiceProxy.Call(Endpoint(), svc => svc.SearchClubs(keyword));

                lblSearchResult.Text = (names == null || names.Length == 0)
                    ? "No matching clubs (empty array returned)."
                    : names.Length + " result(s): " + Encode(string.Join(", ", names));
            }
            catch (Exception ex)
            {
                lblSearchResult.Text = ServiceError(ex);
            }
        }

        /// <summary>Direct TryIt for GetCategoryStatistics.</summary>
        protected void btnCategoryStats_Click(object sender, EventArgs e)
        {
            try
            {
                string category = txtCategory.Text;
                CategoryStats c = ClubStatsServiceProxy.Call(Endpoint(), svc => svc.GetCategoryStatistics(category));

                lblCategoryResult.Text =
                    "Category = " + Encode(c.Category) +
                    " | ClubCount = " + c.ClubCount +
                    " | TotalMembers = " + c.TotalMembers +
                    " | AverageMembers = " + c.AverageMembers.ToString("0.0") +
                    " | LargestClub = " + Encode(c.LargestClub) +
                    " | Message = " + Encode(c.Message);
            }
            catch (Exception ex)
            {
                lblCategoryResult.Text = ServiceError(ex);
            }
        }

        /// <summary>Direct TryIt for GetClubStatistics (raw fields).</summary>
        protected void btnClubStats_Click(object sender, EventArgs e)
        {
            try
            {
                string clubName = txtRawClub.Text;
                ClubStats s = ClubStatsServiceProxy.Call(Endpoint(), svc => svc.GetClubStatistics(clubName));

                lblClubResult.Text =
                    "Found = " + s.Found +
                    " | Name = " + Encode(s.Name) +
                    " | Category = " + Encode(s.Category) +
                    " | MemberCount = " + s.MemberCount +
                    " | MeetingDay = " + Encode(s.MeetingDay) +
                    " | YearFounded = " + s.YearFounded +
                    " | Message = " + Encode(s.Message);
            }
            catch (Exception ex)
            {
                lblClubResult.Text = ServiceError(ex);
            }
        }

        // ---------------- Helpers ----------------

        private Uri Endpoint()
        {
            return ClubStatsServiceProxy.ResolveEndpoint(Request);
        }

        private static string Encode(string value)
        {
            return HttpUtility.HtmlEncode(value ?? string.Empty);
        }

        private static string ServiceError(Exception ex)
        {
            return "<span style='color:darkred'>Service call failed: " + Encode(ex.Message) + "</span>";
        }
    }
}
