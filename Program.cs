using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

// 3. Requirement: Item structure
class Item
{
    public string Name { get; set; } = "";
    public string Slot { get; set; } = "";
    public int Price { get; set; }
    public bool IsEquipped { get; set; } = false;
}

// 1. Requirement: Garden (Map) Structure
class Garden
{
    public string GardenName { get; set; } = "";
    public int TargetFlowerCount { get; set; }
    public string Difficulty { get; set; } = "";
}

// 6. Requirement: Achievement Structure
class Achievement
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Difficulty { get; set; } = "";
    public bool IsUnlocked { get; set; } = false;
    public int RewardNectar { get; set; }
}

// 9. Requirement: Leaderboard Entry Structure
class LeaderboardEntry
{
    public string BotanistName { get; set; } = "";
    public int Level { get; set; }
    public int WeedsCleared { get; set; }
    public int AchievementsUnlocked { get; set; }
    public int TotalScore { get; set; }
}

class Program
{
    static List<Garden> discoveredGardens = new List<Garden>();
    static Garden? activeGarden = null;

    // Player Stats, Progression & HUD
    static int playerLevel = 1;
    static int playerXP = 0;
    static int playerEnergy = 100;
    static int playerMaxEnergy = 100;
    static int playerNectar = 100;
    static List<Item> playerInventory = new List<Item>();

    // Achievement Stats
    static List<Achievement> achievementBoard = new List<Achievement>();
    static int totalWeedsCleared = 0;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        discoveredGardens.Add(new Garden { GardenName = "Starter_Meadow", TargetFlowerCount = 5, Difficulty = "Easy" });
        InitializeAchievements();

        while (true)
        {
            Console.Clear();
            // --- 8. REQUIREMENT: PLAYER HUD ---
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=================================================================");
            Console.WriteLine("                  🌸 SPRING DIARIES RPG 🌸                       ");
            Console.WriteLine("=================================================================");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[Level: {playerLevel}] | [XP: {playerXP}/{playerLevel * 100}] | [Energy: {playerEnergy}/{playerMaxEnergy}] | [Nectar: {playerNectar} 💰]");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=================================================================");
            Console.ForegroundColor = ConsoleColor.White;

            if (activeGarden != null)
                Console.WriteLine($"📍 Active Zone: {activeGarden.GardenName} | Target Flowers: {activeGarden.TargetFlowerCount}\n");
            else
                Console.WriteLine("📍 Active Zone: None. Please select a garden!\n");

