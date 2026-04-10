using System;

namespace AMS
{
    class Book : Asset
    {
        public string Author { get; set; }
        public string DateOfPublish { get; set; }

        public Book() : base()
        {
            Author = "No Author";
            DateOfPublish = "No Date Of Publish";
        }

        public Book(string assetName, double cost, string author, string dateOfPublish) : base(assetName, cost)
        {
            Author = author;
            DateOfPublish = dateOfPublish;
        }

        public override void dispayAssetDetails()
        {
            base.dispayAssetDetails();
            Console.WriteLine($"{this.Author}\t{this.DateOfPublish}\t");
        }
    }
}
