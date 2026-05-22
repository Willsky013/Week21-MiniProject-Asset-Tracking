using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Linq;
using static Week21_MiniProject_Asset_Tracking.Assets;

namespace Week21_MiniProject_Asset_Tracking
{
    internal class AssetManager
    {
        public static List<Asset> assetList = new List<Asset>();
        static string path = "products.json";
        public static void LoadAssetList()
        {

            if (File.Exists(path))
            {
                assetList = JsonSerializer.Deserialize<List<Asset>>(File.ReadAllText(path)) ?? new List<Asset>();
            }
        }
        public static void SaveAssetList()
        {
            string json = JsonSerializer.Serialize(assetList);
            File.WriteAllText(path, json);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Assets saved to file!"); Console.ResetColor();
        }

        public static void NewAsset(int assetType)
        {
            Console.Write("Enter office:"); string office = Menu.CleanInput(Console.ReadLine() ?? "");
            Console.Write("Enter brand:"); string brand = Menu.CleanInput(Console.ReadLine() ?? "");
            Console.Write("Enter model:"); string model = Menu.CleanInput(Console.ReadLine() ?? "");
            Console.Write("Enter price:"); string price = Menu.CleanInput(Console.ReadLine() ?? "");


            Asset newAsset = assetType switch
            {
                1 => new Laptop(office, brand , model, price),
                2 => new Desktop(office, brand , model, price),
                3 => new Mobile(office, brand , model, price),
                4 => new Tablet(office, brand, model, price),
                _ => throw new ArgumentException("Invalid asset type")
            };
        }
    }
}
