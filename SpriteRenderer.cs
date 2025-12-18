using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

public class SpriteRenderer
{
    private readonly Dictionary<string, Bitmap> _sprites = new();
    private readonly int _tileSize;

    public SpriteRenderer(int tileSize)
    {
        _tileSize = tileSize;
        CreateSprites();
    }

    private void CreateSprites()
    {
        // Create pixel art sprites programmatically
        _sprites["grass"] = CreateGrassSprite();
        _sprites["wood"] = CreateWoodSprite();
        _sprites["ore"] = CreateOreSprite();
        _sprites["herbs"] = CreateHerbsSprite();
        _sprites["stone"] = CreateStoneSprite();
        _sprites["crystal"] = CreateCrystalSprite();
        _sprites["player"] = CreatePlayerSprite();
        _sprites["npc"] = CreateNpcSprite();
        _sprites["forge"] = CreateForgeSprite();
        _sprites["shop"] = CreateShopSprite();
        _sprites["quest_board"] = CreateQuestBoardSprite();
        _sprites["water"] = CreateWaterSprite();
        _sprites["tree"] = CreateTreeSprite();
        _sprites["mountain"] = CreateMountainSprite();
        _sprites["field"] = CreateFieldSprite();
        _sprites["desert"] = CreateDesertSprite();
        _sprites["swamp"] = CreateSwampSprite();
        _sprites["forest"] = CreateForestSprite();
        _sprites["snow"] = CreateSnowSprite();
        _sprites["lava"] = CreateLavaSprite();
        
        // Structure sprites
        _sprites["furnace"] = CreateFurnaceSprite();
        _sprites["furnace_advanced"] = CreateAdvancedFurnaceSprite();
        _sprites["workbench"] = CreateWorkbenchSprite();
        _sprites["chest"] = CreateChestSprite();
        
        // Monster sprites
        _sprites["monster_goblin"] = CreateMonsterSprite(Color.FromArgb(0, 128, 0));
        _sprites["monster_orc"] = CreateMonsterSprite(Color.FromArgb(34, 139, 34));
        _sprites["monster_skeleton"] = CreateMonsterSprite(Color.FromArgb(245, 245, 220));
        _sprites["monster_wolf"] = CreateMonsterSprite(Color.FromArgb(105, 105, 105));
        _sprites["monster_spider"] = CreateMonsterSprite(Color.FromArgb(139, 0, 0));
        _sprites["monster_troll"] = CreateMonsterSprite(Color.FromArgb(0, 100, 0));
        _sprites["monster_dragon"] = CreateMonsterSprite(Color.FromArgb(255, 69, 0));
        _sprites["monster_demon"] = CreateMonsterSprite(Color.FromArgb(75, 0, 130));
        _sprites["monster_robber"] = CreateMonsterSprite(Color.FromArgb(139, 69, 19));
        _sprites["monster_ogre"] = CreateMonsterSprite(Color.FromArgb(0, 80, 0));
        _sprites["monster_bandit"] = CreateMonsterSprite(Color.FromArgb(128, 0, 0));
        
        // Animal sprites - realistic
        _sprites["animal_deer"] = CreateDeerSprite();
        _sprites["animal_bear"] = CreateBearSprite();
        _sprites["animal_boar"] = CreateBoarSprite();
        _sprites["animal_rabbit"] = CreateRabbitSprite();
        _sprites["animal_fox"] = CreateFoxSprite();
        
        // Weapon sprites
        _sprites["sword"] = CreateSwordSprite();
        _sprites["bow"] = CreateBowSprite();
        _sprites["staff"] = CreateStaffSprite();
        _sprites["hammer"] = CreateHammerSprite();
        _sprites["dagger"] = CreateDaggerSprite();
        _sprites["axe"] = CreateAxeSprite();
        _sprites["spear"] = CreateSpearSprite();
        _sprites["wand"] = CreateWandSprite();
    }

    public Bitmap GetSprite(string name, GameWorld? world = null)
    {
        if (name == "player" && world != null)
        {
            return CreatePlayerSprite(world);
        }
        return _sprites.GetValueOrDefault(name, _sprites["grass"]);
    }

