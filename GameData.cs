using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

public enum MaterialType
{
    Wood, Ore, Herbs, Stone, Crystal, Iron, Gold, Silver, Leather, Cloth, Gem, Bone, Coal, Obsidian, Mithril, Adamantite, DragonScale, PhoenixFeather, VoidEssence, EnderPearl, Netherite, Prismarine
}

public enum WeaponType
{
    Sword, Bow, Staff, Hammer, Dagger, Axe, Spear, Wand, Mace, Crossbow, Scythe, Katana, Rapier, Glaive, Warhammer
}

public enum ArmorType
{
    Helmet, Chestplate, Leggings, Boots, Gloves, Shield
}

public enum ArmorSlot
{
    Helmet, Chest, Legs, Feet, Hands, Shield, Weapon
}

public enum Condition
{
    Broken, Poor, Fair, Good, Excellent, Pristine, Legendary
}

public enum Biome
{
    Plains, Forest, Mountain, Desert, Swamp, Tundra, CrystalCave
}

public class Material
{
    public MaterialType Type { get; set; }
    public string Name { get; set; }
    public int Rarity { get; set; } // 1-10
    public Color Color { get; set; }
    
    public Material(MaterialType type, string name, int rarity, Color color)
    {
        Type = type;
        Name = name;
        Rarity = rarity;
        Color = color;
    }
}

public class WeaponRecipe
{
    public string Name { get; set; }
    public WeaponType Type { get; set; }
    public Dictionary<MaterialType, int> Materials { get; set; }
    public int BasePrice { get; set; }
    public int RequiredLevel { get; set; }
    public string Description { get; set; }
    
    public WeaponRecipe(string name, WeaponType type, Dictionary<MaterialType, int> materials, int basePrice, int requiredLevel, string description)
    {
        Name = name;
        Type = type;
        Materials = materials;
        BasePrice = basePrice;
        RequiredLevel = requiredLevel;
        Description = description;
    }
}

public class ArmorRecipe
{
    public string Name { get; set; }
    public ArmorType Type { get; set; }
    public ArmorSlot Slot { get; set; }
    public Dictionary<MaterialType, int> Materials { get; set; }
    public int BasePrice { get; set; }
    public int RequiredLevel { get; set; }
    public string Description { get; set; }
    
    public ArmorRecipe(string name, ArmorType type, ArmorSlot slot, Dictionary<MaterialType, int> materials, int basePrice, int requiredLevel, string description)
    {
        Name = name;
        Type = type;
        Slot = slot;
        Materials = materials;
        BasePrice = basePrice;
        RequiredLevel = requiredLevel;
        Description = description;
    }
}

public class CraftedWeapon
{
    public string Name { get; set; }
    public WeaponType Type { get; set; }
    public Condition Condition { get; set; }
    public double Quality { get; set; } // 0.0 - 2.0
    public int Durability { get; set; }
    public int MaxDurability { get; set; }
    public int EstValue { get; set; }
    public Dictionary<MaterialType, int> MaterialsUsed { get; set; }
    public DateTime CraftedDate { get; set; }
    public int Attack { get; set; }
    
    public CraftedWeapon(string name, WeaponType type, Condition condition, double quality, int durability, Dictionary<MaterialType, int> materialsUsed)
    {
        Name = name;
        Type = type;
        Condition = condition;
        Quality = quality;
        Durability = MaxDurability = durability;
        MaterialsUsed = materialsUsed;
        CraftedDate = DateTime.Now;
        Attack = (int)(quality * 10 + durability / 10);
        CalculateValue();
    }
    
    private void CalculateValue()
    {
        var conditionMultiplier = Condition switch
        {
            Condition.Broken => 0.1,
            Condition.Poor => 0.4,
            Condition.Fair => 0.7,
            Condition.Good => 1.0,
            Condition.Excellent => 1.3,
            Condition.Pristine => 1.6,
            Condition.Legendary => 2.5,
            _ => 1.0
        };
        
        var durabilityMultiplier = (double)Durability / MaxDurability;
        EstValue = (int)(Quality * conditionMultiplier * durabilityMultiplier * 100);
    }
    
    public void Degrade()
    {
        if (Durability > 0)
        {
            Durability = Math.Max(0, Durability - 1);
            UpdateCondition();
            CalculateValue();
        }
    }
    
