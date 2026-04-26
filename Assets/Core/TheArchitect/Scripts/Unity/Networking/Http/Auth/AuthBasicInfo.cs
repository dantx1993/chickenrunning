using System;
using System.Text;

namespace TheArchitect.Unity.Network.Http
{
    public class AuthBasicInfo : IAuthorization
    {
        public string Id { get; set; }

        public string Password { get; set; }

        public AuthBasicInfo(string i, string p)
        {
            Id = i;
            Password = p;
        }

        public string GetAuthorizationValue() => "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Format("{0}:{1}", Id, Password)));
    }
}
