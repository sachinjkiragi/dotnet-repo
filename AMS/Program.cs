using System;
using System.Globalization;

namespace AMS
{
    class Program
    {

        static void Main()
        {

            AssetsList assetsList = new AssetsList();
            int choice = 0;

            while (true)
            {
                Console.WriteLine("1 Add An Asset");
                Console.WriteLine("2 Search An Asset");
                Console.WriteLine("3 Update An Asset");
                Console.WriteLine("4 Delete An Asset");
                Console.WriteLine("5 View All Assets");
                Console.WriteLine("6 Exit");
                Console.Write("Enter Your Choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        assetsList.handleAddAsset();
                        break;
                    case 2:
                        assetsList.handleSeachAsset();
                        break;
                    case 3:
                        assetsList.handleUpdateAsset();
                        break;
                    case 4:
                        assetsList.handleDeleteAsset();
                        break;
                    case 5:
                        assetsList.viewAllAssets();
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }

        }
    }
}