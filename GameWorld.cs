using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

public class GameWorld
{
    public TileType[,] Map { get; set; }
    public List<Npc> Npcs { get; set; }
    public List<CraftedWeapon> Stash { get; set; }
    public List<CraftedArmor> ArmorStash { get; set; }
    public List<string> Logs { get; set; }
    public Random Rng { get; set; }
    public PlayerInventory Inventory { get; set; }
    public Player Player { get; set; }
    public bool TutorialActive { get; set; }
    public int TutorialStep { get; set; }
    public double Demand { get; set; }
    public int UpgradeLevel { get; set; }
    public int Ticks { get; set; }
    public int Day { get; set; }
    public List<Quest> ActiveQuests { get; set; }
    public int CraftedWeaponsToday { get; set; }
    public int SoldWeaponsToday { get; set; }
    public Npc CurrentNpc { get; set; }
    public DialogNode CurrentDialog { get; set; }
    public int DialogSelection { get; set; }
    public bool InDialog { get; set; }
    public int CameraX { get; set; }
    public int CameraY { get; set; }
    public int MapWidth { get; set; }
    public int MapHeight { get; set; }
    public int PlayerLevel { get; set; }
    public int PlayerExp { get; set; }
    public int Reputation { get; set; }
    public int TimeOfDay { get; set; } // 0-2400 (minutes in day)
    public bool IsNight { get; set; }
    public List<Monster> Monsters { get; set; }
    public List<Animal> Animals { get; set; }
    public int PlayerHealth { get; set; }
    public int PlayerMaxHealth { get; set; }
    public List<PlacedStructure> Structures { get; set; }
    public List<DroppedItem> DroppedItems { get; set; }
    
    public GameWorld(int w, int h)
    {
        MapWidth = w;
        MapHeight = h;
        Map = new TileType[h, w];
        Npcs = new List<Npc>();
        Stash = new List<CraftedWeapon>();
        ArmorStash = new List<CraftedArmor>();
        Logs = new List<string>();
        Rng = new Random();
        Inventory = new PlayerInventory();
        Player = new Player { X = w / 2, Y = h / 2, Gold = 200 };
        Player.EquippedArmor = new Dictionary<ArmorSlot, CraftedArmor>();
        Demand = 1.0;
        UpgradeLevel = 0;
        Day = 1;
        ActiveQuests = new List<Quest>();
        PlayerLevel = 1;
        PlayerExp = 0;
        Reputation = 0;
        TimeOfDay = 600; // Start at 6 AM
        IsNight = false;
        Monsters = new List<Monster>();
        Animals = new List<Animal>();
        PlayerHealth = 100;
        PlayerMaxHealth = 100;
        Structures = new List<PlacedStructure>();
        DroppedItems = new List<DroppedItem>();
        TutorialActive = true;
        TutorialStep = 0;
        Generate();
        SpawnAnimals();
        GiveStarterLoot();
        NewDay();
    }
    
    public void GiveStarterLoot()
    {
        // Give starter materials
        Inventory.AddMaterial(MaterialType.Wood, 10);
        Inventory.AddMaterial(MaterialType.Iron, 5);
        Inventory.AddMaterial(MaterialType.Stone, 8);
        Inventory.AddMaterial(MaterialType.Leather, 3);
        
        // Give starter weapon
        var starterWeapon = new CraftedWeapon("Rusty Dagger", WeaponType.Dagger, Condition.Fair, 0.8, 50, 
            new Dictionary<MaterialType, int> { { MaterialType.Iron, 1 } });
        Stash.Add(starterWeapon);
        
        // Give starter armor
        var starterHelmet = new CraftedArmor("Leather Cap", ArmorType.Helmet, ArmorSlot.Helmet, Condition.Fair, 0.7, 40,
            new Dictionary<MaterialType, int> { { MaterialType.Leather, 2 } });
        ArmorStash.Add(starterHelmet);
        
        Log("Welcome! You've been given starter equipment. Press I to open inventory.");
    }
    