    private void UpdateCondition()
    {
        var ratio = (double)Durability / MaxDurability;
        Condition = ratio switch
        {
            <= 0 => Condition.Broken,
            <= 0.2 => Condition.Poor,
            <= 0.4 => Condition.Fair,
            <= 0.6 => Condition.Good,
            <= 0.8 => Condition.Excellent,
            <= 0.95 => Condition.Pristine,
            _ => Condition.Legendary
        };
    }
}

public class CraftedArmor
{
    public string Name { get; set; }
    public ArmorType Type { get; set; }
    public ArmorSlot Slot { get; set; }
    public Condition Condition { get; set; }
    public double Quality { get; set; }
    public int Durability { get; set; }
    public int MaxDurability { get; set; }
    public int EstValue { get; set; }
    public int Defense { get; set; }
    public Dictionary<MaterialType, int> MaterialsUsed { get; set; }
    public DateTime CraftedDate { get; set; }
    
    public CraftedArmor(string name, ArmorType type, ArmorSlot slot, Condition condition, double quality, int durability, Dictionary<MaterialType, int> materialsUsed)
    {
        Name = name;
        Type = type;
        Slot = slot;
        Condition = condition;
        Quality = quality;
        Durability = MaxDurability = durability;
        MaterialsUsed = materialsUsed;
        CraftedDate = DateTime.Now;
        Defense = (int)(quality * 5 + durability / 20);
        CalculateValue();
    }
    
    private void CalculateValue()
    {
        var conditionMultiplier = Condition switch
        {
            Condition.Broken => 0.1,
            Condition.Poor => 0.4,
            Condition.Fair => 0.7,
            Condition.Good => 1.0,
            Condition.Excellent => 1.3,
            Condition.Pristine => 1.6,
            Condition.Legendary => 2.5,
            _ => 1.0
        };
        
        var durabilityMultiplier = (double)Durability / MaxDurability;
        EstValue = (int)(Quality * conditionMultiplier * durabilityMultiplier * 80);
    }
    
    public void Degrade()
    {
        if (Durability > 0)
        {
            Durability = Math.Max(0, Durability - 1);
            UpdateCondition();
            CalculateValue();
        }
    }
    
    private void UpdateCondition()
    {
        var ratio = (double)Durability / MaxDurability;
        Condition = ratio switch
        {
            <= 0 => Condition.Broken,
            <= 0.2 => Condition.Poor,
            <= 0.4 => Condition.Fair,
            <= 0.6 => Condition.Good,
            <= 0.8 => Condition.Excellent,
            <= 0.95 => Condition.Pristine,
            _ => Condition.Legendary
        };
    }
}

