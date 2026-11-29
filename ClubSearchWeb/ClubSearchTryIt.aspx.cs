using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ClubSearchWeb
{
    public partial class ClubSearchTryIt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // calls the deployed club search wcf service and displays all clubs matching the user's search term
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ClubSearchServiceReference.ClubSearchServiceClient client = new ClubSearchServiceReference.ClubSearchServiceClient();

            // send the search term to the remote webstrar service
            string[] results = client.SearchClubs(txtSearch.Text);

            // displays eahc matching club returned by the service
            if (results.Length > 0)
            {
                lblResult.Text = "Matching Clubs:<br />";

                foreach (string club in results)
                {
                    lblResult.Text += club + "<br />";
                }
            }
            else
            {
                lblResult.Text = "No matching clubs found.";
            }

            // close the wcf client connection after the request
            client.Close();
        }
    }
}