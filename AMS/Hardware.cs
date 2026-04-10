using System;

namespace AMS
{
    class Hardware : Asset
    {
        public int SerialNumber { get; set; }
        public string Model { get; set; }
        public float WarrantyPeriod { get; set; }

        public Hardware() : base()
        {
            SerialNumber = 0;
            Model = "No Model";
            WarrantyPeriod = 0;
        }

        public Hardware(string assetName, double cost, int serialNumber, string model, float warrantyPeriod) : base(assetName, cost)
        {
            SerialNumber = serialNumber;
            Model = model;
            WarrantyPeriod = warrantyPeriod;
        }

        public override void dispayAssetDetails()
        {
            base.dispayAssetDetails();
            Console.WriteLine($"{this.SerialNumber}\t{this.Model}\t{this.WarrantyPeriod}");
        }
    }
}