public static class GameData
{
    public static readonly Dictionary<MaterialType, Material> Materials = new()
    {
        { MaterialType.Wood, new Material(MaterialType.Wood, "Wood", 1, Color.FromArgb(101, 67, 33)) },
        { MaterialType.Ore, new Material(MaterialType.Ore, "Iron", 2, Color.FromArgb(128, 128, 128)) },
        { MaterialType.Herbs, new Material(MaterialType.Herbs, "Herbs", 1, Color.FromArgb(50, 205, 50)) },
        { MaterialType.Stone, new Material(MaterialType.Stone, "Stone", 1, Color.FromArgb(105, 105, 105)) },
        { MaterialType.Crystal, new Material(MaterialType.Crystal, "Crystal", 5, Color.FromArgb(138, 43, 226)) },
        { MaterialType.Iron, new Material(MaterialType.Iron, "Iron", 3, Color.FromArgb(169, 169, 169)) },
        { MaterialType.Gold, new Material(MaterialType.Gold, "Gold", 7, Color.FromArgb(255, 215, 0)) },
        { MaterialType.Silver, new Material(MaterialType.Silver, "Silver", 6, Color.FromArgb(192, 192, 192)) },
        { MaterialType.Leather, new Material(MaterialType.Leather, "Leather", 2, Color.FromArgb(139, 90, 43)) },
        { MaterialType.Cloth, new Material(MaterialType.Cloth, "Cloth", 1, Color.FromArgb(255, 250, 250)) },
        { MaterialType.Gem, new Material(MaterialType.Gem, "Gem", 8, Color.FromArgb(255, 20, 147)) },
        { MaterialType.Bone, new Material(MaterialType.Bone, "Bone", 2, Color.FromArgb(245, 245, 220)) },
        { MaterialType.Coal, new Material(MaterialType.Coal, "Coal", 2, Color.FromArgb(20, 20, 20)) },
        { MaterialType.Obsidian, new Material(MaterialType.Obsidian, "Obsidian", 6, Color.FromArgb(50, 0, 50)) },
        { MaterialType.Mithril, new Material(MaterialType.Mithril, "Mithril", 7, Color.FromArgb(176, 196, 222)) },
        { MaterialType.Adamantite, new Material(MaterialType.Adamantite, "Adamantite", 8, Color.FromArgb(192, 192, 192)) },
        { MaterialType.DragonScale, new Material(MaterialType.DragonScale, "Dragon Scale", 9, Color.FromArgb(255, 140, 0)) },
        { MaterialType.PhoenixFeather, new Material(MaterialType.PhoenixFeather, "Phoenix Feather", 9, Color.FromArgb(255, 69, 0)) },
        { MaterialType.VoidEssence, new Material(MaterialType.VoidEssence, "Void Essence", 10, Color.FromArgb(25, 25, 112)) },
        { MaterialType.EnderPearl, new Material(MaterialType.EnderPearl, "Ender Pearl", 8, Color.FromArgb(138, 43, 226)) },
        { MaterialType.Netherite, new Material(MaterialType.Netherite, "Netherite", 9, Color.FromArgb(139, 0, 0)) },
        { MaterialType.Prismarine, new Material(MaterialType.Prismarine, "Prismarine", 7, Color.FromArgb(0, 191, 255)) }
    };
    
