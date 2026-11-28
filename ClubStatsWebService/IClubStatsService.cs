using System.Runtime.Serialization;
using System.ServiceModel;

namespace ClubStatsWebService
{
    /// Service contract for the Club Statistics web service (WCF / SVC).
    /// Staff members use it to look up statistics about a club in the Club Search app.
    /// Club data is read from App_Data/Clubs.xml on the server.
    [ServiceContract(Name = "IClubStatsService", Namespace = "http://clubsearch.cse445/stats")]
    public interface IClubStatsService
    {
        /// Returns statistics (member count, category, meeting day, year founded)
        /// for the club whose name exactly matches clubName (case-insensitive).
        /// If no club matches, Found is false and Message explains why.
        [OperationContract]
        ClubStats GetClubStatistics(string clubName);

        /// Returns the names of all clubs whose name or category contains the keyword
        /// (case-insensitive), sorted alphabetically. Used for "Did you mean...?" suggestions.
        /// An empty keyword returns every club name.
        [OperationContract]
        string[] SearchClubs(string keyword);

        /// Returns totals for a whole category: number of clubs, total members,
        /// average members per club, and the largest club in that category.
        [OperationContract]
        CategoryStats GetCategoryStatistics(string category);
    }

    /// Statistics for a single club.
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

    /// Aggregate statistics for all clubs in one category.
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
}