    private void Generate()
    {
        // Generate varied terrain
        for (var y = 0; y < MapHeight; y++)
        {
            for (var x = 0; x < MapWidth; x++)
            {
                var r = Rng.NextDouble();
                var distFromCenter = Math.Sqrt(Math.Pow(x - MapWidth / 2, 2) + Math.Pow(y - MapHeight / 2, 2));
                var biomeFactor = distFromCenter / (MapWidth / 2);
                
                if (biomeFactor > 0.7)
                {
                    Map[y, x] = r < 0.3 ? TileType.Mountain : TileType.Stone;
                }
                else if (r < 0.1)
                {
                    Map[y, x] = TileType.Wood;
                }
                else if (r < 0.18)
                {
                    Map[y, x] = TileType.Ore;
                }
                else if (r < 0.25)
                {
                    Map[y, x] = TileType.Herbs;
                }
                else if (r < 0.28)
                {
                    Map[y, x] = TileType.Crystal;
                }
                else if (r < 0.3)
                {
                    Map[y, x] = TileType.Stone;
                }
                else if (r < 0.32 && biomeFactor > 0.5)
                {
                    Map[y, x] = TileType.Ore; // More ore in mountains
                }
                else
                {
                    Map[y, x] = TileType.Grass;
                }
            }
        }
        
        // Place NPCs
        var npcNames = new[] { "Lia", "Bram", "Tessa", "Kord", "Mira", "Thorn", "Aria", "Dax", "Zara", "Kai" };
        var npcTypes = new[] { "merchant", "questgiver", "blacksmith", "merchant", "questgiver" };
        
        for (var i = 0; i < 8; i++)
        {
            var x = Rng.Next(2, MapWidth - 2);
            var y = Rng.Next(2, MapHeight - 2);
            var name = npcNames[Rng.Next(npcNames.Length)];
            var type = npcTypes[Rng.Next(npcTypes.Length)];
            var mood = (NpcMood)Rng.Next(0, 3);
            Npcs.Add(new Npc(x, y, name, mood, type));
        }
        
        // Place special structures
        PlaceStructure(MapWidth / 4, MapHeight / 4, TileType.Forge);
        PlaceStructure(MapWidth * 3 / 4, MapHeight / 4, TileType.Shop);
        PlaceStructure(MapWidth / 2, MapHeight * 3 / 4, TileType.QuestBoard);
    }
    
    private void PlaceStructure(int x, int y, TileType type)
    {
        if (x >= 0 && x < MapWidth && y >= 0 && y < MapHeight)
        {
            Map[y, x] = type;
        }
    }
    
    public void NewDay()
    {
        Day++;
        TimeOfDay = 600; // Reset to 6 AM
        IsNight = false;
        Demand = 0.8 + Rng.NextDouble() * 0.6;
        CraftedWeaponsToday = 0;
        SoldWeaponsToday = 0;
        Monsters.Clear(); // Clear monsters at dawn
        Log($"Day {Day} begins. Market demand: {GetDemandDescriptor()}.");
        
        // Degrade weapons slightly each day
        foreach (var weapon in Stash)
        {
            if (Rng.NextDouble() < 0.1)
            {
                weapon.Degrade();
            }
        }
    }
    
    public void UpdateTime(int minutes)
    {
        TimeOfDay += minutes;
        if (TimeOfDay >= 2400)
        {
            TimeOfDay = 0;
            NewDay();
        }
        
        var wasNight = IsNight;
        IsNight = TimeOfDay < 600 || TimeOfDay >= 2000; // Night from 8 PM to 6 AM
        
        if (IsNight && !wasNight)
        {
            Log("Night falls... Monsters emerge!");
            SpawnMonsters();
        }
        else if (!IsNight && wasNight)
        {
            Log("Dawn breaks. The monsters retreat.");
            Monsters.Clear();
        }
    }
    
