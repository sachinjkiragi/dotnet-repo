using System;

namespace AMS
{
    class SoftwareLicense : Asset
    {
        public int LicenseKey { get; set; }
        public string LicenseType { get; set; }
        public string ExpiryDate { get; set; }

        public SoftwareLicense() : base()
        {
            LicenseKey = -1;
            LicenseType = "No License Type";
            ExpiryDate = "No Expiry Date";
        }

        public SoftwareLicense(string assetName, double cost, int licenseKey, string licenseType, string expiryDate) : base (assetName, cost)
        {
            LicenseKey = licenseKey;
            LicenseType = licenseType;
            ExpiryDate = expiryDate;
        }

        public override void dispayAssetDetails()
        {
            base.dispayAssetDetails();
            Console.WriteLine($"{this.LicenseKey}\t{this.LicenseType}\t{this.ExpiryDate}");
        }

    }
}
