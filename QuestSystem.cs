using System;
using System.Collections.Generic;

public enum QuestTarget
{
    CraftWeapon, SellWeapon, GatherMaterial, ReachLevel, CraftSpecificWeapon
}

public class Quest
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int Reward { get; set; }
    public QuestTarget TargetType { get; set; }
    public int TargetCount { get; set; }
    public int CurrentCount { get; set; }
    public string TargetWeapon { get; set; }
    public MaterialType TargetMaterial { get; set; }
    public bool Completed { get; set; }
    
    public bool CheckCompletion(GameWorld world)
    {
        if (Completed) return false;
        
        switch (TargetType)
        {
            case QuestTarget.CraftWeapon:
                if (world.CraftedWeaponsToday > 0)
                {
                    Completed = true;
                    return true;
                }
                break;
            case QuestTarget.SellWeapon:
                if (world.SoldWeaponsToday >= TargetCount)
                {
                    Completed = true;
                    return true;
                }
                break;
            case QuestTarget.GatherMaterial:
                if (world.Inventory.GetMaterialCount(TargetMaterial) >= TargetCount)
                {
                    Completed = true;
                    return true;
                }
                break;
        }
        return false;
    }
}

public class QuestSystem
{
    public List<Quest> GenerateQuests(Random rng, int playerLevel)
    {
        var quests = new List<Quest>();
        
        // Generate random quests based on player level
        var questTypes = new[] { QuestTarget.CraftWeapon, QuestTarget.SellWeapon, QuestTarget.GatherMaterial };
        var selectedType = questTypes[rng.Next(questTypes.Length)];
        
        switch (selectedType)
        {
            case QuestTarget.CraftWeapon:
                quests.Add(new Quest
                {
                    Title = "Craft a Weapon",
                    Description = "Craft any weapon",
                    Reward = 150 + playerLevel * 20,
                    TargetType = QuestTarget.CraftWeapon,
                    TargetCount = 1
                });
                break;
            case QuestTarget.SellWeapon:
                quests.Add(new Quest
                {
                    Title = "Sell Weapons",
                    Description = $"Sell {rng.Next(2, 5)} weapons",
                    Reward = 200 + playerLevel * 30,
                    TargetType = QuestTarget.SellWeapon,
                    TargetCount = rng.Next(2, 5)
                });
                break;
            case QuestTarget.GatherMaterial:
                var materials = new[] { MaterialType.Wood, MaterialType.Iron, MaterialType.Crystal };
                var mat = materials[rng.Next(materials.Length)];
                quests.Add(new Quest
                {
                    Title = "Gather Materials",
                    Description = $"Collect {rng.Next(5, 15)} {GameData.Materials[mat].Name}",
                    Reward = 100 + playerLevel * 15,
                    TargetType = QuestTarget.GatherMaterial,
                    TargetMaterial = mat,
                    TargetCount = rng.Next(5, 15)
                });
                break;
        }
        
        return quests;
    }
}

