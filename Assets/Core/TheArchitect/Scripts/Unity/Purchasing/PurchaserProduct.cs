using System;

namespace TheArchitect.Unity.Purchasing
{
    [Serializable]
    public class PurchaserProduct
    {
        public string productKey;
        public string productIdAndroid;
        public string productIdiOS;
        public ProductType type;
        public double bonus;
    }
}
