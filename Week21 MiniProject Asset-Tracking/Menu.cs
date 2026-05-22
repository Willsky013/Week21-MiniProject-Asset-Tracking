using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Text.RegularExpressions;
using System.Security.Cryptography.X509Certificates;

namespace Week21_MiniProject_Asset_Tracking
{
    internal class Menu
    {
        public static void AddAsset()
        {
            string[] assetOptions = new string[]
            {
                "Laptop", "Desktop", "Mobile", "Tablet", "Return to Main Menu"
            };
            bool exit = false;
            
            while (!exit)
            {
                Menu.DisplayOptions("What asset type would you like to add?", assetOptions);
                switch (Menu.CleanInput(Console.ReadLine() ?? ""))
                {
                    case "1":
                        AssetManager.NewAsset(1);
                        break;
                    case "2":
                        AssetManager.NewAsset(2);
                        break;
                    case "3":
                        AssetManager.NewAsset(3);
                        break;
                    case "4":
                        AssetManager.NewAsset(4);
                        break;
                    case "5":
                        Console.WriteLine("Returning to Main Menu...");
                        Menu.DisplayMenu();
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option, please try again.");
                        break;
                }
            }
        }
        public static void ViewAssets()
        {
            Menu.AddLine();
            Console.WriteLine($"{"Unique ID",-10}{"Office",-18}{"Type",-18}{"Brand",-18}{"Model",-18}{"Price",-18}");
            Menu.AddLine();

            foreach (var asset in AssetManager.assetList)
            {
                Console.WriteLine($"{asset.id,-10}{asset.office,-18}{asset.type,-18}{asset.brand,-18}{asset.model,-18}{asset.price,-18:C}");

            }
        }
        public static void DisplayMenu()
        {
            string[] mainMenuOptions = new string[]
            {
            "Add Asset", "View Assets", "Exit"
            };
            Menu.DisplayOptions("Asset Tracking Menu", mainMenuOptions);
        }
        public static void DisplayOptions(string menuName, string[] options)
        {
            Menu.AddLine();
            Console.WriteLine(menuName);
            Menu.AddLine();

            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {options[i]}");
            }
            Console.Write("Select an option: ");
        }

        public static string CleanInput(string input)
        {
            input = Regex.Replace(input, "\\s+", " ").Trim().ToLower();
            
            if (input != "")
            {
                input = char.ToUpper(input[0]) + input.Substring(1);
            }
            
            return input;
        } 
        public static void AddLine()
        {
            Console.WriteLine(new string('-', 120));
        }
    }
}
