using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.ServiceModel;

namespace ClubSearchWeb
{
    public partial class RecommendationPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack && Session["PreviousInterest"] != null)
            {
                txtInterest.Text = Session["PreviousInterest"].ToString();
            }
        }
        protected void btnRecommend_Clicked(object sender, EventArgs e)
        {
            string interest = txtInterest.Text.Trim(); // interest keyword
            // session state to save previous interest
            Session["PreviousInterest"] = interest;
            // calling the service
            ChannelFactory<IClubRecommendationService> factory = new ChannelFactory<IClubRecommendationService>("ClubRecommendationServiceEndpoint");

            // Get the Service service URL
            string serviceUrl = ConfigurationManager.AppSettings["RecommendationServiceUrl"];

            Uri uri = new Uri(serviceUrl);
            BasicHttpBinding binding = new BasicHttpBinding(uri.Scheme == "https" ? BasicHttpSecurityMode.Transport : BasicHttpSecurityMode.None);

            // connecting the URL to the service
            ChannelFactory<IClubRecommendationService> channelFactory = new ChannelFactory<IClubRecommendationService>(binding, new EndpointAddress(serviceUrl));
            IClubRecommendationService service = channelFactory.CreateChannel();

            // Get the recommended clubs from the service
            string[] clubs = service.RecommendedClubs(interest);
            ((IClientChannel)service).Close();
            factory.Close();
            //Display the saved interest
            lblRecommendations.Text = "Recommended Clubs:<br />";

            foreach (string club in clubs)
            {
                lblRecommendations.Text += Server.HtmlEncode(club) + "<br />";
            }

            // Recommendation counter implement
            int count;
            Application.Lock();

            try
            {
                count = Convert.ToInt32(Application["RecommendationCount"]) + 1;
                Application["RecommendationCount"] = count;
            }
            finally
            {
                Application.UnLock();
            }

            // Display the number of recommendations used
            lblRecommendationCount.Text = "Total Recommendations: " + count;
        }
    }
}