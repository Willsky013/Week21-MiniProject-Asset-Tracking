using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;
using Week21_MiniProject_Asset_Tracking;

namespace Week21_MiniProject_Asset_Tracking
{
    internal class Assets
    {
        public class Asset
        {
            public int id { get; set; }
            public string office { get; set; } = "unknown";
            public string type { get; set; } = "unknown";
            public string brand { get; set; } = "unknown";
            public string model { get; set; } = "unknown";
            public string price { get; set; } = "0";

        public int UniqueID()
            {
                int randomid = new Random().Next(1, 10000);
                
                bool isUnique = true;

                foreach (var assetID in AssetManager.assetList)
                {
                    if (assetID.id == randomid)
                    {
                        isUnique = false; break;
                    }
                }
                if (isUnique)
                    return randomid;
                else
                    return UniqueID();
            }
        }
        public class Laptop : Asset
        {
            
            public Laptop(string office, string brand, string model, string price)
            {
                this.id = UniqueID();
                this.office = office;
                this.type = "Laptop";
                this.brand = brand;
                this.model = model;
                this.price = price;

                AssetManager.assetList.Add(this);
            }
        }
        public class Desktop : Asset
        {
            public Desktop(string office, string brand, string model, string price)
            {
                this.id = UniqueID();
                this.office = office;
                this.type = "Desktop";
                this.brand = brand;
                this.model = model;
                this.price = price;

                AssetManager.assetList.Add(this);
            }
        }
        public class Mobile : Asset
        {
            public Mobile(string office, string brand, string model, string price)
            {
                this.id = UniqueID();
                this.office = office;
                this.type = "Mobile";
                this.brand = brand;
                this.model = model;
                this.price = price;

                AssetManager.assetList.Add(this);
            }
        }
        public class Tablet : Asset
        {
            public Tablet(string office, string brand, string model, string price)
            {
                this.id = UniqueID();
                this.office = office;
                this.type = "Tablet";
                this.brand = brand;
                this.model = model;
                this.price = price;

                AssetManager.assetList.Add(this);
            }
        }
    }
}