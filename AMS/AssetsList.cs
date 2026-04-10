using System;
using System.Collections.Generic;
using System.Text;

namespace AMS
{
    class AssetsList
    {
        private List<Book> bookAssets = new List<Book>();
        private List<SoftwareLicense> softwareLicenseAssets = new List<SoftwareLicense>();
        private List<Hardware> hardwareAssets = new List<Hardware>();

        public AssetsList()
        {
            bookAssets.Add(new Book("Harry Potter", 500, "J.K. Rowling", "01-01-2000"));
            bookAssets.Add(new Book("Clean Code", 700, "Robert Martin", "01-01-2008"));

            softwareLicenseAssets.Add(new SoftwareLicense("Windows", 10000, 21, "Perpetual", "Never"));
            softwareLicenseAssets.Add(new SoftwareLicense("MS Office", 5000, 456, "Subscription", "04-04-2026"));

            hardwareAssets.Add(new Hardware("Laptop", 60000, 001, "Dell", 2));
            hardwareAssets.Add(new Hardware("Printer", 15000, 002, "HP", 1));
        }

        private int getChoiceForTypeOfAsset()
        {
            Console.WriteLine("Enter choice for type of asset");
            Console.WriteLine("1 Book");
            Console.WriteLine("2 Software License");
            Console.WriteLine("3 Hardware");
            int choice = Convert.ToInt32(Console.ReadLine());
            return choice;
        }

        private void getNameAndCost(out string name, out double cost)
        {
            Console.Write("Name: ");
            name = Console.ReadLine();
            Console.Write("Cost: ");
            cost = Convert.ToDouble(Console.ReadLine());

        }

        private void getBookDetails(out string name, out double cost, out string author, out string dateOfPublish) {
            getNameAndCost(out name, out cost);
            Console.Write("Author: ");
            author = Console.ReadLine();
            Console.Write("Date Of Publish (dd/mm/yyy): ");
            dateOfPublish = Console.ReadLine();
        }
        private void addBook()
        {
            string name = "No Name";
            double cost = 0;
            string author = "No Author";
            string dateOfPublish = "No Date Of Publish";
            getBookDetails(out name, out cost, out author, out dateOfPublish);
            bookAssets.Add(new Book(name, cost, author, dateOfPublish));
        }

        private void getSoftwareLicenseDetails(out string name, out double cost, out int licenseKey, out string licenseType, out string expirayDate)
        {
            getNameAndCost(out name, out cost);
            Console.Write("License Key: ");
            licenseKey = Convert.ToInt32(Console.ReadLine());
            Console.Write("License Type: ");
            licenseType = Console.ReadLine();
            Console.Write("Expirt Date: ");
            expirayDate = Console.ReadLine();
        }
        private void addSoftwareLicense()
        {
            string name = "No Name";
            double cost = 0;
            int licenseKey = 0;
            string licenseType = "";
            string expirayDate = "";
            getSoftwareLicenseDetails(out name, out cost, out licenseKey, out licenseType, out expirayDate);
            softwareLicenseAssets.Add(new SoftwareLicense(name, cost, licenseKey, licenseType, expirayDate));
        }
        
        private void getHardwareDetails(out string name, out double cost, out int serialNumber, out string model, out float warrantyPeriod)
        {
            getNameAndCost(out name, out cost);
            Console.Write("Serial Number: ");
            serialNumber = Convert.ToInt32(Console.ReadLine());
            Console.Write("Model");
            model = Console.ReadLine();
            Console.Write("Warranty Period: ");
            warrantyPeriod = Convert.ToSingle(Console.ReadLine());
        }

        private void addHardware()
        {
            string name = "No Name";
            double cost = 0;
            int serialNumber = 0;
            string model = "";
            float warrantyPeriod = 0;
            getHardwareDetails(out name, out cost, out serialNumber, out model, out warrantyPeriod);
            hardwareAssets.Add(new Hardware(name, cost, serialNumber, model, warrantyPeriod));
        }

        public void handleAddAsset()
        {
            int choice = getChoiceForTypeOfAsset();

            if (choice == 1)
            {
                addBook();
            } 
            else if(choice == 2)
            {
                addSoftwareLicense();
            }
            else
            {
                addHardware();
            }
        }

        private void viewBooks()
        {
            Console.WriteLine();
            Console.WriteLine("Asset Type: Books");
            Console.WriteLine("Asset Id\tName\tCost\tAuthor\tDate Of Publish");
            foreach (Book book in bookAssets)
            {
                book.dispayAssetDetails();
            }
        }

        private void viewSoftwareLicenses()
        {
            Console.WriteLine();
            Console.WriteLine("Asset Type: Software Licenses");
            Console.WriteLine("Asset Id\tName\tCost\tLicense Key\tLicense Type\tExpiry Date");
            foreach(SoftwareLicense license in softwareLicenseAssets)
            {
                license.dispayAssetDetails();
            }
        }

        private void viewHardwares()
        {
            Console.WriteLine();
            Console.WriteLine("Hardwares");
            Console.WriteLine("Asset Id\tName\tCost\tSerial Number\tModel\tWarranty Period");
            foreach(Hardware hardware in hardwareAssets)
            {
                hardware.dispayAssetDetails();
            }
        }