            Console.WriteLine("1. Discover New Garden (Generate Map)");
            Console.WriteLine("2. Save Gardens to File (Export JSON)");
            Console.WriteLine("3. Load Gardens from File (Import JSON)");
            Console.WriteLine("4. Select a Garden to Explore");
            Console.WriteLine("5. Explore Garden & Clear Weeds (Play)");
            Console.WriteLine("6. Rest in the Greenhouse (Restore Energy)");
            Console.WriteLine("7. Open Inventory (Equip Gear)");
            Console.WriteLine("8. Visit the Botanical Store (Buy/Sell)");
            Console.WriteLine("9. View Achievements Board");
            Console.WriteLine("10. Export Top 100 Leaderboard (HTML)"); // 10. İSTER EKLENDİ
            Console.WriteLine("11. Exit");
            Console.Write("\nYour Choice: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1") GenerateNewGarden();
            else if (choice == "2") ExportGardensToJSON();
            else if (choice == "3") ImportGardensFromJSON();
            else if (choice == "4") SelectGarden();
            else if (choice == "5") ExploreGarden();
            else if (choice == "6") RestAndRecover();
            else if (choice == "7") OpenInventory();
            else if (choice == "8") OpenStore();
            else if (choice == "9") OpenAchievementsBoard();
            else if (choice == "10") ExportLeaderboard(); // ÇAĞRI EKLENDİ
            else if (choice == "11") break;
        }
    }

    static void GenerateNewGarden()
    {
        Console.Clear();
        Random rand = new Random();
        string[] prefixes = { "Mystical", "Peaceful", "Sunny", "Hidden", "Vibrant" };
        string[] suffixes = { "Valley", "Greenhouse", "Meadow", "Garden", "Forest" };
        string[] difficulties = { "Easy", "Medium", "Hard", "Veteran" };

        string randomName = prefixes[rand.Next(prefixes.Length)] + "_" + suffixes[rand.Next(suffixes.Length)] + "_" + rand.Next(10, 99);
        int flowers = rand.Next(5, 20);
        string diff = difficulties[rand.Next(difficulties.Length)];

        discoveredGardens.Add(new Garden { GardenName = randomName, TargetFlowerCount = flowers, Difficulty = diff });

        Console.WriteLine($"✨ New zone discovered: {randomName}");
        Console.WriteLine($"Difficulty: {diff} | Target Flowers to Find: {flowers}");
        Console.ReadLine();
    }

    static void ExportGardensToJSON()
    {
        Console.Clear();
        string jsonString = JsonSerializer.Serialize(discoveredGardens, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("gardens.json", jsonString);
        Console.WriteLine("💾 All discovered gardens have been exported to 'gardens.json'!");
        Console.ReadLine();
    }

    static void ImportGardensFromJSON()
    {
        Console.Clear();
        if (File.Exists("gardens.json"))
        {
            string jsonString = File.ReadAllText("gardens.json");
            var data = JsonSerializer.Deserialize<List<Garden>>(jsonString);
            if (data != null) discoveredGardens = data;
            Console.WriteLine("📖 Garden levels successfully imported from 'gardens.json'!");
        }
        else Console.WriteLine("❌ 'gardens.json' file not found.");
        Console.ReadLine();
    }

    static void SelectGarden()
    {
        Console.Clear();
        Console.WriteLine("--- AVAILABLE GARDENS ---");
        for (int i = 0; i < discoveredGardens.Count; i++)
            Console.WriteLine($"{i + 1}. {discoveredGardens[i].GardenName} ({discoveredGardens[i].Difficulty}) - Target: {discoveredGardens[i].TargetFlowerCount} Flowers");

        Console.Write("\nEnter the garden number you want to explore: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= discoveredGardens.Count)
        {
            activeGarden = discoveredGardens[index - 1];
            Console.WriteLine($"\n🌸 Traveling to {activeGarden.GardenName}. Get ready to connect with nature!");
        }
        Console.ReadLine();
    }

        // --- 3 & 7. REQUIREMENT METHODS (LOOT & PROGRESSION SYSTEM) WITH MOVEMENT! ---
        static void ExploreGarden()
        {
            Console.Clear();
            if (activeGarden == null)
            {
                Console.WriteLine("❌ Warning: No active garden selected! Please select a garden from the menu first.");
                Console.ReadLine();
                return;
            }

            if (playerEnergy < 15)
            {
                Console.WriteLine("💤 You are too tired to explore! Please rest in the Greenhouse.");
                Console.ReadLine();
                return;
            }

            playerEnergy -= 15;

            // --- MİNİ OYUN (HAREKET) SİSTEMİ BAŞLANGICI ---
            int playerX = 0, playerY = 0; // Botanikçinin başlangıç konumu
            Random rand = new Random();
            int weedX = rand.Next(1, 5);  // Otun rastgele X konumu (0'da başlamasın diye 1-4 arası)
            int weedY = rand.Next(1, 5);  // Otun rastgele Y konumu

            bool isWeedCaught = false;

            while (!isWeedCaught)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"🌸 --- EXPLORING: {activeGarden.GardenName} --- 🌸");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Use [W], [A], [S], [D] keys to move your Botanist [B] and catch the Weed [W]!\n");

                // 5x5 Izgara (Grid) Haritayı Ekrana Çizme
                for (int y = 0; y < 5; y++)
                {
                    for (int x = 0; x < 5; x++)
                    {
                        if (x == playerX && y == playerY)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("[B] "); // Botanikçi
                        }
                        else if (x == weedX && y == weedY)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("[W] "); // Zararlı Ot
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            Console.Write(" .  "); // Çimenler
                        }
                    }
                    Console.WriteLine("\n"); // Alt satıra geç
                }
                Console.ForegroundColor = ConsoleColor.White;

                // Oyuncudan W,A,S,D tuşlarını bekleme ve hareket ettirme
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                if (keyInfo.Key == ConsoleKey.W && playerY > 0) playerY--;
                else if (keyInfo.Key == ConsoleKey.S && playerY < 4) playerY++;
                else if (keyInfo.Key == ConsoleKey.A && playerX > 0) playerX--;
                else if (keyInfo.Key == ConsoleKey.D && playerX < 4) playerX++;

                // Eğer Botanikçi ile Ot aynı kareye geldiyse ot yakalandı!
                if (playerX == weedX && playerY == weedY)
                {
                    isWeedCaught = true;
                }
            }
            // --- MİNİ OYUN BİTİŞİ ---

            Console.Clear();
            totalWeedsCleared++;

            int gainedXP = rand.Next(25, 45);
            playerXP += gainedXP;
            int rewardNectar = rand.Next(20, 50);
            playerNectar += rewardNectar;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✨ Success! You caught and cleared the weed.\n🌟 Experience Gained: +{gainedXP} XP\n💰 Loot Dropped: +{rewardNectar} Flower Nectar!");
            Console.ForegroundColor = ConsoleColor.White;

            int requiredXP = playerLevel * 100;
            if (playerXP >= requiredXP)
            {
                playerXP -= requiredXP;
                playerLevel++;
                playerMaxEnergy += 20;
                playerEnergy = playerMaxEnergy;
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\n🎉 LEVEL UP! You are now a Level {playerLevel} Master Botanist!");
                Console.ForegroundColor = ConsoleColor.White;
            }

            if (rand.Next(100) < 50)
            {
                string[] seedPool = { "Rose_Seeds", "Sunflower_Seeds", "Lavender_Seeds", "Tulip_Seeds" };
                Item newLootItem = new Item { Name = seedPool[rand.Next(seedPool.Length)], Slot = "Seed", Price = 30, IsEquipped = false };
                playerInventory.Add(newLootItem);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"🎁 Rare Drop Found: [{newLootItem.Name}] added to your inventory!");
                Console.ForegroundColor = ConsoleColor.White;
            }

            CheckAchievements();
            Console.WriteLine("\nPress Enter to return to the sanctuary...");
            Console.ReadLine();
        }
    

    static void RestAndRecover()
    {
        Console.Clear();
        playerEnergy = playerMaxEnergy;
        Console.WriteLine("🍵 You rested in the Greenhouse, drank some herbal tea, and fully recovered your energy!");
        Console.ReadLine();
    }

    static void OpenInventory()
    {
        Console.Clear();
        Console.WriteLine("--- 🎒 BOTANIST INVENTORY ---");
        if (playerInventory.Count == 0) Console.WriteLine("Your inventory is currently empty.");
        else
        {
            for (int i = 0; i < playerInventory.Count; i++)
            {
                var item = playerInventory[i];
                Console.WriteLine($"{i + 1}. {item.Name} ({item.Slot}) - Value: {item.Price} Nectar - {(item.IsEquipped ? "[EQUIPPED]" : "[In Pouch]")}");
            }
            Console.Write("\nEnter item number to Equip/Unequip (or 0 to go back): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= playerInventory.Count)
            {
                var targetItem = playerInventory[choice - 1];
                if (targetItem.IsEquipped) targetItem.IsEquipped = false;
                else
                {
                    foreach (var invItem in playerInventory) if (invItem.Slot == targetItem.Slot) invItem.IsEquipped = false;
                    targetItem.IsEquipped = true;
                }
            }
        }
        Console.ReadLine();
    }

    static void OpenStore()
    {
        Console.Clear();
        Console.WriteLine($"--- 🏪 BOTANICAL STORE ---\nYour Balance: {playerNectar} Nectar\n");
        List<Item> storeItems = new List<Item> {
            new Item { Name = "Gardening_Gloves", Slot = "Hand", Price = 50 },
            new Item { Name = "Copper_Watering_Can", Slot = "Tool", Price = 120 },
            new Item { Name = "Sun_Hat", Slot = "Head", Price = 80 },
            new Item { Name = "Sturdy_Boots", Slot = "Boots", Price = 100 }
        };

        Console.WriteLine("1. BUY Gear and Tools\n2. SELL Seeds and Items (Recycle)");
        Console.Write("\nYour Choice (or 0 to leave): ");
        string storeChoice = Console.ReadLine() ?? "";

        if (storeChoice == "1")
        {
            Console.WriteLine("\n--- ITEMS FOR SALE ---");
            for (int i = 0; i < storeItems.Count; i++) Console.WriteLine($"{i + 1}. {storeItems[i].Name} [{storeItems[i].Slot}] - {storeItems[i].Price} Nectar");
            Console.Write("Enter item number to buy (or 0 to cancel): ");
            if (int.TryParse(Console.ReadLine(), out int buyIdx) && buyIdx > 0 && buyIdx <= storeItems.Count)
            {
                if (playerNectar >= storeItems[buyIdx - 1].Price)
                {
                    playerNectar -= storeItems[buyIdx - 1].Price;
                    playerInventory.Add(new Item { Name = storeItems[buyIdx - 1].Name, Slot = storeItems[buyIdx - 1].Slot, Price = storeItems[buyIdx - 1].Price, IsEquipped = false });
                    Console.WriteLine($"\n✅ Bought successfully!");
                }
                else Console.WriteLine("\n❌ Not enough Nectar!");
            }
        }
        else if (storeChoice == "2")
        {
            Console.WriteLine("\n--- YOUR ITEMS ---");
            if (playerInventory.Count == 0) Console.WriteLine("You have nothing to sell.");
            else
            {
                for (int i = 0; i < playerInventory.Count; i++) Console.WriteLine($"{i + 1}. {playerInventory[i].Name} - Sell Price: {playerInventory[i].Price / 2} Nectar");
                Console.Write("Enter item number to sell (or 0 to cancel): ");
                if (int.TryParse(Console.ReadLine(), out int sellIdx) && sellIdx > 0 && sellIdx <= playerInventory.Count)
                {
                    playerNectar += (playerInventory[sellIdx - 1].Price / 2);
                    playerInventory.RemoveAt(sellIdx - 1);
                    Console.WriteLine($"\n✅ Item sold!");
                }
            }
        }
        Console.ReadLine();
    }

    static void InitializeAchievements()
    {
        string[] difficulties = { "Easy", "Medium", "Hard", "Veteran" };
        for (int i = 1; i <= 16; i++)
        {
            achievementBoard.Add(new Achievement
            {
                Title = $"Nature's Guardian {i}",
                Description = $"Clear {i * 2} weeds to restore the garden.",
                Difficulty = difficulties[(i - 1) % 4],
                RewardNectar = i * 15
            });
        }
    }

    static void CheckAchievements()
    {
        for (int i = 0; i < achievementBoard.Count; i++)
        {
            if (totalWeedsCleared >= (i + 1) * 2 && !achievementBoard[i].IsUnlocked)
            {
                achievementBoard[i].IsUnlocked = true;
                playerNectar += achievementBoard[i].RewardNectar;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n🏆 ACHIEVEMENT UNLOCKED: {achievementBoard[i].Title}\nBonus Reward: +{achievementBoard[i].RewardNectar} Nectar!");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
    }

    static void OpenAchievementsBoard()
    {
        Console.Clear();
        Console.WriteLine("--- 🏆 ACHIEVEMENTS BOARD ---");
        Console.WriteLine("1. Show All\n2. Show Unlocked\n3. Filter by Difficulty\nYour Choice: ");
        string filterChoice = Console.ReadLine() ?? "";
        IEnumerable<Achievement> filteredList = achievementBoard;

        if (filterChoice == "2") filteredList = achievementBoard.Where(x => x.IsUnlocked);
        else if (filterChoice == "3")
        {
            Console.Write("Difficulty (Easy/Medium/Hard/Veteran): ");
            string targetDiff = Console.ReadLine() ?? "";
            filteredList = achievementBoard.Where(x => x.Difficulty.Equals(targetDiff, StringComparison.OrdinalIgnoreCase));
        }

        Console.WriteLine("\n--- RESULTS ---");
        foreach (var ach in filteredList)
            Console.WriteLine($"{(ach.IsUnlocked ? "[UNLOCKED]" : "[LOCKED]")} {ach.Title} | {ach.Difficulty} | {ach.RewardNectar} Nectar\n  -> {ach.Description}\n");
        Console.ReadLine();
    }

    // --- 9 & 10. REQUIREMENT METHODS (SCORE & HTML EXPORT) ---
    static void ExportLeaderboard()
    {
        Console.Clear();
        Console.WriteLine("Calculating scores and generating the Top 100 Botanists Leaderboard...");

        List<LeaderboardEntry> fullList = new List<LeaderboardEntry>();
        Random r = new Random();
        string[] botNames = { "FloraMaster", "GreenThumb", "NatureSoul", "DaisyDuke", "ForestKing", "OrchidQueen", "PlantWhisperer", "IvyClimber" };

        // 99 Tane Bot Oyuncu Üretimi
        for (int i = 0; i < 99; i++)
        {
            int simLevel = r.Next(1, 20);
            int simWeeds = r.Next(10, 200);
            int simAch = r.Next(0, 16);

            // Skor Formülü
            int botScore = (simLevel * 1000) + (simWeeds * 50) + (simAch * 500);

            fullList.Add(new LeaderboardEntry
            {
                BotanistName = botNames[r.Next(botNames.Length)] + "_" + r.Next(10, 99),
                Level = simLevel,
                WeedsCleared = simWeeds,
                AchievementsUnlocked = simAch,
                TotalScore = botScore
            });
        }

        // Kendi Oyuncumuzu Ekleme
        int playerAchCount = achievementBoard.Count(x => x.IsUnlocked);
        int playerScore = (playerLevel * 1000) + (totalWeedsCleared * 50) + (playerAchCount * 500);

        fullList.Add(new LeaderboardEntry
        {
            BotanistName = "You (Master Botanist)",
            Level = playerLevel,
            WeedsCleared = totalWeedsCleared,
            AchievementsUnlocked = playerAchCount,
            TotalScore = playerScore
        });

        // Skorları büyükten küçüğe sıralayıp İlk 100'ü al (Skor Sistemi)
        var top100 = fullList.OrderByDescending(x => x.TotalScore).Take(100).ToList();

        // Harika bir yeşil HTML Tablosu Şablonu (W3Schools tarzı)
        string html = @"<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8'>
<title>Top 100 Botanists</title>
<style>
    body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f4fdf4; color: #2d5a27; text-align: center; margin: 40px; }
    h1 { color: #2e7d32; text-transform: uppercase; letter-spacing: 2px; }
    table { width: 80%; margin: auto; border-collapse: collapse; box-shadow: 0 4px 8px rgba(0,0,0,0.1); background-color: white; }
    th { background-color: #4CAF50; color: white; padding: 15px; font-weight: bold; text-transform: uppercase; }
    td { padding: 12px; border-bottom: 1px solid #ddd; }
    tr:nth-child(even) { background-color: #e8f5e9; }
    tr:hover { background-color: #c8e6c9; cursor: default; }
    .highlight { font-weight: bold; background-color: #ffeb3b !important; color: #b71c1c; }
</style>
</head>
<body>
    <h1>🌸 GLOBAL BOTANIST LEADERBOARD 🌸</h1>
    <table>
        <tr><th>Rank</th><th>Botanist Name</th><th>Level</th><th>Weeds Cleared</th><th>Achievements</th><th>Total Score</th></tr>";

        // Tabloyu verilerle doldurma
        for (int i = 0; i < top100.Count; i++)
        {
            var entry = top100[i];
            string highlightClass = entry.BotanistName.Contains("You") ? "class='highlight'" : "";
            html += $"<tr {highlightClass}><td>{i + 1}</td><td>{entry.BotanistName}</td><td>{entry.Level}</td><td>{entry.WeedsCleared}</td><td>{entry.AchievementsUnlocked}</td><td>{entry.TotalScore}</td></tr>";
        }

        html += "</table></body></html>";

        // output.html dosyasına yazdırma
        File.WriteAllText("output.html", html);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n✅ Success! 'output.html' has been generated.");
        Console.WriteLine("You can find it in your project folder and double-click to open it in your browser.");
        Console.ForegroundColor = ConsoleColor.White;
        Console.ReadLine();
    }
}