    public static readonly List<WeaponRecipe> Recipes = new()
    {
        // Basic weapons
        new("Iron Sword", WeaponType.Sword, new() { { MaterialType.Iron, 3 }, { MaterialType.Wood, 1 } }, 90, 1, "A sturdy iron blade"),
        new("Hunter Bow", WeaponType.Bow, new() { { MaterialType.Wood, 3 }, { MaterialType.Leather, 1 }, { MaterialType.Herbs, 1 } }, 80, 1, "A reliable hunting bow"),
        new("Arcane Staff", WeaponType.Staff, new() { { MaterialType.Wood, 1 }, { MaterialType.Crystal, 1 }, { MaterialType.Herbs, 4 } }, 120, 2, "Channel magical energy"),
        new("War Hammer", WeaponType.Hammer, new() { { MaterialType.Iron, 5 }, { MaterialType.Wood, 2 } }, 150, 2, "Heavy crushing weapon"),
        new("Shadow Dagger", WeaponType.Dagger, new() { { MaterialType.Iron, 2 }, { MaterialType.Herbs, 2 } }, 70, 1, "Quick and deadly"),
        
        // Intermediate weapons
        new("Steel Sword", WeaponType.Sword, new() { { MaterialType.Iron, 5 }, { MaterialType.Crystal, 1 } }, 200, 3, "Enhanced with crystal"),
        new("Silver Rapier", WeaponType.Rapier, new() { { MaterialType.Silver, 3 }, { MaterialType.Iron, 2 } }, 180, 3, "Elegant and precise"),
        new("Crossbow", WeaponType.Crossbow, new() { { MaterialType.Iron, 3 }, { MaterialType.Wood, 4 }, { MaterialType.Leather, 2 } }, 220, 3, "Powerful ranged weapon"),
        new("Battle Axe", WeaponType.Axe, new() { { MaterialType.Iron, 4 }, { MaterialType.Wood, 3 } }, 190, 3, "Devastating axe"),
        new("Mystic Wand", WeaponType.Wand, new() { { MaterialType.Crystal, 2 }, { MaterialType.Wood, 1 }, { MaterialType.Gem, 1 } }, 250, 4, "Magical focus"),
        
        // Advanced weapons
        new("Katana", WeaponType.Katana, new() { { MaterialType.Iron, 6 }, { MaterialType.Leather, 2 }, { MaterialType.Crystal, 1 } }, 300, 5, "Mastercrafted blade"),
        new("Glaive", WeaponType.Glaive, new() { { MaterialType.Iron, 5 }, { MaterialType.Wood, 4 } }, 280, 4, "Long reach polearm"),
        new("Warhammer", WeaponType.Warhammer, new() { { MaterialType.Iron, 7 }, { MaterialType.Leather, 3 } }, 320, 5, "Massive two-handed hammer"),
        new("Scythe", WeaponType.Scythe, new() { { MaterialType.Iron, 4 }, { MaterialType.Wood, 3 }, { MaterialType.Bone, 2 } }, 270, 4, "Harvester of souls"),
        new("Elven Bow", WeaponType.Bow, new() { { MaterialType.Wood, 5 }, { MaterialType.Crystal, 2 }, { MaterialType.Herbs, 3 } }, 350, 6, "Enchanted longbow"),
        
        // Legendary weapons
        new("Dragonbone Sword", WeaponType.Sword, new() { { MaterialType.Bone, 5 }, { MaterialType.Crystal, 3 }, { MaterialType.Gem, 2 } }, 500, 8, "Forged from dragon remains"),
        new("Phoenix Staff", WeaponType.Staff, new() { { MaterialType.Crystal, 4 }, { MaterialType.Gem, 3 }, { MaterialType.Herbs, 5 } }, 600, 9, "Burns with eternal flame"),
        new("Starlight Blade", WeaponType.Sword, new() { { MaterialType.Silver, 5 }, { MaterialType.Crystal, 4 }, { MaterialType.Gem, 3 } }, 700, 10, "Cuts through darkness"),
        new("Titan's Hammer", WeaponType.Warhammer, new() { { MaterialType.Iron, 10 }, { MaterialType.Gold, 3 }, { MaterialType.Crystal, 3 } }, 800, 10, "Wielded by giants"),
        new("Void Dagger", WeaponType.Dagger, new() { { MaterialType.Crystal, 3 }, { MaterialType.Gem, 2 }, { MaterialType.Bone, 3 } }, 550, 8, "Absorbs light itself"),
        
        // More variety
        new("Iron Spear", WeaponType.Spear, new() { { MaterialType.Iron, 3 }, { MaterialType.Wood, 3 } }, 140, 2, "Simple polearm"),
        new("Crystal Spear", WeaponType.Spear, new() { { MaterialType.Crystal, 3 }, { MaterialType.Iron, 2 } }, 380, 6, "Piercing light"),
        new("Mace", WeaponType.Mace, new() { { MaterialType.Iron, 4 }, { MaterialType.Wood, 2 } }, 160, 2, "Blunt force"),
        new("Golden Mace", WeaponType.Mace, new() { { MaterialType.Gold, 3 }, { MaterialType.Iron, 3 } }, 450, 7, "Royal weapon"),
        new("Bone Spear", WeaponType.Spear, new() { { MaterialType.Bone, 4 }, { MaterialType.Leather, 2 } }, 200, 3, "Primitive but effective"),
        
        // Even more recipes...
        new("Frost Blade", WeaponType.Sword, new() { { MaterialType.Silver, 4 }, { MaterialType.Crystal, 2 }, { MaterialType.Gem, 1 } }, 400, 6, "Freezes enemies"),
        new("Flame Bow", WeaponType.Bow, new() { { MaterialType.Wood, 4 }, { MaterialType.Crystal, 2 }, { MaterialType.Herbs, 4 } }, 420, 6, "Burns targets"),
        new("Thunder Staff", WeaponType.Staff, new() { { MaterialType.Crystal, 3 }, { MaterialType.Gem, 2 }, { MaterialType.Iron, 2 } }, 480, 7, "Calls lightning"),
        new("Venom Dagger", WeaponType.Dagger, new() { { MaterialType.Iron, 3 }, { MaterialType.Herbs, 5 }, { MaterialType.Bone, 2 } }, 320, 5, "Poisonous edge"),
        new("Guardian Axe", WeaponType.Axe, new() { { MaterialType.Iron, 5 }, { MaterialType.Crystal, 2 }, { MaterialType.Leather, 2 } }, 360, 5, "Protects wielder"),
        
        new("Moonlight Rapier", WeaponType.Rapier, new() { { MaterialType.Silver, 4 }, { MaterialType.Crystal, 3 } }, 440, 7, "Gleams in darkness"),
        new("Earth Hammer", WeaponType.Hammer, new() { { MaterialType.Stone, 5 }, { MaterialType.Iron, 3 }, { MaterialType.Wood, 2 } }, 340, 5, "Ground-shaking"),
        new("Wind Glaive", WeaponType.Glaive, new() { { MaterialType.Wood, 5 }, { MaterialType.Crystal, 2 }, { MaterialType.Leather, 2 } }, 380, 6, "Swift as air"),
        new("Blood Scythe", WeaponType.Scythe, new() { { MaterialType.Iron, 5 }, { MaterialType.Bone, 3 }, { MaterialType.Gem, 1 } }, 520, 8, "Drains life"),
        new("Divine Crossbow", WeaponType.Crossbow, new() { { MaterialType.Gold, 4 }, { MaterialType.Crystal, 3 }, { MaterialType.Leather, 3 } }, 650, 9, "Blessed weapon"),
        
        new("Obsidian Blade", WeaponType.Sword, new() { { MaterialType.Iron, 8 }, { MaterialType.Crystal, 2 } }, 380, 6, "Dark and sharp"),
        new("Ivory Wand", WeaponType.Wand, new() { { MaterialType.Bone, 4 }, { MaterialType.Crystal, 2 }, { MaterialType.Gem, 1 } }, 300, 5, "Elegant magic"),
        new("Steel Katana", WeaponType.Katana, new() { { MaterialType.Iron, 7 }, { MaterialType.Leather, 3 } }, 360, 5, "Refined technique"),
        new("Crystal Mace", WeaponType.Mace, new() { { MaterialType.Crystal, 4 }, { MaterialType.Iron, 3 } }, 420, 6, "Shattering force"),
        new("Golden Spear", WeaponType.Spear, new() { { MaterialType.Gold, 4 }, { MaterialType.Wood, 3 } }, 500, 8, "Royal guard weapon"),
        
        new("Shadow Blade", WeaponType.Sword, new() { { MaterialType.Iron, 5 }, { MaterialType.Crystal, 3 }, { MaterialType.Herbs, 3 } }, 460, 7, "Moves unseen"),
        new("Nature Staff", WeaponType.Staff, new() { { MaterialType.Wood, 4 }, { MaterialType.Herbs, 6 }, { MaterialType.Crystal, 2 } }, 400, 6, "Life-giving"),
        new("Iron Crossbow", WeaponType.Crossbow, new() { { MaterialType.Iron, 5 }, { MaterialType.Wood, 3 }, { MaterialType.Leather, 2 } }, 280, 4, "Reliable ranged"),
        new("Bone Axe", WeaponType.Axe, new() { { MaterialType.Bone, 5 }, { MaterialType.Leather, 2 } }, 240, 4, "Primitive power"),
        new("Silver Dagger", WeaponType.Dagger, new() { { MaterialType.Silver, 3 }, { MaterialType.Leather, 1 } }, 220, 3, "Noble's weapon"),
        
        new("Master's Katana", WeaponType.Katana, new() { { MaterialType.Iron, 8 }, { MaterialType.Crystal, 3 }, { MaterialType.Gem, 2 } }, 750, 10, "Perfection itself"),
        new("Chaos Staff", WeaponType.Staff, new() { { MaterialType.Crystal, 5 }, { MaterialType.Gem, 4 }, { MaterialType.Bone, 3 } }, 850, 10, "Unpredictable power"),
        new("Worldbreaker", WeaponType.Warhammer, new() { { MaterialType.Iron, 12 }, { MaterialType.Gold, 5 }, { MaterialType.Crystal, 4 } }, 1000, 10, "Shatters reality"),
        new("Eternal Blade", WeaponType.Sword, new() { { MaterialType.Silver, 6 }, { MaterialType.Gold, 4 }, { MaterialType.Gem, 4 } }, 900, 10, "Never dulls"),
        new("Godslayer", WeaponType.Sword, new() { { MaterialType.Crystal, 6 }, { MaterialType.Gem, 5 }, { MaterialType.Bone, 4 } }, 1200, 10, "Legendary weapon"),
        
        // New recipes with new materials
        new("Coal Sword", WeaponType.Sword, new() { { MaterialType.Coal, 5 }, { MaterialType.Iron, 2 } }, 150, 2, "Dark blade"),
        new("Obsidian Dagger", WeaponType.Dagger, new() { { MaterialType.Obsidian, 3 }, { MaterialType.Leather, 1 } }, 280, 5, "Shadow weapon"),
        new("Mithril Rapier", WeaponType.Rapier, new() { { MaterialType.Mithril, 4 }, { MaterialType.Silver, 2 } }, 450, 7, "Lightweight precision"),
        new("Adamantite Hammer", WeaponType.Hammer, new() { { MaterialType.Adamantite, 6 }, { MaterialType.Wood, 3 } }, 600, 8, "Unbreakable"),
        new("Dragonbone Spear", WeaponType.Spear, new() { { MaterialType.DragonScale, 5 }, { MaterialType.Bone, 3 }, { MaterialType.Iron, 2 } }, 800, 9, "Dragon's might"),
        new("Phoenix Bow", WeaponType.Bow, new() { { MaterialType.PhoenixFeather, 4 }, { MaterialType.Wood, 5 }, { MaterialType.Crystal, 2 } }, 900, 9, "Burns enemies"),
        new("Void Blade", WeaponType.Sword, new() { { MaterialType.VoidEssence, 6 }, { MaterialType.Obsidian, 3 }, { MaterialType.Gem, 2 } }, 1100, 10, "Absorbs light"),
        new("Ender Staff", WeaponType.Staff, new() { { MaterialType.EnderPearl, 5 }, { MaterialType.Crystal, 4 }, { MaterialType.VoidEssence, 2 } }, 1000, 10, "Teleports attacks"),
        new("Netherite Axe", WeaponType.Axe, new() { { MaterialType.Netherite, 7 }, { MaterialType.Iron, 3 }, { MaterialType.Coal, 5 } }, 950, 10, "Hellfire weapon"),
        new("Prismarine Glaive", WeaponType.Glaive, new() { { MaterialType.Prismarine, 6 }, { MaterialType.Mithril, 3 }, { MaterialType.Crystal, 2 } }, 850, 9, "Ocean's fury"),
        new("Dragon Scale Armor", WeaponType.Sword, new() { { MaterialType.DragonScale, 8 }, { MaterialType.Leather, 5 }, { MaterialType.Gold, 3 } }, 1200, 10, "Protective gear"),
        new("Mithril Katana", WeaponType.Katana, new() { { MaterialType.Mithril, 7 }, { MaterialType.Crystal, 3 }, { MaterialType.Leather, 2 } }, 650, 8, "Swift blade"),
        new("Obsidian Warhammer", WeaponType.Warhammer, new() { { MaterialType.Obsidian, 8 }, { MaterialType.Iron, 4 }, { MaterialType.Coal, 3 } }, 700, 8, "Dark crushing"),
        new("Prismarine Wand", WeaponType.Wand, new() { { MaterialType.Prismarine, 5 }, { MaterialType.Crystal, 3 }, { MaterialType.Gem, 2 } }, 750, 8, "Water magic"),
        new("Netherite Crossbow", WeaponType.Crossbow, new() { { MaterialType.Netherite, 6 }, { MaterialType.Wood, 4 }, { MaterialType.Leather, 3 } }, 900, 9, "Infernal ranged"),
        new("Adamantite Scythe", WeaponType.Scythe, new() { { MaterialType.Adamantite, 7 }, { MaterialType.Wood, 4 }, { MaterialType.Bone, 3 } }, 850, 9, "Unbreakable reaper"),
        new("Void Dagger", WeaponType.Dagger, new() { { MaterialType.VoidEssence, 4 }, { MaterialType.Obsidian, 3 }, { MaterialType.Bone, 2 } }, 950, 10, "Shadow strike"),
        new("Phoenix Staff", WeaponType.Staff, new() { { MaterialType.PhoenixFeather, 6 }, { MaterialType.Crystal, 4 }, { MaterialType.Gem, 3 } }, 1100, 10, "Eternal flame"),
        new("Ender Blade", WeaponType.Sword, new() { { MaterialType.EnderPearl, 5 }, { MaterialType.VoidEssence, 4 }, { MaterialType.Obsidian, 3 } }, 1200, 10, "Dimensional cut"),
        new("Prismarine Spear", WeaponType.Spear, new() { { MaterialType.Prismarine, 6 }, { MaterialType.Mithril, 3 } }, 700, 8, "Ocean piercer"),
        new("Coal Hammer", WeaponType.Hammer, new() { { MaterialType.Coal, 8 }, { MaterialType.Iron, 4 }, { MaterialType.Wood, 2 } }, 350, 4, "Sooty smasher"),
        new("Mithril Glaive", WeaponType.Glaive, new() { { MaterialType.Mithril, 6 }, { MaterialType.Wood, 4 }, { MaterialType.Crystal, 2 } }, 600, 7, "Light polearm"),
        new("Adamantite Mace", WeaponType.Mace, new() { { MaterialType.Adamantite, 7 }, { MaterialType.Wood, 3 }, { MaterialType.Iron, 2 } }, 650, 8, "Unbreakable"),
        new("Dragon Scale Sword", WeaponType.Sword, new() { { MaterialType.DragonScale, 6 }, { MaterialType.Mithril, 3 }, { MaterialType.Gem, 2 } }, 1000, 10, "Dragon's fury"),
        new("Netherite Katana", WeaponType.Katana, new() { { MaterialType.Netherite, 8 }, { MaterialType.Leather, 4 }, { MaterialType.Coal, 3 } }, 1100, 10, "Hell blade"),
        new("Void Staff", WeaponType.Staff, new() { { MaterialType.VoidEssence, 7 }, { MaterialType.Crystal, 5 }, { MaterialType.EnderPearl, 3 } }, 1300, 10, "Darkness itself"),
        new("Prismarine Crossbow", WeaponType.Crossbow, new() { { MaterialType.Prismarine, 6 }, { MaterialType.Wood, 5 }, { MaterialType.Crystal, 2 } }, 800, 8, "Water bolts"),
        new("Phoenix Rapier", WeaponType.Rapier, new() { { MaterialType.PhoenixFeather, 5 }, { MaterialType.Mithril, 3 }, { MaterialType.Gem, 2 } }, 950, 9, "Burning precision"),
        new("Ender Scythe", WeaponType.Scythe, new() { { MaterialType.EnderPearl, 6 }, { MaterialType.VoidEssence, 4 }, { MaterialType.Bone, 3 } }, 1200, 10, "Dimensional reaper")
    };
    