        public void viewAllAssets()
        {   
            if(bookAssets.Count > 0) viewBooks();
            if(softwareLicenseAssets.Count > 0) viewSoftwareLicenses();
            if(hardwareAssets.Count > 0) viewHardwares();
        }

        private void searchBook()
        {
            string bookName = Console.ReadLine();
            Book book = bookAssets.Find(b => b.AssetName.Contains(bookName));   
            if(book == null)
            {
                Console.WriteLine("Book not found!");
            }
            else
            {
                Console.WriteLine("Asset Id\tName\tCost\tAuthor\tDate Of Publish");
                book.dispayAssetDetails();
            }
        }

        private void searchSoftwareLicense()
        {
            string licenseName = Console.ReadLine();
            SoftwareLicense softeareLicense = softwareLicenseAssets.Find(s => s.AssetName.Contains(licenseName));
            if (softeareLicense == null)
            {
                Console.WriteLine("Software License not found!");
            }
            else
            {
                Console.WriteLine("Asset Id\tName\tCost\tLicense Key\tLicense Type\tExpiry Date");
                softeareLicense.dispayAssetDetails();
            }
        }

        private void searchHardware()
        {
            string hardwareName = Console.ReadLine();
            Hardware hardware = hardwareAssets.Find(h => h.AssetName.Contains(hardwareName));
            if(hardware == null)
            {
                Console.WriteLine("Hardware not found");
            }
            else
            {
                Console.WriteLine("Asset Id\tName\tCost\tSerial Number\tModel\tWarranty Period");
                hardware.dispayAssetDetails();
            }
        }

        public void handleSeachAsset()
        {
            int choice = getChoiceForTypeOfAsset();

            Console.Write("Enter asset name: ");

            if(choice == 1)
            {
                searchBook();
            } 
            else if(choice == 2)
            {
                searchSoftwareLicense();
            }
            else
            {
                searchHardware();
            }
        }

        private void updateBook(int identity)
        {
            int index = bookAssets.FindIndex(b => b.getAssetId() == identity);
            if(index == -1)
            {
                Console.WriteLine("Not Found");
            }
            else
            {
                string name = "No Name";
                double cost = 0;
                string author = "No Author";
                string dateOfPublish = "No Date Of Publish";
                getBookDetails(out name, out cost, out author, out dateOfPublish);
                bookAssets[index].AssetName = name;
                bookAssets[index].Cost = cost;
                bookAssets[index].Author = author;
                bookAssets[index].DateOfPublish = dateOfPublish;
            }
        }

        private void updateSoftwareLicense(int identity)
        {
            int index = softwareLicenseAssets.FindIndex(s => s.getAssetId() == identity);
            if (index == -1)
            {
                Console.WriteLine("Not Found");
            }
            else
            {
                string name = "No Name";
                double cost = 0;
                int licenseKey = 0;
                string licenseType = "";
                string expirayDate = "";
                getSoftwareLicenseDetails(out name, out cost, out licenseKey, out licenseType, out expirayDate);
                softwareLicenseAssets[index].AssetName = name;
                softwareLicenseAssets[index].Cost= cost;
                softwareLicenseAssets[index].LicenseKey = licenseKey;
                softwareLicenseAssets[index].LicenseType = licenseType;
                softwareLicenseAssets[index].ExpiryDate = expirayDate;
            }
        }

        private void updateHardware(int identity)
        {
            int index = hardwareAssets.FindIndex(h => h.getAssetId() == identity);
            if (index == -1)
            {
                Console.WriteLine("Not Found");
            }
            else
            {
                string name = "No Name";
                double cost = 0;
                int serialNumber = 0;
                string model = "";
                float warrantyPeriod = 0;
                getHardwareDetails(out name, out cost, out serialNumber, out model, out warrantyPeriod);
                hardwareAssets[index].AssetName = name; 
                hardwareAssets[index].Cost= cost;
                hardwareAssets[index].SerialNumber = serialNumber;
                hardwareAssets[index].Model = model;
                hardwareAssets[index].WarrantyPeriod = warrantyPeriod;
            }
        }

        public void handleUpdateAsset()
        {
            int choice = getChoiceForTypeOfAsset();
            Console.Write("Enter Identity: ");
            int identity = Convert.ToInt32(Console.ReadLine()); 
            if (choice == 1) updateBook(identity);
            else if (choice == 2) updateSoftwareLicense(identity);
            else updateHardware(identity);
        }

        private void deleteBook(int identity)
        {
            bookAssets.RemoveAll(b => b.getAssetId() == identity);
        }

        private void deleteSoftwareLicense(int identity)
        {
            softwareLicenseAssets.RemoveAll(s => s.getAssetId() == identity);
        }

        private void deleteHardware(int identity)
        {
            hardwareAssets.RemoveAll(h => h.getAssetId() == identity);
        }

        public void handleDeleteAsset()
        {
            int choice = getChoiceForTypeOfAsset();
            Console.Write("Enter Identity: ");
            int identity = Convert.ToInt32(Console.ReadLine());
            if (choice == 1) deleteBook(identity);
            else if (choice == 2) deleteSoftwareLicense(identity);
            else deleteHardware(identity);
        }

    }
}