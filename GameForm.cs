using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

public class GameForm : Form
{
    private const int TileSize = 48; // Bigger tiles
    private const int MapW = 200; // Much larger map
    private const int MapH = 150;
    private const int ViewportW = 30;
    private const int ViewportH = 20;
    
    private readonly Timer _timer;
    private readonly GameWorld _world;
    private readonly SpriteRenderer _sprites;
    private readonly DialogSystem _dialogSystem;
    private readonly QuestSystem _questSystem;
    
    private Font _uiFont;
    private Font _titleFont;
    private Font _smallFont;
    
    private bool _running;
    private GameMode _mode = GameMode.Play;
    private int _menuSelection;
    private int _scrollOffset;
    private bool _fullScreen;
    private FormWindowState _previousWindowState;
    private FormBorderStyle _previousBorderStyle;
    private Rectangle _previousBounds;
    
    private Dictionary<Keys, bool> _keysPressed = new();
    private int _moveCooldown = 0;
    private bool _modMenuOpen = false;
    private int _modMenuSelection = 0;
    
    public GameForm()
    {
        DoubleBuffered = true;
        Text = "Forge & Auction RPG - Master Edition";
        WindowState = FormWindowState.Maximized;
        FormBorderStyle = FormBorderStyle.None;
        _fullScreen = true;
        
        _uiFont = new Font("Segoe UI", 12f, FontStyle.Regular);
        _titleFont = new Font("Segoe UI", 18f, FontStyle.Bold);
        _smallFont = new Font("Segoe UI", 10f, FontStyle.Regular);
        
        _sprites = new SpriteRenderer(TileSize);
        _dialogSystem = new DialogSystem();
        _questSystem = new QuestSystem();
        _world = new GameWorld(MapW, MapH);
        
        // Try to load save on startup
        if (SaveSystem.SaveExists())
        {
            SaveSystem.LoadGame(_world);
        }
        
        _timer = new Timer { Interval = 1000 / 60 };
        _timer.Tick += (_, _) => TickGame();
        _timer.Start();
        
        KeyDown += OnKeyDown;
        KeyUp += OnKeyUp;
        Resize += OnResize;
        MouseDown += OnMouseDown;
        MouseWheel += OnMouseWheel;
        
        if (_world.TutorialActive)
        {
            StartTutorial();
        }
        else
        {
            _world.Log("Welcome to Forge & Auction RPG! Gather materials, craft weapons, and build your empire!");
        }
    }
    
    private void StartTutorial()
    {
        _world.Log("=== TUTORIAL ===");
        _world.Log("Welcome! Use WASD to move, Space to run.");
        _world.Log("Press I to open inventory and see your character.");
        _world.Log("Press C at a forge to craft weapons and armor.");
        _world.Log("Press X to attack enemies, B to build structures.");
        _world.Log("Press Middle Mouse for mod menu (cheats).");
        _world.Log("Good luck!");
    }
    
    private void OnResize(object sender, EventArgs e)
    {
        Invalidate();
    }
    
    private void TickGame()
    {
        _world.Ticks++;
        if (_moveCooldown > 0) _moveCooldown--;
        
        // Update time (1 minute per tick, 60 ticks = 1 hour)
        if (_world.Ticks % 60 == 0)
        {
            _world.UpdateTime(1);
        }
        
        // Handle continuous movement
        if (_mode == GameMode.Play && _moveCooldown == 0)
        {
            var dx = 0;
            var dy = 0;
            if (_keysPressed.GetValueOrDefault(Keys.W) || _keysPressed.GetValueOrDefault(Keys.Up)) dy = -1;
            if (_keysPressed.GetValueOrDefault(Keys.S) || _keysPressed.GetValueOrDefault(Keys.Down)) dy = 1;
            if (_keysPressed.GetValueOrDefault(Keys.A) || _keysPressed.GetValueOrDefault(Keys.Left)) dx = -1;
            if (_keysPressed.GetValueOrDefault(Keys.D) || _keysPressed.GetValueOrDefault(Keys.Right)) dx = 1;
            
            if (dx != 0 || dy != 0)
            {
                var speed = _running ? 3 : 1; // Faster running
                MovePlayer(dx * speed, dy * speed);
                _moveCooldown = _running ? 2 : 8; // Different movement timing
            }
        }
        
        // Update monsters
        if (_world.IsNight && _world.Ticks % 30 == 0)
        {
            UpdateMonsters();
        }
        
        // Update animals
        if (_world.Ticks % 40 == 0)
        {
            UpdateAnimals();
        }
        
        // Check for monster collisions
        CheckMonsterCollisions();
        
        // Check for animal collisions
        CheckAnimalCollisions();
        
        // Update dropped items
        UpdateDroppedItems();
        
        // Regenerate health slowly during day
        if (!_world.IsNight && _world.Ticks % 300 == 0 && _world.PlayerHealth < _world.PlayerMaxHealth)
        {
            _world.PlayerHealth = Math.Min(_world.PlayerMaxHealth, _world.PlayerHealth + 1);
        }
        
        // Update camera
        _world.CameraX = Math.Clamp(_world.Player.X - ViewportW / 2, 0, MapW - ViewportW);
        _world.CameraY = Math.Clamp(_world.Player.Y - ViewportH / 2, 0, MapH - ViewportH);
        
        Invalidate();
    }
    
    private void UpdateMonsters()
    {
        foreach (var monster in _world.Monsters.ToList())
        {
            if (monster.MoveCooldown > 0)
            {
                monster.MoveCooldown--;
                continue;
            }
            
            // Simple AI: move towards player
            var dx = Math.Sign(_world.Player.X - monster.X);
            var dy = Math.Sign(_world.Player.Y - monster.Y);
            
            // Random movement sometimes
            if (_world.Rng.NextDouble() < 0.3)
            {
                dx = _world.Rng.Next(-1, 2);
                dy = _world.Rng.Next(-1, 2);
            }
            
            var nx = Math.Clamp(monster.X + dx, 0, MapW - 1);
            var ny = Math.Clamp(monster.Y + dy, 0, MapH - 1);
            
            // Don't move into structures
            if (_world.Map[ny, nx] == TileType.Forge || _world.Map[ny, nx] == TileType.Shop || 
                _world.Map[ny, nx] == TileType.QuestBoard || 
                _world.Structures.Any(s => s.X == nx && s.Y == ny))
            {
                continue;
            }
            
            monster.X = nx;
            monster.Y = ny;
            monster.MoveCooldown = 10 + _world.Rng.Next(10);
        }
    }
    
    private void CheckMonsterCollisions()
    {
        foreach (var monster in _world.Monsters.ToList())
        {
            if (monster.X == _world.Player.X && monster.Y == _world.Player.Y)
            {
                // Combat!
                var damage = Math.Max(1, monster.Attack - _world.Player.GetTotalDefense() / 2);
                _world.PlayerHealth -= damage;
                _world.Log($"{monster.Type} attacks for {damage} damage!");
                
                if (_world.PlayerHealth <= 0)
                {
                    _world.PlayerHealth = 0;
                    _world.Log("You have been defeated! Respawning...");
                    _world.Player.X = MapW / 2;
                    _world.Player.Y = MapH / 2;
                    _world.PlayerHealth = _world.PlayerMaxHealth;
                }
            }
        }
    }
    
    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        _keysPressed[e.KeyCode] = true;
        
