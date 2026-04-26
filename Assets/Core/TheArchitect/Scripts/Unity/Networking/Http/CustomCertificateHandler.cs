using System.Security.Cryptography.X509Certificates;
using UnityEngine.Networking;

namespace TheArchitect.Unity.Network.Http
{
    public class CustomCertificateHandler : CertificateHandler
    {
        private readonly string PUB_KEY;

        public CustomCertificateHandler(string public_key) => this.PUB_KEY = public_key;

        protected virtual bool ValidateCertificate(byte[] certificateData) => string.IsNullOrEmpty(this.PUB_KEY) || new X509Certificate2(certificateData).GetPublicKeyString().Equals(this.PUB_KEY);
    }
}
