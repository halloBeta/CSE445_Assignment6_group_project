
using System.ServiceModel;

namespace ClubSearchWeb
{
    [ServiceContract(Name = "IService1", Namespace = "http://tempuri.org/")]
    public interface IClubRecommendationService
    {
        // Takes an interest and returns a list of recommended clubs for that interest
        [OperationContract]
        string[] RecommendedClubs(string interest);
    }
}