        if (_modMenuOpen)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ExecuteModMenuAction(_modMenuSelection);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                _modMenuOpen = false;
            }
            else if (e.KeyCode == Keys.Up)
            {
                _modMenuSelection = Math.Max(0, _modMenuSelection - 1);
            }
            else if (e.KeyCode == Keys.Down)
            {
                _modMenuSelection = Math.Min(GetModMenuOptions().Count - 1, _modMenuSelection + 1);
            }
            Invalidate();
            return;
        }
        
        if (e.KeyCode == Keys.Escape)
        {
            if (_mode != GameMode.Play)
            {
                _mode = GameMode.Play;
                _world.CloseDialog();
            }
            else if (_fullScreen)
            {
                ToggleFullScreen();
            }
            else
            {
                Close();
            }
            return;
        }
        
        if (e.KeyCode == Keys.F11)
        {
            ToggleFullScreen();
            return;
        }
        
        if (_world.InDialog)
        {
            HandleDialogInput(e);
            return;
        }
        
        if (_mode == GameMode.Play)
        {
            HandlePlayInput(e);
        }
        else
        {
            HandleMenuInput(e);
        }
    }
    
    private void OnKeyUp(object? sender, KeyEventArgs e)
    {
        _keysPressed[e.KeyCode] = false;
    }
    
    private void OnMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Middle)
        {
            _modMenuOpen = !_modMenuOpen;
            _modMenuSelection = 0;
            Invalidate();
        }
    }
    
    private void OnMouseWheel(object? sender, MouseEventArgs e)
    {
        if (_modMenuOpen)
        {
            if (e.Delta > 0)
            {
                _modMenuSelection = Math.Max(0, _modMenuSelection - 1);
            }
            else
            {
                _modMenuSelection = Math.Min(GetModMenuOptions().Count - 1, _modMenuSelection + 1);
            }
            Invalidate();
        }
    }
    
    private List<string> GetModMenuOptions()
    {
        return new List<string>
        {
            "Add 1000 Gold",
            "Add 10000 Gold",
            "Add 100 Exp",
            "Add 1000 Exp",
            "Level Up",
            "Full Health",
            "Add All Materials (10 each)",
            "Add All Materials (100 each)",
            "Add All Rare Materials (10 each)",
            "Teleport to Center",
            "Kill All Monsters",
            "Spawn 10 Animals"
        };
    }
    
    private void ExecuteModMenuAction(int index)
    {
        var options = GetModMenuOptions();
        if (index < 0 || index >= options.Count) return;
        
        switch (index)
        {
            case 0:
                _world.Player.Gold += 1000;
                _world.Log("Added 1000 gold!");
                break;
            case 1:
                _world.Player.Gold += 10000;
                _world.Log("Added 10000 gold!");
                break;
            case 2:
                _world.AddExp(100);
                _world.Log("Added 100 exp!");
                break;
            case 3:
                _world.AddExp(1000);
                _world.Log("Added 1000 exp!");
                break;
            case 4:
                _world.PlayerExp = _world.PlayerLevel * 100;
                _world.AddExp(1);
                _world.Log("Leveled up!");
                break;
            case 5:
                _world.PlayerHealth = _world.PlayerMaxHealth;
                _world.Log("Health restored!");
                break;
            case 6:
                foreach (var mat in GameData.Materials.Keys)
                {
                    _world.Inventory.AddMaterial(mat, 10);
                }
                _world.Log("Added 10 of each material!");
                break;
            case 7:
                foreach (var mat in GameData.Materials.Keys)
                {
                    _world.Inventory.AddMaterial(mat, 100);
                }
                _world.Log("Added 100 of each material!");
                break;
            case 8:
                var rareMats = new[] { MaterialType.Crystal, MaterialType.Gem, MaterialType.Obsidian, MaterialType.Mithril, MaterialType.Adamantite, MaterialType.DragonScale, MaterialType.PhoenixFeather, MaterialType.VoidEssence, MaterialType.EnderPearl, MaterialType.Netherite, MaterialType.Prismarine };
                foreach (var mat in rareMats)
                {
                    _world.Inventory.AddMaterial(mat, 10);
                }
                _world.Log("Added 10 of each rare material!");
                break;
            case 9:
                _world.Player.X = MapW / 2;
                _world.Player.Y = MapH / 2;
                _world.Log("Teleported to center!");
                break;
            case 10:
                var count = _world.Monsters.Count;
                _world.Monsters.Clear();
                _world.Log($"Killed {count} monsters!");
                break;
            case 11:
                for (int i = 0; i < 10; i++)
                {
                    var x = _world.Rng.Next(2, MapW - 2);
                    var y = _world.Rng.Next(2, MapH - 2);
                    var animalType = (AnimalType)_world.Rng.Next(Enum.GetValues(typeof(AnimalType)).Length);
                    _world.Animals.Add(new Animal(x, y, animalType));
                }
                _world.Log("Spawned 10 animals!");
                break;
        }
    }
    
    private void ToggleFullScreen()
    {
        if (_fullScreen)
        {
            WindowState = _previousWindowState;
            FormBorderStyle = _previousBorderStyle;
            Bounds = _previousBounds;
            _fullScreen = false;
        }
        else
        {
            _previousWindowState = WindowState;
            _previousBorderStyle = FormBorderStyle;
            _previousBounds = Bounds;
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            _fullScreen = true;
        }
    }
    
    private void HandlePlayInput(KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
                _running = !_running;
                return;
            case Keys.C:
                _mode = GameMode.Craft;
                _menuSelection = 0;
                _scrollOffset = 0;
                return;
            case Keys.V:
                _mode = GameMode.Sell;
                _menuSelection = 0;
                _scrollOffset = 0;
                return;
            case Keys.U:
                _mode = GameMode.Upgrade;
                _menuSelection = 0;
                return;
            case Keys.I:
                _mode = GameMode.Inventory;
                _menuSelection = 0;
                return;
            case Keys.Q:
                _mode = GameMode.Quests;
                _menuSelection = 0;
                return;
            case Keys.E:
                TalkToNpc();
                return;
            case Keys.F:
                InteractWithTile();
                return;
            case Keys.X:
                AttackMonster();
                return;
            case Keys.B:
                _mode = GameMode.Build;
                _menuSelection = 0;
                return;
            case Keys.F5:
                SaveGame();
                return;
            case Keys.F9:
                LoadGame();
                return;
        }
    }
    
    private void HandleMenuInput(KeyEventArgs e)
    {
        switch (_mode)
        {
            case GameMode.Craft:
                HandleCraftMenu(e);
                break;
            case GameMode.Sell:
                HandleSellMenu(e);
                break;
            case GameMode.Upgrade:
                HandleUpgradeMenu(e);
                break;
            case GameMode.Inventory:
                HandleInventoryMenu(e);
                break;
            case GameMode.Quests:
                HandleQuestMenu(e);
                break;
            case GameMode.Build:
                HandleBuildMenu(e);
                break;
        }
    }
    
    private void AttackMonster()
    {
        var nearbyMonster = _world.Monsters.FirstOrDefault(m => 
            Math.Abs(m.X - _world.Player.X) + Math.Abs(m.Y - _world.Player.Y) <= 1);
        
        var nearbyAnimal = _world.Animals.FirstOrDefault(a => 
            Math.Abs(a.X - _world.Player.X) + Math.Abs(a.Y - _world.Player.Y) <= 1);
        
        if (nearbyMonster != null)
        {
            AttackEntity(nearbyMonster);
        }
        else if (nearbyAnimal != null)
        {
            AttackAnimal(nearbyAnimal);
        }
        else
        {
            _world.Log("No enemy nearby to attack.");
        }
    }
    
    private void AttackEntity(Monster monster)
    {
        var baseDamage = _world.Player.GetTotalAttack();
        var damage = baseDamage + _world.Rng.Next(baseDamage / 2);
        
        monster.Health -= damage;
        _world.Log($"You attack {monster.Type} for {damage} damage!");
        
        if (monster.Health <= 0)
        {
            _world.Player.Gold += monster.GoldReward;
            _world.AddExp(monster.ExpReward);
            _world.Log($"Defeated {monster.Type}! +{monster.GoldReward}g, +{monster.ExpReward} exp");
            
            // Drop loot
            DropLoot(monster.X, monster.Y, monster.Type.ToString(), monster.GoldReward, monster.ExpReward);
            
            _world.Monsters.Remove(monster);
        }
    }
    
    private void AttackAnimal(Animal animal)
    {
        var baseDamage = _world.Player.GetTotalAttack();
        var damage = baseDamage + _world.Rng.Next(baseDamage / 2);
        
        animal.Health -= damage;
        _world.Log($"You attack {animal.Type} for {damage} damage!");
        
        if (animal.Health <= 0)
        {
            var expReward = animal.MaxHealth / 2;
            _world.AddExp(expReward);
            _world.Log($"Killed {animal.Type}! +{expReward} exp");
            
            // Animals drop food and materials
            DropAnimalLoot(animal.X, animal.Y, animal.Type);
            
            _world.Animals.Remove(animal);
        }
    }
    
    private void DropLoot(int x, int y, string entityName, int gold, int exp)
    {
        if (gold > 0)
        {
            _world.DroppedItems.Add(new DroppedItem(x, y, null, gold, 0, "Gold"));
        }
        
        var dropChance = _world.Rng.NextDouble();
        if (dropChance < 0.7)
        {
            var commonDrops = new[] { MaterialType.Bone, MaterialType.Leather, MaterialType.Iron };
            var drop = commonDrops[_world.Rng.Next(commonDrops.Length)];
            _world.DroppedItems.Add(new DroppedItem(x, y, drop, 0, 0, GameData.Materials[drop].Name));
        }
        else if (dropChance < 0.9)
        {
            var rareDrops = new[] { MaterialType.Crystal, MaterialType.Gem, MaterialType.Coal };
            var drop = rareDrops[_world.Rng.Next(rareDrops.Length)];
            _world.DroppedItems.Add(new DroppedItem(x, y, drop, 0, 0, GameData.Materials[drop].Name));
        }
        else if (dropChance < 0.98)
        {
            var veryRareDrops = new[] { MaterialType.Obsidian, MaterialType.Mithril, MaterialType.EnderPearl };
            var drop = veryRareDrops[_world.Rng.Next(veryRareDrops.Length)];
            _world.DroppedItems.Add(new DroppedItem(x, y, drop, 0, 0, GameData.Materials[drop].Name));
        }
    }
    
    private void DropAnimalLoot(int x, int y, AnimalType type)
    {
        // Animals drop food and materials
        var foodDrops = type switch
        {
            AnimalType.Deer => new[] { MaterialType.Leather, MaterialType.Bone },
            AnimalType.Bear => new[] { MaterialType.Leather, MaterialType.Bone },
            AnimalType.Boar => new[] { MaterialType.Leather, MaterialType.Bone },
            AnimalType.Rabbit => new[] { MaterialType.Leather },
            AnimalType.Fox => new[] { MaterialType.Leather },
            _ => new[] { MaterialType.Leather }
        };
        
        foreach (var drop in foodDrops)
        {
            var amount = 1 + _world.Rng.Next(2);
            for (int i = 0; i < amount; i++)
            {
                _world.DroppedItems.Add(new DroppedItem(x + _world.Rng.Next(-1, 2), y + _world.Rng.Next(-1, 2), drop, 0, 0, GameData.Materials[drop].Name));
            }
        }
    }
    
    private void UpdateAnimals()
    {
        foreach (var animal in _world.Animals.ToList())
        {
            if (animal.MoveCooldown > 0)
            {
                animal.MoveCooldown--;
                continue;
            }
            
            // Animals move randomly or flee from player
            var dx = _world.Rng.Next(-1, 2);
            var dy = _world.Rng.Next(-1, 2);
            
            // Flee from player if close
            if (Math.Abs(animal.X - _world.Player.X) + Math.Abs(animal.Y - _world.Player.Y) < 5 && !animal.IsHostile)
            {
                dx = Math.Sign(animal.X - _world.Player.X);
                dy = Math.Sign(animal.Y - _world.Player.Y);
            }
            
            var nx = Math.Clamp(animal.X + dx, 0, MapW - 1);
            var ny = Math.Clamp(animal.Y + dy, 0, MapH - 1);
            
            if (_world.Map[ny, nx] == TileType.Forge || _world.Map[ny, nx] == TileType.Shop || 
                _world.Map[ny, nx] == TileType.QuestBoard || 
                _world.Structures.Any(s => s.X == nx && s.Y == ny))
            {
                continue;
            }
            
            animal.X = nx;
            animal.Y = ny;
            animal.MoveCooldown = 15 + _world.Rng.Next(20);
        }
    }
    
    private void CheckAnimalCollisions()
    {
        foreach (var animal in _world.Animals.ToList())
        {
            if (animal.X == _world.Player.X && animal.Y == _world.Player.Y && animal.IsHostile)
            {
                var damage = Math.Max(1, animal.MaxHealth / 4 - _world.Player.GetTotalDefense() / 3);
                _world.PlayerHealth -= damage;
                _world.Log($"{animal.Type} attacks for {damage} damage!");
                
                if (_world.PlayerHealth <= 0)
                {
                    _world.PlayerHealth = 0;
                    _world.Log("You have been defeated! Respawning...");
                    _world.Player.X = MapW / 2;
                    _world.Player.Y = MapH / 2;
                    _world.PlayerHealth = _world.PlayerMaxHealth;
                }
            }
        }
    }
    
    private void UpdateDroppedItems()
    {
        foreach (var item in _world.DroppedItems.ToList())
        {
            item.Lifetime--;
            if (item.Lifetime <= 0)
            {
                _world.DroppedItems.Remove(item);
            }
            
            // Pick up items when player walks over them
            if (item.X == _world.Player.X && item.Y == _world.Player.Y)
            {
                if (item.Material.HasValue)
                {
                    _world.Inventory.AddMaterial(item.Material.Value);
                    _world.Log($"Picked up {item.ItemName}!");
                }
                else if (item.Gold > 0)
                {
                    _world.Player.Gold += item.Gold;
                    _world.Log($"Picked up {item.Gold} gold!");
                }
                else if (item.Exp > 0)
                {
                    _world.AddExp(item.Exp);
                    _world.Log($"Gained {item.Exp} exp!");
                }
                
                _world.DroppedItems.Remove(item);
            }
        }
    }
    
    private void HandleDialogInput(KeyEventArgs e)
    {
        if (_world.CurrentDialog == null) return;
        
        if (e.KeyCode == Keys.Up)
        {
            _world.DialogSelection = Math.Max(0, _world.DialogSelection - 1);
        }
        else if (e.KeyCode == Keys.Down)
        {
            _world.DialogSelection = Math.Min(_world.CurrentDialog.Options.Count - 1, _world.DialogSelection + 1);
        }
        else if (e.KeyCode == Keys.Enter)
        {
            if (_world.DialogSelection < _world.CurrentDialog.Options.Count)
            {
                var option = _world.CurrentDialog.Options[_world.DialogSelection];
                option.OnSelect?.Invoke(_world);
                if (option.NextNode != null)
                {
                    _world.CurrentDialog = option.NextNode;
                    _world.DialogSelection = 0;
                }
                else
                {
                    _world.CloseDialog();
                }
            }
        }
    }
    
    private void MovePlayer(int dx, int dy)
    {
        var nx = Math.Clamp(_world.Player.X + dx, 0, MapW - 1);
        var ny = Math.Clamp(_world.Player.Y + dy, 0, MapH - 1);
        _world.Player.X = nx;
        _world.Player.Y = ny;
        
        var tile = _world.Map[ny, nx];
        switch (tile)
        {
            case TileType.Wood:
                _world.Inventory.AddMaterial(MaterialType.Wood);
                _world.Log("Gathered wood.");
                MaybeDeplete(nx, ny);
                break;
            case TileType.Ore:
                _world.Inventory.AddMaterial(MaterialType.Iron);
                _world.Log("Mined iron.");
                MaybeDeplete(nx, ny);
                break;
            case TileType.Herbs:
                _world.Inventory.AddMaterial(MaterialType.Herbs);
                _world.Log("Picked herbs.");
                MaybeDeplete(nx, ny);
                break;
            case TileType.Stone:
                _world.Inventory.AddMaterial(MaterialType.Stone);
                _world.Log("Collected stone.");
                MaybeDeplete(nx, ny);
                break;
            case TileType.Crystal:
                _world.Inventory.AddMaterial(MaterialType.Crystal);
                _world.Log("Found crystal!");
                MaybeDeplete(nx, ny);
                break;
        }
        
        // Chance to find rare materials
        if (_world.Rng.NextDouble() < 0.02)
        {
            var rareMaterials = new[] 
            { 
                MaterialType.Coal, MaterialType.Obsidian, MaterialType.Mithril, 
                MaterialType.Adamantite, MaterialType.Gem, MaterialType.EnderPearl 
            };
            var rareMat = rareMaterials[_world.Rng.Next(rareMaterials.Length)];
            _world.Inventory.AddMaterial(rareMat);
            _world.Log($"Found rare {GameData.Materials[rareMat].Name}!");
        }
    }
    
    private void MaybeDeplete(int x, int y)
    {
        if (_world.Rng.NextDouble() < 0.15)
        {
            _world.Map[y, x] = TileType.Grass;
        }
    }
    
    private void InteractWithTile()
    {
        var tile = _world.Map[_world.Player.Y, _world.Player.X];
        var structure = _world.Structures.FirstOrDefault(s => s.X == _world.Player.X && s.Y == _world.Player.Y);
        
        if (structure != null)
        {
            switch (structure.Type)
            {
                case StructureType.Furnace:
                case StructureType.AdvancedFurnace:
                    _mode = GameMode.Craft;
                    _menuSelection = 0;
                    _world.Log("At the furnace. Press C to craft.");
                    break;
                case StructureType.Workbench:
                    _mode = GameMode.Craft;
                    _menuSelection = 0;
                    _world.Log("At the workbench. Press C to craft.");
                    break;
                case StructureType.StorageChest:
                    _mode = GameMode.Inventory;
                    _menuSelection = 0;
                    _world.Log("Storage chest opened.");
                    break;
            }
            return;
        }
        
        switch (tile)
        {
            case TileType.Forge:
                _mode = GameMode.Craft;
                _menuSelection = 0;
                _world.Log("At the forge. Press C to craft.");
                break;
            case TileType.Shop:
                _mode = GameMode.Sell;
                _menuSelection = 0;
                _world.Log("At the shop. Press V to sell.");
                break;
            case TileType.QuestBoard:
                var newQuests = _questSystem.GenerateQuests(_world.Rng, _world.PlayerLevel);
                foreach (var quest in newQuests)
                {
                    if (!_world.ActiveQuests.Any(q => q.Title == quest.Title))
                    {
                        _world.ActiveQuests.Add(quest);
                        _world.Log($"New quest: {quest.Title}");
                    }
                }
                break;
        }
    }
    
    private void TalkToNpc()
    {
        var npc = _world.Npcs.FirstOrDefault(n => 
            Math.Abs(n.X - _world.Player.X) + Math.Abs(n.Y - _world.Player.Y) <= 1);
        if (npc == null)
        {
            _world.Log("No one nearby to talk to.");
            return;
        }
        
        _world.CurrentNpc = npc;
        _world.CurrentDialog = _dialogSystem.GetDialog(npc.Type);
        if (_world.CurrentDialog != null)
        {
            _world.InDialog = true;
            _world.DialogSelection = 0;
            _world.CurrentDialog.OnEnter?.Invoke(_world);
        }
    }
    
    private bool _craftMenuShowArmor = false;
    
    private void HandleCraftMenu(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Tab)
        {
            _craftMenuShowArmor = !_craftMenuShowArmor;
            _menuSelection = 0;
            _scrollOffset = 0;
            return;
        }
        
        List<object> items;
        if (_craftMenuShowArmor)
        {
            items = GameData.ArmorRecipes.Where(r => r.RequiredLevel <= _world.PlayerLevel).Cast<object>().ToList();
        }
        else
        {
            items = GameData.Recipes.Where(r => r.RequiredLevel <= _world.PlayerLevel).Cast<object>().ToList();
        }
        
        var visibleCount = Math.Min(15, items.Count);
        
        // Check what crafting station we're at
        var tile = _world.Map[_world.Player.Y, _world.Player.X];
        var structure = _world.Structures.FirstOrDefault(s => s.X == _world.Player.X && s.Y == _world.Player.Y);
        var furnaceBonus = 0.0;
        var stationName = "Forge";
        
        if (structure != null)
        {
            if (structure.Type == StructureType.AdvancedFurnace)
            {
                furnaceBonus = 0.3;
                stationName = "Advanced Furnace";
            }
            else if (structure.Type == StructureType.Furnace)
            {
                furnaceBonus = 0.15;
                stationName = "Furnace";
            }
            else if (structure.Type == StructureType.Workbench)
            {
                furnaceBonus = 0.1;
                stationName = "Workbench";
            }
        }
        else if (tile == TileType.Forge)
        {
            furnaceBonus = 0.1;
            stationName = "Forge";
        }
        
        if (e.KeyCode == Keys.Up)
        {
            _menuSelection = Math.Max(0, _menuSelection - 1);
            if (_menuSelection < _scrollOffset) _scrollOffset = _menuSelection;
        }
        if (e.KeyCode == Keys.Down)
        {
            _menuSelection = Math.Min(items.Count - 1, _menuSelection + 1);
            if (_menuSelection >= _scrollOffset + visibleCount) _scrollOffset = _menuSelection - visibleCount + 1;
        }
        if (e.KeyCode == Keys.Enter)
        {
            if (_menuSelection >= items.Count) return;
            
            if (_craftMenuShowArmor)
            {
                var recipe = (ArmorRecipe)items[_menuSelection];
                if (!_world.Inventory.HasMaterials(recipe.Materials))
                {
                    _world.Log("Not enough materials.");
                }
                else if (recipe.RequiredLevel > _world.PlayerLevel)
                {
                    _world.Log($"Requires level {recipe.RequiredLevel}.");
                }
                else
                {
                    _world.Inventory.SpendMaterials(recipe.Materials);
                    var qualityRoll = 0.5 + _world.Rng.NextDouble() * 1.0 + _world.UpgradeLevel * 0.1 + furnaceBonus;
                    var condition = qualityRoll < 0.7 ? Condition.Poor :
                                   qualityRoll < 0.9 ? Condition.Fair :
                                   qualityRoll < 1.1 ? Condition.Good :
                                   qualityRoll < 1.3 ? Condition.Excellent :
                                   qualityRoll < 1.6 ? Condition.Pristine : Condition.Legendary;
                    
                    var durability = 40 + (int)(qualityRoll * 40);
                    var armor = new CraftedArmor(recipe.Name, recipe.Type, recipe.Slot, condition, qualityRoll, durability, recipe.Materials);
                    _world.ArmorStash.Add(armor);
                    _world.AddExp(8 + recipe.RequiredLevel * 4);
                    _world.Log($"Crafted {recipe.Name} ({condition}) at {stationName}!");
                }
            }
            else
            {
                var recipe = (WeaponRecipe)items[_menuSelection];
                if (!_world.Inventory.HasMaterials(recipe.Materials))
                {
                    _world.Log("Not enough materials.");
                }
                else if (recipe.RequiredLevel > _world.PlayerLevel)
                {
                    _world.Log($"Requires level {recipe.RequiredLevel}.");
                }
                else
                {
                    _world.Inventory.SpendMaterials(recipe.Materials);
                    var qualityRoll = 0.5 + _world.Rng.NextDouble() * 1.0 + _world.UpgradeLevel * 0.1 + furnaceBonus;
                    var condition = qualityRoll < 0.7 ? Condition.Poor :
                                   qualityRoll < 0.9 ? Condition.Fair :
                                   qualityRoll < 1.1 ? Condition.Good :
                                   qualityRoll < 1.3 ? Condition.Excellent :
                                   qualityRoll < 1.6 ? Condition.Pristine : Condition.Legendary;
                    
                    var durability = 50 + (int)(qualityRoll * 50);
                    var weapon = new CraftedWeapon(recipe.Name, recipe.Type, condition, qualityRoll, durability, recipe.Materials);
                    _world.Stash.Add(weapon);
                    _world.CraftedWeaponsToday++;
                    _world.AddExp(10 + recipe.RequiredLevel * 5);
                    _world.Log($"Crafted {recipe.Name} ({condition}) at {stationName}!");
                    
                    // Check quests
                    foreach (var quest in _world.ActiveQuests)
                    {
                        if (quest.TargetType == QuestTarget.CraftWeapon)
                        {
                            quest.CurrentCount++;
                            if (quest.CheckCompletion(_world))
                            {
                                _world.Player.Gold += quest.Reward;
                                _world.Reputation += 5;
                                _world.Log($"Quest completed! +{quest.Reward}g, +5 reputation");
                                _world.ActiveQuests.Remove(quest);
                                break;
                            }
                        }
                    }
                }
            }
        }
        if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Escape)
        {
            _mode = GameMode.Play;
        }
    }
    
    private void HandleSellMenu(KeyEventArgs e)
    {
        if (_world.Stash.Count == 0)
        {
            _mode = GameMode.Play;
            _world.Log("Nothing to sell.");
            return;
        }
        
        if (e.KeyCode == Keys.Up) _menuSelection = Math.Max(0, _menuSelection - 1);
        if (e.KeyCode == Keys.Down) _menuSelection = Math.Min(_world.Stash.Count - 1, _menuSelection + 1);
        if (e.KeyCode == Keys.Enter)
        {
            var item = _world.Stash[_menuSelection];
            var swing = 0.7 + _world.Rng.NextDouble() * 0.6;
            var price = (int)Math.Round(item.EstValue * swing * _world.Demand);
            _world.Player.Gold += price;
            _world.Stash.RemoveAt(_menuSelection);
            _world.SoldWeaponsToday++;
            _world.AddExp(5);
            _world.Log($"Sold {item.Name} for {price}g.");
            _menuSelection = 0;
            
            // Check quests
            foreach (var quest in _world.ActiveQuests)
            {
                if (quest.TargetType == QuestTarget.SellWeapon)
                {
                    quest.CurrentCount++;
                    if (quest.CheckCompletion(_world))
                    {
                        _world.Player.Gold += quest.Reward;
                        _world.Reputation += 5;
                        _world.Log($"Quest completed! +{quest.Reward}g, +5 reputation");
                        _world.ActiveQuests.Remove(quest);
                        break;
                    }
                }
            }
        }
        if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Escape)
        {
            _mode = GameMode.Play;
        }
    }
    
    private void HandleUpgradeMenu(KeyEventArgs e)
    {
        var upgrades = new[]
        {
            ("Forge Quality", 100 + _world.UpgradeLevel * 50, "Improves weapon quality"),
            ("Crafting Speed", 150 + _world.UpgradeLevel * 75, "Craft faster"),
            ("Material Efficiency", 200 + _world.UpgradeLevel * 100, "Use less materials"),
            ("Durability Bonus", 250 + _world.UpgradeLevel * 125, "Weapons last longer")
        };
        
        if (e.KeyCode == Keys.Up) _menuSelection = Math.Max(0, _menuSelection - 1);
        if (e.KeyCode == Keys.Down) _menuSelection = Math.Min(upgrades.Length - 1, _menuSelection + 1);
        if (e.KeyCode == Keys.Enter)
        {
            var cost = upgrades[_menuSelection].Item2;
            if (_world.Player.Gold < cost)
            {
                _world.Log("Not enough gold.");
            }
            else
            {
                _world.Player.Gold -= cost;
                _world.UpgradeLevel++;
                _world.Log($"Upgrade purchased! Level {_world.UpgradeLevel}");
            }
        }
        if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Escape)
        {
            _mode = GameMode.Play;
        }
    }
    
    private int _inventoryWeaponSelection = 0;
    private int _inventoryArmorSelection = 0;
    private bool _inventoryEquipWeapon = false;
    private bool _inventoryEquipArmor = false;
    
    private void HandleInventoryMenu(KeyEventArgs e)
    {
        if (_inventoryEquipWeapon)
        {
            if (e.KeyCode == Keys.Up) _inventoryWeaponSelection = Math.Max(0, _inventoryWeaponSelection - 1);
            if (e.KeyCode == Keys.Down) _inventoryWeaponSelection = Math.Min(_world.Stash.Count - 1, _inventoryWeaponSelection);
            if (e.KeyCode == Keys.Enter)
            {
                if (_inventoryWeaponSelection < _world.Stash.Count)
                {
                    _world.Player.EquippedWeapon = _world.Stash[_inventoryWeaponSelection];
                    _world.Log($"Equipped {_world.Player.EquippedWeapon.Name}!");
                }
                _inventoryEquipWeapon = false;
            }
            if (e.KeyCode == Keys.Escape) _inventoryEquipWeapon = false;
            return;
        }
        
        if (_inventoryEquipArmor)
        {
            if (e.KeyCode == Keys.Up) _inventoryArmorSelection = Math.Max(0, _inventoryArmorSelection - 1);
            if (e.KeyCode == Keys.Down) _inventoryArmorSelection = Math.Min(_world.ArmorStash.Count - 1, _inventoryArmorSelection);
            if (e.KeyCode == Keys.Enter)
            {
                if (_inventoryArmorSelection < _world.ArmorStash.Count)
                {
                    var armor = _world.ArmorStash[_inventoryArmorSelection];
                    _world.Player.EquippedArmor[armor.Slot] = armor;
                    _world.Log($"Equipped {armor.Name}!");
                }
                _inventoryEquipArmor = false;
            }
            if (e.KeyCode == Keys.Escape) _inventoryEquipArmor = false;
            return;
        }
        
        if (e.KeyCode == Keys.E)
        {
            if (_world.Stash.Count > 0)
            {
                _inventoryEquipWeapon = true;
                _inventoryWeaponSelection = 0;
            }
            else
            {
                _world.Log("No weapons to equip.");
            }
        }
        else if (e.KeyCode == Keys.A)
        {
            if (_world.ArmorStash.Count > 0)
            {
                _inventoryEquipArmor = true;
                _inventoryArmorSelection = 0;
            }
            else
            {
                _world.Log("No armor to equip.");
            }
        }
        else if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Escape)
        {
            _mode = GameMode.Play;
        }
    }
    
    private void HandleQuestMenu(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Escape)
        {
            _mode = GameMode.Play;
        }
    }
    
    private void HandleBuildMenu(KeyEventArgs e)
    {
        var structures = new[]
        {
            ("Basic Furnace", StructureType.Furnace, new Dictionary<MaterialType, int> { { MaterialType.Stone, 5 }, { MaterialType.Iron, 3 } }, "Craft weapons"),
            ("Advanced Furnace", StructureType.AdvancedFurnace, new Dictionary<MaterialType, int> { { MaterialType.Stone, 10 }, { MaterialType.Iron, 5 }, { MaterialType.Crystal, 2 } }, "Better crafting quality"),
            ("Workbench", StructureType.Workbench, new Dictionary<MaterialType, int> { { MaterialType.Wood, 8 }, { MaterialType.Iron, 2 } }, "Craft tools"),
            ("Storage Chest", StructureType.StorageChest, new Dictionary<MaterialType, int> { { MaterialType.Wood, 5 }, { MaterialType.Iron, 1 } }, "Store items")
        };
        
        if (e.KeyCode == Keys.Up) _menuSelection = Math.Max(0, _menuSelection - 1);
        if (e.KeyCode == Keys.Down) _menuSelection = Math.Min(structures.Length - 1, _menuSelection + 1);
        if (e.KeyCode == Keys.Enter)
        {
            var structure = structures[_menuSelection];
            if (!_world.Inventory.HasMaterials(structure.Item3))
            {
                _world.Log("Not enough materials.");
            }
            else if (_world.Map[_world.Player.Y, _world.Player.X] != TileType.Grass)
            {
                _world.Log("Can only build on grass.");
            }
            else if (_world.Structures.Any(s => s.X == _world.Player.X && s.Y == _world.Player.Y))
            {
                _world.Log("Structure already here.");
            }
            else
            {
                _world.Inventory.SpendMaterials(structure.Item3);
                _world.Structures.Add(new PlacedStructure(_world.Player.X, _world.Player.Y, structure.Item2));
                _world.Map[_world.Player.Y, _world.Player.X] = structure.Item2 switch
                {
                    StructureType.Furnace => TileType.Furnace,
                    StructureType.AdvancedFurnace => TileType.AdvancedFurnace,
                    StructureType.Workbench => TileType.Workbench,
                    StructureType.StorageChest => TileType.StorageChest,
                    _ => TileType.Grass
                };
                _world.Log($"Built {structure.Item1}!");
            }
        }
        if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Escape)
        {
            _mode = GameMode.Play;
        }
    }
    
    private void SaveGame()
    {
        try
        {
            SaveSystem.SaveGame(_world);
            _world.Log("Game saved successfully!");
        }
        catch (Exception ex)
        {
            _world.Log($"Save failed: {ex.Message}");
        }
    }
    
    private void LoadGame()
    {
        try
        {
            if (SaveSystem.LoadGame(_world))
            {
                _world.Log("Game loaded!");
            }
            else
            {
                _world.Log("No save file found.");
            }
        }
        catch (Exception ex)
        {
            _world.Log($"Load failed: {ex.Message}");
        }
    }
    
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        
        g.Clear(Color.FromArgb(20, 20, 30));
        
        DrawMap(g);
        DrawUI(g);
        DrawOverlay(g);
    }
    
    private void DrawMap(Graphics g)
    {
        var screenTileSize = Math.Min(ClientSize.Width / ViewportW, ClientSize.Height / ViewportH);
        var offsetX = (ClientSize.Width - ViewportW * screenTileSize) / 2;
        var offsetY = (ClientSize.Height - ViewportH * screenTileSize) / 2;
        
        // Apply day/night tint
        var nightTint = _world.IsNight ? new SolidBrush(Color.FromArgb(150, 0, 0, 50)) : null;
        
        for (var y = 0; y < ViewportH; y++)
        {
            for (var x = 0; x < ViewportW; x++)
            {
                var mapX = x + _world.CameraX;
                var mapY = y + _world.CameraY;
                
                if (mapX < 0 || mapX >= MapW || mapY < 0 || mapY >= MapH) continue;
                
                var tile = _world.Map[mapY, mapX];
                var rect = new Rectangle(offsetX + x * screenTileSize, offsetY + y * screenTileSize, screenTileSize, screenTileSize);
                
                var spriteName = tile switch
                {
                    TileType.Grass => "grass",
                    TileType.Wood => "wood",
                    TileType.Ore => "ore",
                    TileType.Herbs => "herbs",
                    TileType.Stone => "stone",
                    TileType.Crystal => "crystal",
                    TileType.Water => "water",
                    TileType.Mountain => "mountain",
                    TileType.Forge => "forge",
                    TileType.Shop => "shop",
                    TileType.QuestBoard => "quest_board",
                    TileType.Furnace => "furnace",
                    TileType.AdvancedFurnace => "furnace_advanced",
                    TileType.Workbench => "workbench",
                    TileType.StorageChest => "chest",
                    TileType.Field => "field",
                    TileType.Desert => "desert",
                    TileType.Swamp => "swamp",
                    TileType.Forest => "forest",
                    TileType.Snow => "snow",
                    TileType.Lava => "lava",
                    _ => "grass"
                };
                
                var sprite = _sprites.GetSprite(spriteName);
                g.DrawImage(sprite, rect);
                
                // Apply night tint
                if (_world.IsNight && nightTint != null)
                {
                    g.FillRectangle(nightTint, rect);
                }
                
                // Draw structures
                var structure = _world.Structures.FirstOrDefault(s => s.X == mapX && s.Y == mapY);
                if (structure != null)
                {
                    var structSprite = _sprites.GetSprite(structure.Type switch
                    {
                        StructureType.Furnace => "furnace",
                        StructureType.AdvancedFurnace => "furnace_advanced",
                        StructureType.Workbench => "workbench",
                        StructureType.StorageChest => "chest",
                        _ => "grass"
                    });
                    g.DrawImage(structSprite, rect);
                }
                
                // Draw NPCs
                var npc = _world.Npcs.FirstOrDefault(n => n.X == mapX && n.Y == mapY);
                if (npc != null)
                {
                    var npcSprite = _sprites.GetSprite("npc");
                    g.DrawImage(npcSprite, rect);
                }
                
                // Draw monsters
                var monster = _world.Monsters.FirstOrDefault(m => m.X == mapX && m.Y == mapY);
                if (monster != null)
                {
                    var monsterSprite = _sprites.GetSprite($"monster_{monster.Type.ToString().ToLower()}");
                    g.DrawImage(monsterSprite, rect);
                }
                
                // Draw animals
                var animal = _world.Animals.FirstOrDefault(a => a.X == mapX && a.Y == mapY);
                if (animal != null)
                {
                    var animalSprite = _sprites.GetSprite($"animal_{animal.Type.ToString().ToLower()}");
                    g.DrawImage(animalSprite, rect);
                }
                
                // Draw dropped items
                var droppedItem = _world.DroppedItems.FirstOrDefault(d => d.X == mapX && d.Y == mapY);
                if (droppedItem != null)
                {
                    var itemRect = new Rectangle(rect.X + rect.Width / 4, rect.Y + rect.Height / 4, rect.Width / 2, rect.Height / 2);
                    if (droppedItem.Material.HasValue)
                    {
                        var matColor = GameData.Materials[droppedItem.Material.Value].Color;
                        g.FillEllipse(new SolidBrush(matColor), itemRect);
                        g.DrawEllipse(new Pen(Color.White, 2), itemRect);
                    }
                    else if (droppedItem.Gold > 0)
                    {
                        g.FillEllipse(Brushes.Gold, itemRect);
                        g.DrawEllipse(new Pen(Color.Yellow, 2), itemRect);
                    }
                }
            }
        }
        
        // Draw player (bigger)
        var playerScreenX = (_world.Player.X - _world.CameraX) * screenTileSize + offsetX;
        var playerScreenY = (_world.Player.Y - _world.CameraY) * screenTileSize + offsetY;
        if (playerScreenX >= offsetX && playerScreenX < offsetX + ViewportW * screenTileSize &&
            playerScreenY >= offsetY && playerScreenY < offsetY + ViewportH * screenTileSize)
        {
            var playerRect = new Rectangle(playerScreenX, playerScreenY, screenTileSize, screenTileSize);
            var playerSprite = _sprites.GetSprite("player", _world);
            g.DrawImage(playerSprite, playerRect);
        }
        
        nightTint?.Dispose();
        
        // Draw minimap
        DrawMinimap(g);
    }
    
    private void DrawMinimap(Graphics g)
    {
        var minimapSize = 150;
        var minimapX = 10;
        var minimapY = ClientSize.Height - minimapSize - 10;
        var minimapRect = new Rectangle(minimapX, minimapY, minimapSize, minimapSize);
        
        // Background
        g.FillRectangle(new SolidBrush(Color.FromArgb(200, 20, 20, 30)), minimapRect);
        g.DrawRectangle(new Pen(Color.White, 2), minimapRect);
        
        var scaleX = (double)minimapSize / MapW;
        var scaleY = (double)minimapSize / MapH;
        
        // Draw map tiles
        for (int y = 0; y < MapH; y += 2)
        {
            for (int x = 0; x < MapW; x += 2)
            {
                var tile = _world.Map[y, x];
                var color = tile switch
                {
                    TileType.Grass => Color.Green,
                    TileType.Wood => Color.Brown,
                    TileType.Ore => Color.Gray,
                    TileType.Water => Color.Blue,
                    TileType.Mountain => Color.DarkGray,
                    TileType.Desert => Color.SandyBrown,
                    TileType.Swamp => Color.DarkGreen,
                    TileType.Forest => Color.DarkGreen,
                    TileType.Snow => Color.White,
                    TileType.Lava => Color.Red,
                    _ => Color.Green
                };
                
                var mapX = minimapX + (int)(x * scaleX);
                var mapY = minimapY + (int)(y * scaleY);
                var mapW = (int)Math.Max(1, scaleX * 2);
                var mapH = (int)Math.Max(1, scaleY * 2);
                g.FillRectangle(new SolidBrush(color), mapX, mapY, mapW, mapH);
            }
        }
        
        // Draw player
        var playerMapX = minimapX + (int)(_world.Player.X * scaleX);
        var playerMapY = minimapY + (int)(_world.Player.Y * scaleY);
        g.FillEllipse(Brushes.Red, playerMapX - 2, playerMapY - 2, 4, 4);
        
        // Draw structures
        g.FillEllipse(Brushes.Yellow, minimapX + (int)(MapW / 4 * scaleX) - 1, minimapY + (int)(MapH / 4 * scaleY) - 1, 2, 2);
        g.FillEllipse(Brushes.Cyan, minimapX + (int)(MapW * 3 / 4 * scaleX) - 1, minimapY + (int)(MapH / 4 * scaleY) - 1, 2, 2);
        
        // Draw monsters (red dots)
        foreach (var monster in _world.Monsters)
        {
            var mx = minimapX + (int)(monster.X * scaleX);
            var my = minimapY + (int)(monster.Y * scaleY);
            g.FillEllipse(new SolidBrush(Color.FromArgb(200, 255, 0, 0)), mx - 1, my - 1, 2, 2);
        }
        
        // Draw animals (green dots)
        foreach (var animal in _world.Animals)
        {
            var ax = minimapX + (int)(animal.X * scaleX);
            var ay = minimapY + (int)(animal.Y * scaleY);
            g.FillEllipse(new SolidBrush(Color.FromArgb(150, 0, 255, 0)), ax - 1, ay - 1, 2, 2);
        }
    }
    
    private void DrawUI(Graphics g)
    {
        var panelWidth = 350;
        var panelX = ClientSize.Width - panelWidth - 10;
        var panelY = 10;
        var panelHeight = ClientSize.Height - 20;
        
        // Main UI panel background
        var panelBrush = new SolidBrush(Color.FromArgb(220, 30, 30, 40));
        var panelRect = new Rectangle(panelX, panelY, panelWidth, panelHeight);
        g.FillRectangle(panelBrush, panelRect);
        g.DrawRectangle(new Pen(Color.FromArgb(100, 255, 255, 255), 2), panelRect);
        
        var y = panelY + 15;
        var lineHeight = 22;
        
        // Title
        g.DrawString("FORGE & AUCTION RPG", _titleFont, Brushes.Gold, panelX + 10, y);
        y += 35;
        
        // Player stats
        g.DrawString($"Level {_world.PlayerLevel} | Exp: {_world.PlayerExp}/{_world.PlayerLevel * 100}", _uiFont, Brushes.White, panelX + 10, y);
        y += lineHeight;
        
        // Health bar
        var healthPercent = (double)_world.PlayerHealth / _world.PlayerMaxHealth;
        var healthBarWidth = 200;
        var healthBarHeight = 20;
        var healthBarX = panelX + 10;
        var healthBarY = y;
        g.DrawString($"Health: {_world.PlayerHealth}/{_world.PlayerMaxHealth}", _uiFont, Brushes.Red, healthBarX, healthBarY);
        y += lineHeight;
        var healthBarRect = new Rectangle(healthBarX, healthBarY, healthBarWidth, healthBarHeight);
        g.FillRectangle(new SolidBrush(Color.FromArgb(50, 0, 0)), healthBarRect);
        var healthFillRect = new Rectangle(healthBarX, healthBarY, (int)(healthBarWidth * healthPercent), healthBarHeight);
        var healthColor = healthPercent > 0.6 ? Color.Green : healthPercent > 0.3 ? Color.Orange : Color.Red;
        g.FillRectangle(new SolidBrush(healthColor), healthFillRect);
        g.DrawRectangle(new Pen(Color.White, 2), healthBarRect);
        y += healthBarHeight + 5;
        g.DrawString($"Gold: {_world.Player.Gold}", _uiFont, Brushes.Gold, panelX + 10, y);
        y += lineHeight;
        g.DrawString($"Reputation: {_world.Reputation}", _uiFont, Brushes.LightBlue, panelX + 10, y);
        y += lineHeight;
        var timeStr = $"{_world.TimeOfDay / 100:D2}:{_world.TimeOfDay % 100:D2}";
        var timeColor = _world.IsNight ? Brushes.DarkBlue : Brushes.LightGreen;
        g.DrawString($"Day {_world.Day} | {timeStr} {(_world.IsNight ? "(Night)" : "(Day)")}", _uiFont, timeColor, panelX + 10, y);
        y += lineHeight;
        g.DrawString($"Demand: {_world.Demand:0.00}x", _uiFont, Brushes.LightGreen, panelX + 10, y);
        y += lineHeight + 10;
        
        // Materials
        g.DrawString("Materials:", _uiFont, Brushes.White, panelX + 10, y);
        y += lineHeight;
        foreach (var mat in GameData.Materials.Values.OrderBy(m => m.Rarity))
        {
            var count = _world.Inventory.GetMaterialCount(mat.Type);
            if (count > 0)
            {
                var brush = new SolidBrush(mat.Color);
                g.DrawString($"  {mat.Name}: {count}", _smallFont, brush, panelX + 10, y);
                y += lineHeight - 2;
            }
        }
        y += 10;
        
        // Stash
        g.DrawString($"Stash ({_world.Stash.Count}):", _uiFont, Brushes.White, panelX + 10, y);
        y += lineHeight;
        foreach (var item in _world.Stash.Take(5))
        {
            var conditionColor = item.Condition switch
            {
                Condition.Broken => Color.Gray,
                Condition.Poor => Color.Red,
                Condition.Fair => Color.Orange,
                Condition.Good => Color.Yellow,
                Condition.Excellent => Color.LightGreen,
                Condition.Pristine => Color.Cyan,
                Condition.Legendary => Color.Magenta,
                _ => Color.White
            };
            g.DrawString($"  {item.Name} ({item.Condition})", _smallFont, new SolidBrush(conditionColor), panelX + 10, y);
            y += lineHeight - 2;
        }
        if (_world.Stash.Count > 5)
        {
            g.DrawString($"  ... +{_world.Stash.Count - 5} more", _smallFont, Brushes.Gray, panelX + 10, y);
            y += lineHeight;
        }
        y += 10;
        
        // Monsters (if night)
        if (_world.IsNight && _world.Monsters.Count > 0)
        {
            g.DrawString($"Monsters Nearby: {_world.Monsters.Count}", _uiFont, Brushes.Red, panelX + 10, y);
            y += lineHeight;
        }
        
        // Active Quests
        if (_world.ActiveQuests.Count > 0)
        {
            g.DrawString($"Quests ({_world.ActiveQuests.Count}):", _uiFont, Brushes.Yellow, panelX + 10, y);
            y += lineHeight;
            foreach (var quest in _world.ActiveQuests.Take(3))
            {
                g.DrawString($"  {quest.Title}", _smallFont, Brushes.LightYellow, panelX + 10, y);
                y += lineHeight - 2;
            }
            y += 10;
        }
        
        // Log
        g.DrawString("Log:", _uiFont, Brushes.White, panelX + 10, y);
        y += lineHeight;
        var logY = y;
        foreach (var log in _world.Logs.TakeLast(8))
        {
            g.DrawString(log, _smallFont, Brushes.LightGray, panelX + 10, logY);
            logY += lineHeight - 2;
        }
        
        // Controls hint
        var controlsY = panelY + panelHeight - 120;
        g.DrawString("Controls:", _uiFont, Brushes.White, panelX + 10, controlsY);
        controlsY += lineHeight;
        g.DrawString("WASD: Move | Space: Run", _smallFont, Brushes.LightGray, panelX + 10, controlsY);
        controlsY += lineHeight - 2;
        g.DrawString("C: Craft | V: Sell | I: Inventory", _smallFont, Brushes.LightGray, panelX + 10, controlsY);
        controlsY += lineHeight - 2;
        g.DrawString("Q: Quests | E: Talk | F: Interact", _smallFont, Brushes.LightGray, panelX + 10, controlsY);
        controlsY += lineHeight - 2;
        g.DrawString("B: Build | X: Attack", _smallFont, Brushes.LightGray, panelX + 10, controlsY);
        controlsY += lineHeight - 2;
        g.DrawString("F11: Fullscreen | Esc: Exit", _smallFont, Brushes.LightGray, panelX + 10, controlsY);
        controlsY += lineHeight - 2;
        g.DrawString("F5: Save | F9: Load", _smallFont, Brushes.LightGray, panelX + 10, controlsY);
    }
    
    private void DrawOverlay(Graphics g)
    {
        if (_modMenuOpen)
        {
            DrawModMenu(g);
            return;
        }
        
        if (_world.InDialog && _world.CurrentDialog != null)
        {
            DrawDialog(g);
            return;
        }
        
        var overlayRect = new Rectangle(ClientSize.Width / 2 - 400, ClientSize.Height / 2 - 300, 800, 600);
        var back = new SolidBrush(Color.FromArgb(200, 0, 0, 0));
        var panel = new SolidBrush(Color.FromArgb(240, 20, 20, 30));
        var border = new Pen(Color.FromArgb(150, 255, 255, 255), 3);
        
        switch (_mode)
        {
            case GameMode.Craft:
                DrawCraftMenu(g, overlayRect, back, panel, border);
                break;
            case GameMode.Sell:
                DrawSellMenu(g, overlayRect, back, panel, border);
                break;
            case GameMode.Upgrade:
                DrawUpgradeMenu(g, overlayRect, back, panel, border);
                break;
            case GameMode.Inventory:
                DrawInventoryMenu(g, overlayRect, back, panel, border);
                break;
            case GameMode.Quests:
                DrawQuestMenu(g, overlayRect, back, panel, border);
                break;
            case GameMode.Build:
                DrawBuildMenu(g, overlayRect, back, panel, border);
                break;
        }
    }
    
    private void DrawModMenu(Graphics g)
    {
        var rect = new Rectangle(ClientSize.Width / 2 - 300, ClientSize.Height / 2 - 250, 600, 500);
        var back = new SolidBrush(Color.FromArgb(220, 0, 0, 0));
        var panel = new SolidBrush(Color.FromArgb(240, 30, 0, 30));
        var border = new Pen(Color.Magenta, 4);
        
        g.FillRectangle(back, ClientRectangle);
        g.FillRectangle(panel, rect);
        g.DrawRectangle(border, rect);
        
        g.DrawString("MOD MENU (CHEATS)", _titleFont, Brushes.Magenta, rect.X + 20, rect.Y + 20);
        g.DrawString("Middle Mouse: Toggle | Enter: Execute | Esc: Close", _smallFont, Brushes.LightGray, rect.X + 20, rect.Y + 50);
        
        var options = GetModMenuOptions();
        var y = rect.Y + 90;
        for (int i = 0; i < options.Count; i++)
        {
            var prefix = i == _modMenuSelection ? "> " : "  ";
            var brush = i == _modMenuSelection ? Brushes.Yellow : Brushes.White;
            g.DrawString($"{prefix}{options[i]}", _uiFont, brush, rect.X + 30, y);
            y += 30;
        }
    }
    
    private void DrawBuildMenu(Graphics g, Rectangle rect, Brush back, Brush panel, Pen border)
    {
        g.FillRectangle(back, ClientRectangle);
        g.FillRectangle(panel, rect);
        g.DrawRectangle(border, rect);
        
        g.DrawString("BUILD STRUCTURES", _titleFont, Brushes.Gold, rect.X + 20, rect.Y + 20);
        
        var structures = new[]
        {
            ("Basic Furnace", StructureType.Furnace, new Dictionary<MaterialType, int> { { MaterialType.Stone, 5 }, { MaterialType.Iron, 3 } }, "Craft weapons"),
            ("Advanced Furnace", StructureType.AdvancedFurnace, new Dictionary<MaterialType, int> { { MaterialType.Stone, 10 }, { MaterialType.Iron, 5 }, { MaterialType.Crystal, 2 } }, "Better crafting quality"),
            ("Workbench", StructureType.Workbench, new Dictionary<MaterialType, int> { { MaterialType.Wood, 8 }, { MaterialType.Iron, 2 } }, "Craft tools"),
            ("Storage Chest", StructureType.StorageChest, new Dictionary<MaterialType, int> { { MaterialType.Wood, 5 }, { MaterialType.Iron, 1 } }, "Store items")
        };
        
        var y = rect.Y + 70;
        for (int i = 0; i < structures.Length; i++)
        {
            var structure = structures[i];
            var prefix = i == _menuSelection ? "> " : "  ";
            var canBuild = _world.Inventory.HasMaterials(structure.Item3);
            var brush = i == _menuSelection ? Brushes.Yellow : (canBuild ? Brushes.White : Brushes.Gray);
            
            var matStr = string.Join(", ", structure.Item3.Select(m => $"{m.Value} {GameData.Materials[m.Key].Name}"));
            g.DrawString($"{prefix}{structure.Item1} - {matStr}", _uiFont, brush, rect.X + 30, y);
            g.DrawString($"  {structure.Item4}", _smallFont, Brushes.LightGray, rect.X + 50, y + 20);
            y += 50;
        }
        
        g.DrawString("Enter: Build | Esc: Back", _smallFont, Brushes.LightGray, rect.X + 30, rect.Y + rect.Height - 30);
    }
    
    private void DrawDialog(Graphics g)
    {
        var dialogRect = new Rectangle(ClientSize.Width / 2 - 400, ClientSize.Height / 2 - 150, 800, 300);
        var back = new SolidBrush(Color.FromArgb(220, 0, 0, 0));
        var panel = new SolidBrush(Color.FromArgb(240, 30, 30, 40));
        var border = new Pen(Color.Gold, 3);
        
        g.FillRectangle(back, ClientRectangle);
        g.FillRectangle(panel, dialogRect);
        g.DrawRectangle(border, dialogRect);
        
        var npcName = _world.CurrentNpc?.Name ?? "Unknown";
        g.DrawString($"{npcName}:", _titleFont, Brushes.Gold, dialogRect.X + 20, dialogRect.Y + 20);
        
        var text = _world.CurrentDialog.Text;
        g.DrawString(text, _uiFont, Brushes.White, dialogRect.X + 20, dialogRect.Y + 60);
        
        var y = dialogRect.Y + 120;
        for (int i = 0; i < _world.CurrentDialog.Options.Count; i++)
        {
            var option = _world.CurrentDialog.Options[i];
            var prefix = i == _world.DialogSelection ? "> " : "  ";
            var brush = i == _world.DialogSelection ? Brushes.Yellow : Brushes.LightGray;
            g.DrawString($"{prefix}{option.Text}", _uiFont, brush, dialogRect.X + 40, y);
            y += 30;
        }
    }
    
    private void DrawCraftMenu(Graphics g, Rectangle rect, Brush back, Brush panel, Pen border)
    {
        g.FillRectangle(back, ClientRectangle);
        g.FillRectangle(panel, rect);
        g.DrawRectangle(border, rect);
        
        // Determine station name
        var tile = _world.Map[_world.Player.Y, _world.Player.X];
        var structure = _world.Structures.FirstOrDefault(s => s.X == _world.Player.X && s.Y == _world.Player.Y);
        var stationName = "CRAFTING MENU";
        if (structure != null)
        {
            stationName = structure.Type switch
            {
                StructureType.Furnace => "FURNACE",
                StructureType.AdvancedFurnace => "ADVANCED FURNACE",
                StructureType.Workbench => "WORKBENCH",
                StructureType.StorageChest => "STORAGE CHEST",
                _ => "CRAFTING MENU"
            };
        }
        else if (tile == TileType.Forge)
        {
            stationName = "FORGE";
        }
        
        g.DrawString(stationName, _titleFont, Brushes.Gold, rect.X + 20, rect.Y + 20);
        g.DrawString($"Tab: Switch ({(_craftMenuShowArmor ? "Armor" : "Weapons")})", _smallFont, Brushes.LightGray, rect.X + 20, rect.Y + 50);
        
        List<object> items;
        if (_craftMenuShowArmor)
        {
            items = GameData.ArmorRecipes.Where(r => r.RequiredLevel <= _world.PlayerLevel).Cast<object>().ToList();
        }
        else
        {
            items = GameData.Recipes.Where(r => r.RequiredLevel <= _world.PlayerLevel).Cast<object>().ToList();
        }
        
        var visibleCount = Math.Min(15, items.Count);
        var startIdx = Math.Max(0, Math.Min(_scrollOffset, items.Count - visibleCount));
        
        var y = rect.Y + 70;
        for (int i = startIdx; i < Math.Min(startIdx + visibleCount, items.Count); i++)
        {
            bool canCraft;
            string text;
            
            if (_craftMenuShowArmor)
            {
                var recipe = (ArmorRecipe)items[i];
                canCraft = _world.Inventory.HasMaterials(recipe.Materials);
                var matStr = string.Join(", ", recipe.Materials.Select(m => $"{m.Value} {GameData.Materials[m.Key].Name}"));
                text = $"{(_menuSelection == i ? "> " : "  ")}{recipe.Name} (Lv{recipe.RequiredLevel}) - {matStr}";
            }
            else
            {
                var recipe = (WeaponRecipe)items[i];
                canCraft = _world.Inventory.HasMaterials(recipe.Materials);
                var matStr = string.Join(", ", recipe.Materials.Select(m => $"{m.Value} {GameData.Materials[m.Key].Name}"));
                text = $"{(_menuSelection == i ? "> " : "  ")}{recipe.Name} (Lv{recipe.RequiredLevel}) - {matStr}";
            }
            
            var prefix = i == _menuSelection ? "> " : "  ";
            var brush = i == _menuSelection ? Brushes.Yellow : (canCraft ? Brushes.White : Brushes.Gray);
            g.DrawString(text, _uiFont, brush, rect.X + 30, y);
            y += 25;
        }
        
        if (items.Count > 0 && _menuSelection < items.Count)
        {
            string description;
            int basePrice;
            if (_craftMenuShowArmor)
            {
                var selected = (ArmorRecipe)items[_menuSelection];
                description = selected.Description;
                basePrice = selected.BasePrice;
            }
            else
            {
                var selected = (WeaponRecipe)items[_menuSelection];
                description = selected.Description;
                basePrice = selected.BasePrice;
            }
            var descY = rect.Y + rect.Height - 100;
            g.DrawString($"Description: {description}", _smallFont, Brushes.LightGray, rect.X + 30, descY);
            g.DrawString($"Base Price: {basePrice}g", _smallFont, Brushes.LightGreen, rect.X + 30, descY + 20);
        }
        
        g.DrawString("Enter: Craft | Tab: Switch | Esc: Back", _smallFont, Brushes.LightGray, rect.X + 30, rect.Y + rect.Height - 30);
    }
    
    private void DrawSellMenu(Graphics g, Rectangle rect, Brush back, Brush panel, Pen border)
    {
        g.FillRectangle(back, ClientRectangle);
        g.FillRectangle(panel, rect);
        g.DrawRectangle(border, rect);
        
        g.DrawString("SELL / AUCTION", _titleFont, Brushes.Gold, rect.X + 20, rect.Y + 20);
        
        if (_world.Stash.Count == 0)
        {
            g.DrawString("Nothing to sell.", _uiFont, Brushes.White, rect.X + 30, rect.Y + 100);
            g.DrawString("Esc: Back", _smallFont, Brushes.LightGray, rect.X + 30, rect.Y + rect.Height - 30);
            return;
        }
        
        var y = rect.Y + 70;
        var visibleCount = Math.Min(20, _world.Stash.Count);
        for (int i = 0; i < visibleCount; i++)
        {
            var item = _world.Stash[i];
            var prefix = i == _menuSelection ? "> " : "  ";
            var conditionColor = item.Condition switch
            {
                Condition.Broken => Color.Gray,
                Condition.Poor => Color.Red,
                Condition.Fair => Color.Orange,
                Condition.Good => Color.Yellow,
                Condition.Excellent => Color.LightGreen,
                Condition.Pristine => Color.Cyan,
                Condition.Legendary => Color.Magenta,
                _ => Color.White
            };
            var brush = new SolidBrush(i == _menuSelection ? Color.Yellow : conditionColor);
            
            var text = $"{prefix}{item.Name} ({item.Condition}) Durability: {item.Durability}/{item.MaxDurability} ~{item.EstValue}g";
            g.DrawString(text, _uiFont, brush, rect.X + 30, y);
            y += 25;
        }
        
        if (_menuSelection < _world.Stash.Count)
        {
            var selected = _world.Stash[_menuSelection];
            var estPrice = (int)(selected.EstValue * _world.Demand);
            g.DrawString($"Estimated Price: {estPrice}g (with current demand)", _smallFont, Brushes.LightGreen, rect.X + 30, rect.Y + rect.Height - 50);
        }
        
        g.DrawString("Enter: Sell | Esc: Back", _smallFont, Brushes.LightGray, rect.X + 30, rect.Y + rect.Height - 30);
    }
    
    private void DrawUpgradeMenu(Graphics g, Rectangle rect, Brush back, Brush panel, Pen border)
    {
        g.FillRectangle(back, ClientRectangle);
        g.FillRectangle(panel, rect);
        g.DrawRectangle(border, rect);
        
        g.DrawString("UPGRADE STATION", _titleFont, Brushes.Gold, rect.X + 20, rect.Y + 20);
        g.DrawString($"Current Forge Level: {_world.UpgradeLevel}", _uiFont, Brushes.White, rect.X + 30, rect.Y + 70);
        
        var upgrades = new[]
        {
            ("Forge Quality", 100 + _world.UpgradeLevel * 50, "Improves weapon quality"),
            ("Crafting Speed", 150 + _world.UpgradeLevel * 75, "Craft faster"),
            ("Material Efficiency", 200 + _world.UpgradeLevel * 100, "Use less materials"),
            ("Durability Bonus", 250 + _world.UpgradeLevel * 125, "Weapons last longer")
        };
        
        var y = rect.Y + 110;
        for (int i = 0; i < upgrades.Length; i++)
        {
            var upgrade = upgrades[i];
            var prefix = i == _menuSelection ? "> " : "  ";
            var canAfford = _world.Player.Gold >= upgrade.Item2;
            var brush = i == _menuSelection ? Brushes.Yellow : (canAfford ? Brushes.White : Brushes.Gray);
            
            g.DrawString($"{prefix}{upgrade.Item1} - {upgrade.Item2}g", _uiFont, brush, rect.X + 30, y);
            g.DrawString($"  {upgrade.Item3}", _smallFont, Brushes.LightGray, rect.X + 50, y + 20);
            y += 50;
        }
        
        g.DrawString("Enter: Buy | Esc: Back", _smallFont, Brushes.LightGray, rect.X + 30, rect.Y + rect.Height - 30);
    }
    
    private void DrawInventoryMenu(Graphics g, Rectangle rect, Brush back, Brush panel, Pen border)
    {
        g.FillRectangle(back, ClientRectangle);
        g.FillRectangle(panel, rect);
        g.DrawRectangle(border, rect);
        
        g.DrawString("INVENTORY", _titleFont, Brushes.Gold, rect.X + 20, rect.Y + 20);
        
        // Character preview with equipment
        var previewRect = new Rectangle(rect.X + rect.Width - 120, rect.Y + 60, 100, 120);
        g.FillRectangle(new SolidBrush(Color.FromArgb(50, 50, 50)), previewRect);
        g.DrawRectangle(new Pen(Color.White, 2), previewRect);
        g.DrawString("Character", _smallFont, Brushes.White, previewRect.X + 10, previewRect.Y + 5);
        
        // Draw character preview
        var charPreviewSize = 80;
        var charX = previewRect.X + (previewRect.Width - charPreviewSize) / 2;
        var charY = previewRect.Y + 25;
        var charRect = new Rectangle(charX, charY, charPreviewSize, charPreviewSize);
        var charSprite = _sprites.GetSprite("player", _world);
        g.DrawImage(charSprite, charRect);
        
        // Equipment slots
        var equipY = rect.Y + 70;
        g.DrawString("EQUIPPED:", _uiFont, Brushes.White, rect.X + 30, equipY);
        equipY += 25;
        
        var slots = new[] { ArmorSlot.Helmet, ArmorSlot.Chest, ArmorSlot.Legs, ArmorSlot.Feet, ArmorSlot.Hands, ArmorSlot.Shield, ArmorSlot.Weapon };
        var slotNames = new[] { "Helmet", "Chest", "Legs", "Boots", "Gloves", "Shield", "Weapon" };
        
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            string itemName = "None";
            if (slot == ArmorSlot.Weapon)
            {
                itemName = _world.Player.EquippedWeapon?.Name ?? "None";
            }
            else if (_world.Player.EquippedArmor.ContainsKey(slot) && _world.Player.EquippedArmor[slot] != null)
            {
                itemName = _world.Player.EquippedArmor[slot].Name;
            }
            
            g.DrawString($"{slotNames[i]}: {itemName}", _smallFont, Brushes.LightGray, rect.X + 50, equipY);
            equipY += 20;
        }
        
        equipY += 10;
        
        // Materials
        g.DrawString("Materials:", _uiFont, Brushes.White, rect.X + 30, equipY);
        equipY += 25;
        
        var materialsShown = 0;
        foreach (var mat in GameData.Materials.Values.OrderBy(m => m.Rarity))
        {
            var count = _world.Inventory.GetMaterialCount(mat.Type);
            if (count > 0)
            {
                var brush = new SolidBrush(mat.Color);
                g.DrawString($"{mat.Name}: {count}", _smallFont, brush, rect.X + 50, equipY);
                equipY += 20;
                materialsShown++;
                if (materialsShown >= 8) break; // Limit display
            }
        }
        
        // Stats
        equipY += 10;
        g.DrawString($"Attack: {_world.Player.GetTotalAttack()}", _smallFont, Brushes.Red, rect.X + 30, equipY);
        equipY += 20;
        g.DrawString($"Defense: {_world.Player.GetTotalDefense()}", _smallFont, Brushes.Blue, rect.X + 30, equipY);
        
        g.DrawString("E: Equip Weapon | A: Equip Armor | Esc: Back", _smallFont, Brushes.LightGray, rect.X + 30, rect.Y + rect.Height - 30);
    }
    
    private void DrawQuestMenu(Graphics g, Rectangle rect, Brush back, Brush panel, Pen border)
    {
        g.FillRectangle(back, ClientRectangle);
        g.FillRectangle(panel, rect);
        g.DrawRectangle(border, rect);
        
        g.DrawString("QUESTS", _titleFont, Brushes.Gold, rect.X + 20, rect.Y + 20);
        
        if (_world.ActiveQuests.Count == 0)
        {
            g.DrawString("No active quests.", _uiFont, Brushes.White, rect.X + 30, rect.Y + 100);
            g.DrawString("Visit the Quest Board (F) to get new quests!", _smallFont, Brushes.LightGray, rect.X + 30, rect.Y + 130);
        }
        else
        {
            var y = rect.Y + 70;
            for (int i = 0; i < _world.ActiveQuests.Count; i++)
            {
                var quest = _world.ActiveQuests[i];
                var prefix = i == _menuSelection ? "> " : "  ";
                var brush = quest.Completed ? Brushes.LightGreen : Brushes.White;
                
                g.DrawString($"{prefix}{quest.Title}", _uiFont, brush, rect.X + 30, y);
                g.DrawString($"  {quest.Description}", _smallFont, Brushes.LightGray, rect.X + 50, y + 22);
                g.DrawString($"  Reward: {quest.Reward}g", _smallFont, Brushes.Gold, rect.X + 50, y + 40);
                y += 70;
            }
        }
        
        g.DrawString("Esc: Back", _smallFont, Brushes.LightGray, rect.X + 30, rect.Y + rect.Height - 30);
    }
    
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _sprites.Dispose();
        _uiFont?.Dispose();
        _titleFont?.Dispose();
        _smallFont?.Dispose();
        base.OnFormClosing(e);
    }
}

enum GameMode { Play, Craft, Sell, Upgrade, Inventory, Quests, Build }