    private Bitmap CreateGrassSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(34, 139, 34));
        for (int i = 0; i < _tileSize; i += 3)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(50, 205, 50)), i % 4, i % 4, 2, 2);
        }
        return bmp;
    }

    private Bitmap CreateWoodSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(101, 67, 33));
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 90, 43)), 2, 2, _tileSize - 4, _tileSize - 4);
        g.DrawLine(new Pen(Color.FromArgb(60, 40, 20)), _tileSize / 2, 0, _tileSize / 2, _tileSize);
        return bmp;
    }

    private Bitmap CreateOreSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(64, 64, 64));
        var rnd = new Random(42);
        for (int i = 0; i < 8; i++)
        {
            var x = rnd.Next(_tileSize);
            var y = rnd.Next(_tileSize);
            g.FillEllipse(new SolidBrush(Color.FromArgb(192, 192, 192)), x, y, 3, 3);
        }
        return bmp;
    }

    private Bitmap CreateHerbsSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(34, 139, 34));
        g.FillEllipse(new SolidBrush(Color.FromArgb(50, 205, 50)), 4, 4, 6, 6);
        g.FillEllipse(new SolidBrush(Color.FromArgb(144, 238, 144)), 10, 8, 4, 4);
        g.FillEllipse(new SolidBrush(Color.FromArgb(50, 205, 50)), 14, 6, 5, 5);
        return bmp;
    }

    private Bitmap CreateStoneSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(105, 105, 105));
        g.FillEllipse(new SolidBrush(Color.FromArgb(128, 128, 128)), 2, 2, _tileSize - 4, _tileSize - 4);
        g.DrawLine(new Pen(Color.FromArgb(80, 80, 80)), 4, 4, _tileSize - 4, _tileSize - 4);
        return bmp;
    }

    private Bitmap CreateCrystalSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(75, 0, 130));
        var points = new Point[] { new(8, 2), new(12, 6), new(10, 12), new(6, 12), new(4, 6) };
        g.FillPolygon(new SolidBrush(Color.FromArgb(138, 43, 226)), points);
        g.DrawPolygon(new Pen(Color.FromArgb(186, 85, 211)), points);
        return bmp;
    }

    private Bitmap CreatePlayerSprite(GameWorld? world = null)
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        
        // Much bigger character - takes up most of tile
        var bodyY = 8;
        var bodyHeight = 28;
        
        // Body (torso)
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 191, 255)), 10, bodyY + 8, 20, 24);
        
        // Head
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 220, 177)), 12, 2, 16, 16);
        // Eyes
        g.FillEllipse(Brushes.Black, 15, 7, 3, 3);
        g.FillEllipse(Brushes.Black, 22, 7, 3, 3);
        // Hair
        g.FillEllipse(new SolidBrush(Color.FromArgb(101, 67, 33)), 12, 0, 16, 8);
        
        // Arms
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 150, 200)), 4, bodyY + 10, 8, 18);
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 150, 200)), 28, bodyY + 10, 8, 18);
        
        // Legs
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 100, 150)), 12, bodyY + 28, 7, 10);
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 100, 150)), 21, bodyY + 28, 7, 10);
        
        // Draw equipped armor if available
        if (world?.Player != null)
        {
            DrawEquippedArmor(g, world.Player);
        }
        
        return bmp;
    }
    
    private void DrawEquippedArmor(Graphics g, Player player)
    {
        // Helmet
        if (player.EquippedArmor.ContainsKey(ArmorSlot.Helmet) && player.EquippedArmor[ArmorSlot.Helmet] != null)
        {
            var armor = player.EquippedArmor[ArmorSlot.Helmet];
            var color = GetArmorColor(armor);
            g.FillEllipse(new SolidBrush(color), 12, 0, 16, 12);
            g.DrawEllipse(new Pen(Color.FromArgb(color.R / 2, color.G / 2, color.B / 2), 2), 12, 0, 16, 12);
        }
        
        // Chestplate
        if (player.EquippedArmor.ContainsKey(ArmorSlot.Chest) && player.EquippedArmor[ArmorSlot.Chest] != null)
        {
            var armor = player.EquippedArmor[ArmorSlot.Chest];
            var color = GetArmorColor(armor);
            g.FillEllipse(new SolidBrush(color), 10, 16, 20, 20);
        }
        
        // Leggings
        if (player.EquippedArmor.ContainsKey(ArmorSlot.Legs) && player.EquippedArmor[ArmorSlot.Legs] != null)
        {
            var armor = player.EquippedArmor[ArmorSlot.Legs];
            var color = GetArmorColor(armor);
            g.FillEllipse(new SolidBrush(color), 12, 36, 7, 10);
            g.FillEllipse(new SolidBrush(color), 21, 36, 7, 10);
        }
        
        // Boots
        if (player.EquippedArmor.ContainsKey(ArmorSlot.Feet) && player.EquippedArmor[ArmorSlot.Feet] != null)
        {
            var armor = player.EquippedArmor[ArmorSlot.Feet];
            var color = GetArmorColor(armor);
            g.FillEllipse(new SolidBrush(color), 12, 44, 7, 4);
            g.FillEllipse(new SolidBrush(color), 21, 44, 7, 4);
        }
        
        // Shield
        if (player.EquippedArmor.ContainsKey(ArmorSlot.Shield) && player.EquippedArmor[ArmorSlot.Shield] != null)
        {
            var armor = player.EquippedArmor[ArmorSlot.Shield];
            var color = GetArmorColor(armor);
            g.FillEllipse(new SolidBrush(color), 2, 20, 8, 12);
        }
        
        // Weapon
        if (player.EquippedWeapon != null)
        {
            DrawWeapon(g, player.EquippedWeapon.Type, 20, 18);
        }
    }
    
    private Color GetArmorColor(CraftedArmor armor)
    {
        // Return color based on armor materials
        if (armor.MaterialsUsed.ContainsKey(MaterialType.Leather))
            return Color.FromArgb(139, 90, 43);
        if (armor.MaterialsUsed.ContainsKey(MaterialType.Iron))
            return Color.FromArgb(169, 169, 169);
        if (armor.MaterialsUsed.ContainsKey(MaterialType.Mithril))
            return Color.FromArgb(176, 196, 222);
        if (armor.MaterialsUsed.ContainsKey(MaterialType.DragonScale))
            return Color.FromArgb(255, 140, 0);
        if (armor.MaterialsUsed.ContainsKey(MaterialType.VoidEssence))
            return Color.FromArgb(25, 25, 112);
        return Color.FromArgb(192, 192, 192);
    }
    
    private void DrawWeapon(Graphics g, WeaponType weaponType, int x, int y)
    {
        // Draw weapon in hand
        switch (weaponType)
        {
            case WeaponType.Sword:
                g.FillRectangle(new SolidBrush(Color.FromArgb(192, 192, 192)), x, y, 2, 10);
                g.FillPolygon(new SolidBrush(Color.FromArgb(184, 134, 11)), new Point[] { new(x - 2, y + 10), new(x + 1, y + 12), new(x + 4, y + 10) });
                break;
            case WeaponType.Bow:
                var bowPoints = new Point[] { new(x - 3, y + 5), new(x, y), new(x + 3, y + 5), new(x, y + 10) };
                g.DrawCurve(new Pen(Color.FromArgb(139, 69, 19), 2), bowPoints);
                break;
            // Add more weapon types as needed
        }
    }

    private Bitmap CreateNpcSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Bigger body
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 215, 0)), 8, 12, 16, 20);
        // Bigger head
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 220, 177)), 10, 4, 12, 12);
        // Eyes
        g.FillEllipse(Brushes.Black, 12, 8, 2, 2);
        g.FillEllipse(Brushes.Black, 18, 8, 2, 2);
        // Arms
        g.FillEllipse(new SolidBrush(Color.FromArgb(200, 180, 0)), 4, 14, 6, 12);
        g.FillEllipse(new SolidBrush(Color.FromArgb(200, 180, 0)), 22, 14, 6, 12);
        // Legs
        g.FillEllipse(new SolidBrush(Color.FromArgb(150, 150, 0)), 10, 28, 6, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(150, 150, 0)), 16, 28, 6, 8);
        return bmp;
    }

    private Bitmap CreateForgeSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(64, 64, 64)), 4, 6, 12, 10);
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 69, 0)), 8, 8, 4, 4);
        g.DrawLine(new Pen(Color.FromArgb(255, 140, 0)), 10, 4, 10, 8);
        return bmp;
    }

    private Bitmap CreateShopSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 3, 8, 14, 8);
        g.FillRectangle(new SolidBrush(Color.FromArgb(160, 82, 45)), 5, 4, 10, 6);
        g.DrawLine(new Pen(Color.FromArgb(101, 67, 33)), 10, 4, 10, 10);
        return bmp;
    }

    private Bitmap CreateQuestBoardSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 90, 43)), 5, 2, 10, 14);
        g.DrawRectangle(new Pen(Color.FromArgb(101, 67, 33)), 5, 2, 10, 14);
        g.FillEllipse(Brushes.Black, 8, 4, 4, 4);
        return bmp;
    }

    private Bitmap CreateWaterSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(0, 119, 190));
        for (int i = 0; i < _tileSize; i += 4)
        {
            g.DrawLine(new Pen(Color.FromArgb(30, 144, 255)), 0, i, _tileSize, i);
        }
        return bmp;
    }

    private Bitmap CreateTreeSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Trunk
        g.FillRectangle(new SolidBrush(Color.FromArgb(101, 67, 33)), 8, 10, 4, 6);
        // Leaves
        g.FillEllipse(new SolidBrush(Color.FromArgb(34, 139, 34)), 4, 4, 12, 10);
        return bmp;
    }

    private Bitmap CreateMountainSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        var points = new Point[] { new(0, _tileSize), new(_tileSize / 2, 4), new(_tileSize, _tileSize) };
        g.FillPolygon(new SolidBrush(Color.FromArgb(105, 105, 105)), points);
        g.FillPolygon(new SolidBrush(Color.FromArgb(169, 169, 169)), new Point[] { new(2, _tileSize), new(_tileSize / 2, 6), new(_tileSize - 2, _tileSize) });
        return bmp;
    }

    private Bitmap CreateSwordSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Blade
        g.FillRectangle(new SolidBrush(Color.FromArgb(192, 192, 192)), 9, 2, 2, 12);
        // Hilt
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 8, 14, 4, 2);
        // Guard
        g.FillRectangle(new SolidBrush(Color.FromArgb(184, 134, 11)), 7, 12, 6, 2);
        return bmp;
    }

    private Bitmap CreateBowSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        var points = new Point[] { new(4, 8), new(10, 4), new(16, 8), new(10, 12) };
        g.DrawCurve(new Pen(Color.FromArgb(139, 69, 19), 2), points);
        g.DrawLine(new Pen(Color.FromArgb(139, 69, 19)), 10, 4, 10, 12);
        return bmp;
    }

    private Bitmap CreateStaffSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 9, 2, 2, 14);
        g.FillEllipse(new SolidBrush(Color.FromArgb(138, 43, 226)), 7, 2, 6, 6);
        return bmp;
    }

    private Bitmap CreateHammerSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Handle
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 9, 6, 2, 10);
        // Head
        g.FillRectangle(new SolidBrush(Color.FromArgb(64, 64, 64)), 6, 2, 8, 4);
        return bmp;
    }

    private Bitmap CreateDaggerSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Blade
        g.FillPolygon(new SolidBrush(Color.FromArgb(192, 192, 192)), new Point[] { new(10, 2), new(12, 10), new(8, 10) });
        // Hilt
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 9, 10, 2, 6);
        return bmp;
    }

    private Bitmap CreateAxeSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Handle
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 9, 4, 2, 12);
        // Blade
        g.FillPolygon(new SolidBrush(Color.FromArgb(192, 192, 192)), new Point[] { new(11, 4), new(16, 6), new(11, 10) });
        return bmp;
    }

    private Bitmap CreateSpearSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(192, 192, 192)), 9, 2, 2, 14);
        g.FillPolygon(new SolidBrush(Color.FromArgb(184, 134, 11)), new Point[] { new(8, 14), new(10, 16), new(12, 14) });
        return bmp;
    }

    private Bitmap CreateWandSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 9, 6, 2, 10);
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 20, 147)), 7, 2, 6, 6);
        return bmp;
    }

    private Bitmap CreateFurnaceSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(64, 64, 64)), 4, 8, 12, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 100, 0)), 8, 10, 4, 4);
        g.DrawLine(new Pen(Color.FromArgb(255, 140, 0)), 10, 6, 10, 10);
        return bmp;
    }
    
    private Bitmap CreateAdvancedFurnaceSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(80, 80, 80)), 3, 7, 14, 10);
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 69, 0)), 7, 9, 6, 6);
        g.DrawLine(new Pen(Color.FromArgb(255, 215, 0)), 10, 4, 10, 9);
        g.DrawLine(new Pen(Color.FromArgb(138, 43, 226)), 8, 5, 12, 5);
        return bmp;
    }
    
    private Bitmap CreateWorkbenchSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 2, 10, 16, 6);
        g.FillRectangle(new SolidBrush(Color.FromArgb(101, 67, 33)), 4, 8, 12, 2);
        g.DrawLine(new Pen(Color.FromArgb(60, 40, 20)), 8, 8, 8, 16);
        g.DrawLine(new Pen(Color.FromArgb(60, 40, 20)), 12, 8, 12, 16);
        return bmp;
    }
    
    private Bitmap CreateChestSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.FillRectangle(new SolidBrush(Color.FromArgb(139, 69, 19)), 4, 10, 12, 8);
        g.FillRectangle(new SolidBrush(Color.FromArgb(184, 134, 11)), 4, 8, 12, 2);
        g.DrawRectangle(new Pen(Color.FromArgb(101, 67, 33)), 4, 10, 12, 8);
        g.DrawLine(new Pen(Color.FromArgb(101, 67, 33)), 10, 8, 10, 18);
        return bmp;
    }
    
    private Bitmap CreateMonsterSprite(Color color)
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Bigger body
        g.FillEllipse(new SolidBrush(color), 8, 12, 16, 20);
        // Bigger head
        g.FillEllipse(new SolidBrush(Color.FromArgb(Math.Min(255, color.R + 30), Math.Min(255, color.G + 30), Math.Min(255, color.B + 30))), 10, 4, 12, 12);
        // Eyes
        g.FillEllipse(Brushes.Red, 12, 8, 3, 3);
        g.FillEllipse(Brushes.Red, 17, 8, 3, 3);
        // Arms
        g.FillEllipse(new SolidBrush(color), 4, 14, 6, 12);
        g.FillEllipse(new SolidBrush(color), 22, 14, 6, 12);
        // Legs
        g.FillEllipse(new SolidBrush(color), 10, 28, 6, 8);
        g.FillEllipse(new SolidBrush(color), 16, 28, 6, 8);
        // Claws/teeth
        g.FillPolygon(Brushes.White, new Point[] { new(12, 14), new(13, 16), new(11, 16) });
        g.FillPolygon(Brushes.White, new Point[] { new(19, 14), new(20, 16), new(18, 16) });
        return bmp;
    }
    
    private Bitmap CreateAnimalSprite(Color color, bool isSmall)
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        if (isSmall)
        {
            // Smaller animals like deer, rabbit, fox
            g.FillEllipse(new SolidBrush(color), 10, 14, 12, 16);
            g.FillEllipse(new SolidBrush(Color.FromArgb(Math.Min(255, color.R + 20), Math.Min(255, color.G + 20), Math.Min(255, color.B + 20))), 12, 8, 8, 8);
            g.FillEllipse(Brushes.Black, 13, 10, 2, 2);
            g.FillEllipse(Brushes.Black, 17, 10, 2, 2);
        }
        else
        {
            // Larger animals like bear, boar
            g.FillEllipse(new SolidBrush(color), 8, 12, 16, 20);
            g.FillEllipse(new SolidBrush(Color.FromArgb(Math.Min(255, color.R + 20), Math.Min(255, color.G + 20), Math.Min(255, color.B + 20))), 10, 4, 12, 12);
            g.FillEllipse(Brushes.Black, 12, 8, 3, 3);
            g.FillEllipse(Brushes.Black, 17, 8, 3, 3);
        }
        return bmp;
    }
    
    private Bitmap CreateDeerSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Body - tan/brown
        g.FillEllipse(new SolidBrush(Color.FromArgb(205, 133, 63)), 10, 16, 14, 18);
        // Head
        g.FillEllipse(new SolidBrush(Color.FromArgb(222, 184, 135)), 12, 8, 10, 10);
        // Antlers
        g.DrawLine(new Pen(Color.FromArgb(139, 90, 43), 2), 15, 8, 12, 2);
        g.DrawLine(new Pen(Color.FromArgb(139, 90, 43), 2), 19, 8, 22, 2);
        // Eyes
        g.FillEllipse(Brushes.Black, 14, 11, 2, 2);
        g.FillEllipse(Brushes.Black, 18, 11, 2, 2);
        // Legs
        g.FillEllipse(new SolidBrush(Color.FromArgb(160, 82, 45)), 12, 30, 3, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(160, 82, 45)), 19, 30, 3, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(160, 82, 45)), 14, 32, 3, 6);
        g.FillEllipse(new SolidBrush(Color.FromArgb(160, 82, 45)), 21, 32, 3, 6);
        return bmp;
    }
    
    private Bitmap CreateBearSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Large body - dark brown
        g.FillEllipse(new SolidBrush(Color.FromArgb(101, 67, 33)), 8, 12, 20, 24);
        // Head
        g.FillEllipse(new SolidBrush(Color.FromArgb(139, 90, 43)), 10, 4, 16, 14);
        // Ears
        g.FillEllipse(new SolidBrush(Color.FromArgb(80, 50, 30)), 11, 5, 4, 4);
        g.FillEllipse(new SolidBrush(Color.FromArgb(80, 50, 30)), 21, 5, 4, 4);
        // Snout
        g.FillEllipse(new SolidBrush(Color.FromArgb(160, 82, 45)), 13, 12, 10, 6);
        // Eyes
        g.FillEllipse(Brushes.Black, 13, 9, 3, 3);
        g.FillEllipse(Brushes.Black, 20, 9, 3, 3);
        // Legs
        g.FillEllipse(new SolidBrush(Color.FromArgb(80, 50, 30)), 10, 32, 5, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(80, 50, 30)), 21, 32, 5, 8);
        return bmp;
    }
    
    private Bitmap CreateBoarSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Body - gray/brown
        g.FillEllipse(new SolidBrush(Color.FromArgb(128, 128, 128)), 8, 14, 18, 20);
        // Head
        g.FillEllipse(new SolidBrush(Color.FromArgb(105, 105, 105)), 10, 6, 14, 12);
        // Snout
        g.FillEllipse(new SolidBrush(Color.FromArgb(80, 80, 80)), 6, 10, 8, 6);
        // Tusks
        g.FillPolygon(Brushes.White, new Point[] { new(6, 12), new(4, 14), new(6, 14) });
        g.FillPolygon(Brushes.White, new Point[] { new(6, 14), new(4, 16), new(6, 16) });
        // Eyes
        g.FillEllipse(Brushes.Black, 12, 10, 2, 2);
        g.FillEllipse(Brushes.Black, 18, 10, 2, 2);
        // Legs
        g.FillEllipse(new SolidBrush(Color.FromArgb(80, 80, 80)), 10, 30, 4, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(80, 80, 80)), 22, 30, 4, 8);
        return bmp;
    }
    
    private Bitmap CreateRabbitSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Small body - white/gray
        g.FillEllipse(new SolidBrush(Color.FromArgb(245, 245, 245)), 14, 18, 10, 12);
        // Head
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 250, 250)), 15, 12, 8, 8);
        // Long ears
        g.FillEllipse(new SolidBrush(Color.FromArgb(220, 220, 220)), 14, 8, 3, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(220, 220, 220)), 19, 8, 3, 8);
        // Eyes
        g.FillEllipse(Brushes.Black, 16, 15, 2, 2);
        g.FillEllipse(Brushes.Black, 20, 15, 2, 2);
        // Legs
        g.FillEllipse(new SolidBrush(Color.FromArgb(220, 220, 220)), 15, 28, 2, 4);
        g.FillEllipse(new SolidBrush(Color.FromArgb(220, 220, 220)), 21, 28, 2, 4);
        return bmp;
    }
    
    private Bitmap CreateFoxSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        // Body - orange/red
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 140, 0)), 10, 16, 14, 16);
        // Head
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 165, 0)), 12, 8, 10, 10);
        // Pointed ears
        g.FillPolygon(new SolidBrush(Color.FromArgb(255, 69, 0)), new Point[] { new(13, 8), new(15, 4), new(17, 8) });
        g.FillPolygon(new SolidBrush(Color.FromArgb(255, 69, 0)), new Point[] { new(17, 8), new(19, 4), new(21, 8) });
        // White chest
        g.FillEllipse(Brushes.White, 12, 18, 6, 8);
        // Snout
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 200, 150)), 10, 12, 4, 4);
        // Eyes
        g.FillEllipse(Brushes.Black, 14, 11, 2, 2);
        g.FillEllipse(Brushes.Black, 18, 11, 2, 2);
        // Tail - bushy
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 69, 0)), 22, 20, 8, 10);
        // Legs
        g.FillEllipse(new SolidBrush(Color.FromArgb(200, 100, 0)), 12, 28, 3, 6);
        g.FillEllipse(new SolidBrush(Color.FromArgb(200, 100, 0)), 19, 28, 3, 6);
        return bmp;
    }
    
    private Bitmap CreateFieldSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(154, 205, 50));
        for (int i = 0; i < _tileSize; i += 4)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(144, 238, 144)), i % 6, i % 6, 2, 2);
        }
        return bmp;
    }
    
    private Bitmap CreateDesertSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(238, 203, 173));
        for (int i = 0; i < _tileSize; i += 3)
        {
            g.FillEllipse(new SolidBrush(Color.FromArgb(222, 184, 135)), i % 8, i % 8, 3, 3);
        }
        return bmp;
    }
    
    private Bitmap CreateSwampSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(34, 139, 34));
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 100, 0)), 4, 4, 8, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 128, 128)), 12, 12, 6, 6);
        return bmp;
    }
    
    private Bitmap CreateForestSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(34, 139, 34));
        // Multiple trees
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 100, 0)), 4, 4, 8, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 100, 0)), 16, 8, 6, 6);
        g.FillEllipse(new SolidBrush(Color.FromArgb(0, 100, 0)), 8, 16, 7, 7);
        return bmp;
    }
    
    private Bitmap CreateSnowSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(255, 250, 250));
        for (int i = 0; i < _tileSize; i += 2)
        {
            g.FillEllipse(Brushes.White, i % 6, i % 6, 2, 2);
        }
        return bmp;
    }
    
    private Bitmap CreateLavaSprite()
    {
        var bmp = new Bitmap(_tileSize, _tileSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(139, 0, 0));
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 69, 0)), 4, 4, 8, 8);
        g.FillEllipse(new SolidBrush(Color.FromArgb(255, 140, 0)), 12, 12, 6, 6);
        return bmp;
    }
    
    public void Dispose()
    {
        foreach (var sprite in _sprites.Values)
        {
            sprite?.Dispose();
        }
        _sprites.Clear();
    }
}

