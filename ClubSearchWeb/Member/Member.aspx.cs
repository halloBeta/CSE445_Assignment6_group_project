using System;
using System.Web.UI;

namespace ClubSearchWeb
{
    public partial class Member : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if the user is logged in as a member
            if (!User.Identity.IsAuthenticated ||
                (string)Session["Role"] != "Member")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
        }
    }
}