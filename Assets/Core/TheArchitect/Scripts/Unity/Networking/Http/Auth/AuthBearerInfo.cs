namespace TheArchitect.Unity.Network.Http
{
    public class AuthBearerInfo : IAuthorization
    {
        public string AuthToken { get; set; }

        public AuthBearerInfo(string authToken) => AuthToken = authToken;

        public string GetAuthorizationValue() => "Bearer " + AuthToken;
    }
}
