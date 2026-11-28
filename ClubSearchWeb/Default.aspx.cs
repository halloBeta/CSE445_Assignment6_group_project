using System;

namespace ClubSearchWeb
{
    /// <summary>
    /// Public Default (home) page of the Club Search application.
    /// Introduces the app, explains sign-up and testing, links to the Member and
    /// Staff pages, and lists every component in the Service Directory.
    /// Author / provider: [Your Name]
    /// </summary>
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Show the actual service address this deployment uses
            // (localhost while developing, ../Page1/... on WebStrar).
            Uri serviceUrl = ClubStatsServiceProxy.ResolveEndpoint(Request);
            hlServiceUrl.NavigateUrl = serviceUrl.AbsoluteUri;
            hlServiceUrl.Text = serviceUrl.AbsoluteUri;
        }

        /// <summary>
        /// Goes to the Member page. Once Forms authentication is set up (Assignment 6),
        /// users who are not logged in are redirected to the Login page automatically.
        /// </summary>
        protected void btnMember_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Member/Member.aspx");
        }

        /// <summary>Goes to the Staff page (protected the same way as the Member page).</summary>
        protected void btnStaff_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Staff/Staff.aspx");
        }
    }
}