    public static readonly List<ArmorRecipe> ArmorRecipes = new()
    {
        // Basic armor
        new("Leather Helmet", ArmorType.Helmet, ArmorSlot.Helmet, new() { { MaterialType.Leather, 3 } }, 50, 1, "Basic head protection"),
        new("Leather Chestplate", ArmorType.Chestplate, ArmorSlot.Chest, new() { { MaterialType.Leather, 5 } }, 80, 1, "Basic torso protection"),
        new("Leather Leggings", ArmorType.Leggings, ArmorSlot.Legs, new() { { MaterialType.Leather, 4 } }, 70, 1, "Basic leg protection"),
        new("Leather Boots", ArmorType.Boots, ArmorSlot.Feet, new() { { MaterialType.Leather, 2 } }, 40, 1, "Basic foot protection"),
        new("Leather Gloves", ArmorType.Gloves, ArmorSlot.Hands, new() { { MaterialType.Leather, 2 } }, 35, 1, "Basic hand protection"),
        
        // Iron armor
        new("Iron Helmet", ArmorType.Helmet, ArmorSlot.Helmet, new() { { MaterialType.Iron, 3 }, { MaterialType.Leather, 1 } }, 120, 2, "Sturdy head protection"),
        new("Iron Chestplate", ArmorType.Chestplate, ArmorSlot.Chest, new() { { MaterialType.Iron, 5 }, { MaterialType.Leather, 2 } }, 200, 2, "Sturdy torso protection"),
        new("Iron Leggings", ArmorType.Leggings, ArmorSlot.Legs, new() { { MaterialType.Iron, 4 }, { MaterialType.Leather, 2 } }, 180, 2, "Sturdy leg protection"),
        new("Iron Boots", ArmorType.Boots, ArmorSlot.Feet, new() { { MaterialType.Iron, 2 }, { MaterialType.Leather, 1 } }, 100, 2, "Sturdy foot protection"),
        new("Iron Gloves", ArmorType.Gloves, ArmorSlot.Hands, new() { { MaterialType.Iron, 2 }, { MaterialType.Leather, 1 } }, 90, 2, "Sturdy hand protection"),
        new("Iron Shield", ArmorType.Shield, ArmorSlot.Shield, new() { { MaterialType.Iron, 4 }, { MaterialType.Wood, 2 } }, 150, 2, "Defensive shield"),
        
        // Advanced armor
        new("Steel Helmet", ArmorType.Helmet, ArmorSlot.Helmet, new() { { MaterialType.Iron, 5 }, { MaterialType.Crystal, 1 } }, 250, 4, "Enhanced protection"),
        new("Steel Chestplate", ArmorType.Chestplate, ArmorSlot.Chest, new() { { MaterialType.Iron, 8 }, { MaterialType.Crystal, 2 } }, 400, 4, "Enhanced torso protection"),
        new("Steel Leggings", ArmorType.Leggings, ArmorSlot.Legs, new() { { MaterialType.Iron, 6 }, { MaterialType.Crystal, 1 } }, 350, 4, "Enhanced leg protection"),
        new("Steel Boots", ArmorType.Boots, ArmorSlot.Feet, new() { { MaterialType.Iron, 3 }, { MaterialType.Crystal, 1 } }, 200, 4, "Enhanced foot protection"),
        new("Steel Shield", ArmorType.Shield, ArmorSlot.Shield, new() { { MaterialType.Iron, 6 }, { MaterialType.Crystal, 2 } }, 300, 4, "Enhanced shield"),
        
        // Mithril armor
        new("Mithril Helmet", ArmorType.Helmet, ArmorSlot.Helmet, new() { { MaterialType.Mithril, 4 }, { MaterialType.Leather, 2 } }, 500, 6, "Lightweight protection"),
        new("Mithril Chestplate", ArmorType.Chestplate, ArmorSlot.Chest, new() { { MaterialType.Mithril, 7 }, { MaterialType.Leather, 3 } }, 800, 6, "Lightweight torso protection"),
        new("Mithril Leggings", ArmorType.Leggings, ArmorSlot.Legs, new() { { MaterialType.Mithril, 5 }, { MaterialType.Leather, 2 } }, 700, 6, "Lightweight leg protection"),
        new("Mithril Boots", ArmorType.Boots, ArmorSlot.Feet, new() { { MaterialType.Mithril, 3 }, { MaterialType.Leather, 1 } }, 400, 6, "Lightweight foot protection"),
        
        // Dragon Scale armor
        new("Dragon Scale Helmet", ArmorType.Helmet, ArmorSlot.Helmet, new() { { MaterialType.DragonScale, 5 }, { MaterialType.Leather, 3 } }, 1000, 8, "Dragon protection"),
        new("Dragon Scale Chestplate", ArmorType.Chestplate, ArmorSlot.Chest, new() { { MaterialType.DragonScale, 8 }, { MaterialType.Leather, 5 } }, 1500, 8, "Dragon torso protection"),
        new("Dragon Scale Leggings", ArmorType.Leggings, ArmorSlot.Legs, new() { { MaterialType.DragonScale, 6 }, { MaterialType.Leather, 4 } }, 1300, 8, "Dragon leg protection"),
        new("Dragon Scale Boots", ArmorType.Boots, ArmorSlot.Feet, new() { { MaterialType.DragonScale, 4 }, { MaterialType.Leather, 2 } }, 800, 8, "Dragon foot protection"),
        
        // Legendary armor
        new("Void Helmet", ArmorType.Helmet, ArmorSlot.Helmet, new() { { MaterialType.VoidEssence, 6 }, { MaterialType.Obsidian, 3 } }, 2000, 10, "Void protection"),
        new("Void Chestplate", ArmorType.Chestplate, ArmorSlot.Chest, new() { { MaterialType.VoidEssence, 10 }, { MaterialType.Obsidian, 5 } }, 3000, 10, "Void torso protection"),
        new("Void Leggings", ArmorType.Leggings, ArmorSlot.Legs, new() { { MaterialType.VoidEssence, 8 }, { MaterialType.Obsidian, 4 } }, 2500, 10, "Void leg protection"),
        new("Void Shield", ArmorType.Shield, ArmorSlot.Shield, new() { { MaterialType.VoidEssence, 7 }, { MaterialType.Obsidian, 4 } }, 2200, 10, "Void shield")
    };
}