    private void SpawnMonsters()
    {
        var monsterCount = 5 + Rng.Next(10) + (Day / 3); // More monsters as days progress
        for (int i = 0; i < monsterCount; i++)
        {
            var x = Rng.Next(2, MapWidth - 2);
            var y = Rng.Next(2, MapHeight - 2);
            // Don't spawn on player or structures
            if ((x == Player.X && y == Player.Y) || 
                Map[y, x] == TileType.Forge || Map[y, x] == TileType.Shop || 
                Map[y, x] == TileType.QuestBoard || Structures.Any(s => s.X == x && s.Y == y))
            {
                continue;
            }
            
            // Spawn different types based on time and location
            MonsterType monsterType;
            var roll = Rng.NextDouble();
            if (roll < 0.2) monsterType = MonsterType.Robber;
            else if (roll < 0.35) monsterType = MonsterType.Orc;
            else if (roll < 0.5) monsterType = MonsterType.Ogre;
            else if (roll < 0.65) monsterType = MonsterType.Goblin;
            else if (roll < 0.8) monsterType = MonsterType.Skeleton;
            else if (roll < 0.9) monsterType = MonsterType.Wolf;
            else if (roll < 0.95) monsterType = MonsterType.Spider;
            else monsterType = MonsterType.Troll;
            
            Monsters.Add(new Monster(x, y, monsterType, PlayerLevel));
        }
    }
    
    public void SpawnAnimals()
    {
        var animalCount = 20 + Rng.Next(30);
        for (int i = 0; i < animalCount; i++)
        {
            var x = Rng.Next(2, MapWidth - 2);
            var y = Rng.Next(2, MapHeight - 2);
            if ((x == Player.X && y == Player.Y) || 
                Map[y, x] == TileType.Forge || Map[y, x] == TileType.Shop || 
                Map[y, x] == TileType.QuestBoard || Structures.Any(s => s.X == x && s.Y == y))
            {
                continue;
            }
            
            var animalType = (AnimalType)Rng.Next(Enum.GetValues(typeof(AnimalType)).Length);
            Animals.Add(new Animal(x, y, animalType));
        }
    }
    
    private string GetDemandDescriptor()
    {
        if (Demand < 0.9) return "Very Low";
        if (Demand < 1.0) return "Low";
        if (Demand < 1.15) return "Normal";
        if (Demand < 1.3) return "High";
        return "Very High";
    }
    
    public void Log(string msg)
    {
        Logs.Add($"[Day {Day}] {msg}");
        if (Logs.Count > 100) Logs.RemoveAt(0);
    }
    
    public void AddExp(int amount)
    {
        PlayerExp += amount;
        var expNeeded = PlayerLevel * 100;
        if (PlayerExp >= expNeeded)
        {
            PlayerExp -= expNeeded;
            PlayerLevel++;
            Log($"Level up! You are now level {PlayerLevel}!");
        }
    }
    
    public void CloseDialog()
    {
        InDialog = false;
        CurrentDialog = null;
        CurrentNpc = null;
        DialogSelection = 0;
    }
}

public enum TileType
{
    Grass, Wood, Ore, Herbs, Stone, Crystal, Water, Mountain, Forge, Shop, QuestBoard, Furnace, AdvancedFurnace, Workbench, StorageChest, Field, Desert, Swamp, Forest, Snow, Lava
}

public enum NpcMood
{
    Greedy, Fair, Generous
}

public class PlayerInventory
{
    private Dictionary<MaterialType, int> _materials = new();
    
    public int GetMaterialCount(MaterialType type)
    {
        return _materials.GetValueOrDefault(type, 0);
    }
    
    public void AddMaterial(MaterialType type, int amount = 1)
    {
        _materials[type] = GetMaterialCount(type) + amount;
    }
    
    public bool HasMaterials(Dictionary<MaterialType, int> required)
    {
        return required.All(kvp => GetMaterialCount(kvp.Key) >= kvp.Value);
    }
    
    public void SpendMaterials(Dictionary<MaterialType, int> required)
    {
        foreach (var kvp in required)
        {
            _materials[kvp.Key] = Math.Max(0, GetMaterialCount(kvp.Key) - kvp.Value);
        }
    }
    
    public Dictionary<MaterialType, int> GetAllMaterials()
    {
        return new Dictionary<MaterialType, int>(_materials);
    }
}

