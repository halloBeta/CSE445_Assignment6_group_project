using System;
using System.Configuration;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Web;

namespace ClubSearchWeb
{
    // Client-side copy of the ClubStats service contract.
    // The Name/Namespace values MUST match the ones in the service project
    // (ClubStatsWebService/IClubStatsService.cs) so the SOAP messages line up.
    // Using a shared contract + ChannelFactory means no "Add Service Reference"
    // step is needed, and the endpoint can be resolved at runtime.

    [ServiceContract(Name = "IClubStatsService", Namespace = "http://clubsearch.cse445/stats")]
    public interface IClubStatsService
    {
        [OperationContract]
        ClubStats GetClubStatistics(string clubName);

        [OperationContract]
        string[] SearchClubs(string keyword);

        [OperationContract]
        CategoryStats GetCategoryStatistics(string category);
    }

    [DataContract(Name = "ClubStats", Namespace = "http://clubsearch.cse445/stats")]
    public class ClubStats
    {
        [DataMember] public bool Found { get; set; }
        [DataMember] public string Name { get; set; }
        [DataMember] public string Category { get; set; }
        [DataMember] public int MemberCount { get; set; }
        [DataMember] public string MeetingDay { get; set; }
        [DataMember] public int YearFounded { get; set; }
        [DataMember] public string Message { get; set; }
    }

    [DataContract(Name = "CategoryStats", Namespace = "http://clubsearch.cse445/stats")]
    public class CategoryStats
    {
        [DataMember] public string Category { get; set; }
        [DataMember] public int ClubCount { get; set; }
        [DataMember] public int TotalMembers { get; set; }
        [DataMember] public double AverageMembers { get; set; }
        [DataMember] public string LargestClub { get; set; }
        [DataMember] public string Message { get; set; }
    }

    /// Small helper that opens a WCF channel to the ClubStats service, runs one
    /// operation, and closes the channel cleanly (or aborts it on error).
    public static class ClubStatsServiceProxy
    {
        // Used when the "ClubStatsServiceUrl" app setting is empty.
        // Relative to the current page, so it works on WebStrar without
        // hardcoding the hostname or site number (service deployed in Page2).
        private const string DefaultRelativeUrl = "../Page2/ClubStatsService.svc";

        /// Works out the service URL. The "ClubStatsServiceUrl" app setting may be
        /// an absolute URL (e.g. http://localhost:12345/ClubStatsService.svc while
        /// developing) or a relative one; relative URLs are resolved against the
        /// URL of the page that is making the call.
        public static Uri ResolveEndpoint(HttpRequest request)
        {
            string setting = ConfigurationManager.AppSettings["ClubStatsServiceUrl"];
            if (string.IsNullOrWhiteSpace(setting))
            {
                setting = DefaultRelativeUrl;
            }
            return new Uri(request.Url, setting);
        }

        /// Calls one service operation, e.g.
        ///   ClubStats s = ClubStatsServiceProxy.Call(endpoint, svc => svc.GetClubStatistics("Chess Club"));
        public static T Call<T>(Uri endpoint, Func<IClubStatsService, T> operation)
        {
            //BasicHttpBinding binding = new BasicHttpBinding();

            // WebStrar is served over https, so use transport security for https URLs.
            BasicHttpBinding binding = endpoint.Scheme == Uri.UriSchemeHttps
                ? new BasicHttpBinding(BasicHttpSecurityMode.Transport)
                : new BasicHttpBinding();
            ChannelFactory<IClubStatsService> factory =
                new ChannelFactory<IClubStatsService>(binding, new EndpointAddress(endpoint));
            IClubStatsService channel = factory.CreateChannel();

            try
            {
                T result = operation(channel);
                ((IClientChannel)channel).Close();
                factory.Close();
                return result;
            }
            catch
            {
                // A faulted channel cannot be closed normally, so abort it.
                ((IClientChannel)channel).Abort();
                factory.Abort();
                throw;
            }
        }
    }
}
