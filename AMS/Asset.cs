using System;

namespace AMS
{
    class Asset
    {
        static private int _assetId = 1;
        public string AssetName {  get; set; }
        protected int AssetId { get; set; }
        public double Cost {  get; set; }

        public Asset()
        {
            AssetName = "No Name";
            Cost = 0;
        }
        public Asset(string assetName, double cost)
        {
            this.AssetId = _assetId++;
            this.AssetName = assetName;
            this.Cost = cost;
        }

        public int getAssetId()
        {
            return AssetId;
        }
        virtual public void dispayAssetDetails()
        {
            Console.Write($"{this.AssetId}\t{this.AssetName}\t{this.Cost}\t");
        }

    }
}
