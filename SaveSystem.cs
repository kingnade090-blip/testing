using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class SaveData
{
    public PlayerSaveData Player { get; set; }
    public InventorySaveData Inventory { get; set; }
    public List<WeaponSaveData> Stash { get; set; }
    public int UpgradeLevel { get; set; }
    public int Day { get; set; }
    public double Demand { get; set; }
    public int PlayerLevel { get; set; }
    public int PlayerExp { get; set; }
    public int Reputation { get; set; }
    public List<QuestSaveData> ActiveQuests { get; set; }
    public TileType[,] Map { get; set; }
    public List<NpcSaveData> Npcs { get; set; }
}

public class PlayerSaveData
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Gold { get; set; }
}

public class InventorySaveData
{
    public Dictionary<string, int> Materials { get; set; }
}

public class WeaponSaveData
{
    public string Name { get; set; }
    public string Type { get; set; }
    public string Condition { get; set; }
    public double Quality { get; set; }
    public int Durability { get; set; }
    public int MaxDurability { get; set; }
    public int EstValue { get; set; }
    public Dictionary<string, int> MaterialsUsed { get; set; }
}

public class QuestSaveData
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int Reward { get; set; }
    public string TargetType { get; set; }
    public int TargetCount { get; set; }
    public int CurrentCount { get; set; }
    public string TargetWeapon { get; set; }
    public string TargetMaterial { get; set; }
    public bool Completed { get; set; }
}

public class NpcSaveData
{
    public int X { get; set; }
    public int Y { get; set; }
    public string Name { get; set; }
    public string Mood { get; set; }
    public string Type { get; set; }
}

public static class SaveSystem
{
    private const string SaveFileName = "savegame.json";
    
    public static void SaveGame(GameWorld world)
    {
        try
        {
            var saveData = new SaveData
            {
                Player = new PlayerSaveData
                {
                    X = world.Player.X,
                    Y = world.Player.Y,
                    Gold = world.Player.Gold
                },
                Inventory = new InventorySaveData
                {
                    Materials = world.Inventory.GetAllMaterials().ToDictionary(
                        kvp => kvp.Key.ToString(),
                        kvp => kvp.Value
                    )
                },
                Stash = world.Stash.Select(w => new WeaponSaveData
                {
                    Name = w.Name,
                    Type = w.Type.ToString(),
                    Condition = w.Condition.ToString(),
                    Quality = w.Quality,
                    Durability = w.Durability,
                    MaxDurability = w.MaxDurability,
                    EstValue = w.EstValue,
                    MaterialsUsed = w.MaterialsUsed.ToDictionary(
                        kvp => kvp.Key.ToString(),
                        kvp => kvp.Value
                    )
                }).ToList(),
                UpgradeLevel = world.UpgradeLevel,
                Day = world.Day,
                Demand = world.Demand,
                PlayerLevel = world.PlayerLevel,
                PlayerExp = world.PlayerExp,
                Reputation = world.Reputation,
                ActiveQuests = world.ActiveQuests.Select(q => new QuestSaveData
                {
                    Title = q.Title,
                    Description = q.Description,
                    Reward = q.Reward,
                    TargetType = q.TargetType.ToString(),
                    TargetCount = q.TargetCount,
                    CurrentCount = q.CurrentCount,
                    TargetWeapon = q.TargetWeapon,
                    TargetMaterial = q.TargetMaterial.ToString(),
                    Completed = q.Completed
                }).ToList(),
                Map = world.Map,
                Npcs = world.Npcs.Select(n => new NpcSaveData
                {
                    X = n.X,
                    Y = n.Y,
                    Name = n.Name,
                    Mood = n.Mood.ToString(),
                    Type = n.Type
                }).ToList()
            };
            
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(saveData, options);
            File.WriteAllText(SaveFileName, json);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to save game: {ex.Message}");
        }
    }
    
    public static bool LoadGame(GameWorld world)
    {
        try
        {
            if (!File.Exists(SaveFileName))
                return false;
            
            var json = File.ReadAllText(SaveFileName);
            var saveData = JsonSerializer.Deserialize<SaveData>(json);
            
            if (saveData == null)
                return false;
            
            // Restore player
            world.Player.X = saveData.Player.X;
            world.Player.Y = saveData.Player.Y;
            world.Player.Gold = saveData.Player.Gold;
            
            // Restore inventory
            world.Inventory = new PlayerInventory();
            foreach (var kvp in saveData.Inventory.Materials)
            {
                if (Enum.TryParse<MaterialType>(kvp.Key, out var matType))
                {
                    world.Inventory.AddMaterial(matType, kvp.Value);
                }
            }
            
            // Restore stash
            world.Stash = saveData.Stash.Select(w => new CraftedWeapon(
                w.Name,
                Enum.TryParse<WeaponType>(w.Type, out var wt) ? wt : WeaponType.Sword,
                Enum.TryParse<Condition>(w.Condition, out var cond) ? cond : Condition.Good,
                w.Quality,
                w.Durability,
                w.MaterialsUsed.ToDictionary(
                    kvp => Enum.TryParse<MaterialType>(kvp.Key, out var mt) ? mt : MaterialType.Wood,
                    kvp => kvp.Value
                )
            )).ToList();
            
            // Restore world state
            world.UpgradeLevel = saveData.UpgradeLevel;
            world.Day = saveData.Day;
            world.Demand = saveData.Demand;
            world.PlayerLevel = saveData.PlayerLevel;
            world.PlayerExp = saveData.PlayerExp;
            world.Reputation = saveData.Reputation;
            
            // Restore map
            if (saveData.Map != null && saveData.Map.GetLength(0) == world.MapHeight && 
                saveData.Map.GetLength(1) == world.MapWidth)
            {
                world.Map = saveData.Map;
            }
            
            // Restore NPCs
            world.Npcs = saveData.Npcs.Select(n => new Npc(
                n.X,
                n.Y,
                n.Name,
                Enum.TryParse<NpcMood>(n.Mood, out var mood) ? mood : NpcMood.Fair,
                n.Type
            )).ToList();
            
            // Restore quests
            world.ActiveQuests = saveData.ActiveQuests.Select(q => new Quest
            {
                Title = q.Title,
                Description = q.Description,
                Reward = q.Reward,
                TargetType = Enum.TryParse<QuestTarget>(q.TargetType, out var qt) ? qt : QuestTarget.CraftWeapon,
                TargetCount = q.TargetCount,
                CurrentCount = q.CurrentCount,
                TargetWeapon = q.TargetWeapon,
                TargetMaterial = Enum.TryParse<MaterialType>(q.TargetMaterial, out var mt) ? mt : MaterialType.Wood,
                Completed = q.Completed
            }).ToList();
            
            world.Log("Game loaded successfully!");
            return true;
        }
        catch (Exception ex)
        {
            world.Log($"Failed to load game: {ex.Message}");
            return false;
        }
    }
    
    public static bool SaveExists()
    {
        return File.Exists(SaveFileName);
    }
}


