using Week21_MiniProject_Asset_Tracking;

AssetManager.LoadAssetList();
Menu.DisplayMenu();

bool exit = false;

while (!exit)
{
    switch (Menu.CleanInput(Console.ReadLine() ?? ""))
    {
        case "1":
            Menu.AddAsset();
            break;
        case "2":
            Menu.ViewAssets();
            break;
        case "3":
            Console.WriteLine("Exiting...");
            AssetManager.SaveAssetList();
            exit = true;
            break;
        default:
            Console.WriteLine("Invalid option, please try again.");
            break;
    }
}