public class Player
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Gold { get; set; }
    public Dictionary<ArmorSlot, CraftedArmor> EquippedArmor { get; set; }
    public CraftedWeapon EquippedWeapon { get; set; }
    
    public Player()
    {
        EquippedArmor = new Dictionary<ArmorSlot, CraftedArmor>();
    }
    
    public int GetTotalDefense()
    {
        return EquippedArmor.Values.Sum(a => a?.Defense ?? 0);
    }
    
    public int GetTotalAttack()
    {
        return EquippedWeapon?.Attack ?? 5;
    }
}

public class Npc
{
    public int X { get; set; }
    public int Y { get; set; }
    public string Name { get; set; }
    public NpcMood Mood { get; set; }
    public string Type { get; set; }
    
    public Npc(int x, int y, string name, NpcMood mood, string type)
    {
        X = x;
        Y = y;
        Name = name;
        Mood = mood;
        Type = type;
    }
}

public enum MonsterType
{
    Goblin, Orc, Skeleton, Wolf, Spider, Troll, Dragon, Demon, Robber, Ogre, Bear, Deer, Boar, Bandit
}

public enum EntityType
{
    Monster, Animal, NPC, Player
}

public class Monster
{
    public int X { get; set; }
    public int Y { get; set; }
    public MonsterType Type { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Attack { get; set; }
    public int GoldReward { get; set; }
    public int ExpReward { get; set; }
    public int MoveCooldown { get; set; }
    public bool IsHostile { get; set; }
    
    public Monster(int x, int y, MonsterType type, int playerLevel)
    {
        X = x;
        Y = y;
        Type = type;
        
        var baseHealth = type switch
        {
            MonsterType.Goblin => 20,
            MonsterType.Orc => 50,
            MonsterType.Skeleton => 30,
            MonsterType.Wolf => 25,
            MonsterType.Spider => 15,
            MonsterType.Troll => 80,
            MonsterType.Dragon => 200,
            MonsterType.Demon => 120,
            MonsterType.Robber => 25,
            MonsterType.Ogre => 100,
            MonsterType.Bandit => 35,
            _ => 20
        };
        
        MaxHealth = baseHealth + playerLevel * 5;
        Health = MaxHealth;
        Attack = (baseHealth / 4) + playerLevel * 2;
        GoldReward = baseHealth / 2 + playerLevel * 3;
        ExpReward = baseHealth / 3 + playerLevel * 2;
        MoveCooldown = 0;
        IsHostile = true;
    }
}

public enum AnimalType
{
    Deer, Bear, Boar, Rabbit, Fox
}

public class Animal
{
    public int X { get; set; }
    public int Y { get; set; }
    public AnimalType Type { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int MoveCooldown { get; set; }
    public bool IsHostile { get; set; }
    
    public Animal(int x, int y, AnimalType type)
    {
        X = x;
        Y = y;
        Type = type;
        
        MaxHealth = type switch
        {
            AnimalType.Deer => 15,
            AnimalType.Bear => 60,
            AnimalType.Boar => 30,
            AnimalType.Rabbit => 5,
            AnimalType.Fox => 10,
            _ => 15
        };
        
        Health = MaxHealth;
        MoveCooldown = 0;
        IsHostile = type == AnimalType.Bear || type == AnimalType.Boar;
    }
}

public class DroppedItem
{
    public int X { get; set; }
    public int Y { get; set; }
    public MaterialType? Material { get; set; }
    public int Gold { get; set; }
    public int Exp { get; set; }
    public string ItemName { get; set; }
    public int Lifetime { get; set; } = 6000; // Ticks before despawn
    
    public DroppedItem(int x, int y, MaterialType? material = null, int gold = 0, int exp = 0, string itemName = "")
    {
        X = x;
        Y = y;
        Material = material;
        Gold = gold;
        Exp = exp;
        ItemName = itemName;
    }
}

public class PlacedStructure
{
    public int X { get; set; }
    public int Y { get; set; }
    public StructureType Type { get; set; }
    
    public PlacedStructure(int x, int y, StructureType type)
    {
        X = x;
        Y = y;
        Type = type;
    }
}

public enum StructureType
{
    Furnace, AdvancedFurnace, Workbench, StorageChest
}

