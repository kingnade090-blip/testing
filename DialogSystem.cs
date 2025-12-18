using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

public class DialogNode
{
    public string Text { get; set; }
    public List<DialogOption> Options { get; set; }
    public Action<GameWorld> OnEnter { get; set; }
    
    public DialogNode(string text, List<DialogOption>? options = null, Action<GameWorld>? onEnter = null)
    {
        Text = text;
        Options = options ?? new List<DialogOption>();
        OnEnter = onEnter;
    }
}

public class DialogOption
{
    public string Text { get; set; }
    public DialogNode NextNode { get; set; }
    public Action<GameWorld> OnSelect { get; set; }
    
    public DialogOption(string text, DialogNode? nextNode = null, Action<GameWorld>? onSelect = null)
    {
        Text = text;
        NextNode = nextNode;
        OnSelect = onSelect;
    }
}

public class DialogSystem
{
    public Dictionary<string, DialogNode> Dialogs { get; set; }
    
    public DialogSystem()
    {
        Dialogs = new Dictionary<string, DialogNode>();
        InitializeDialogs();
    }
    
    private void InitializeDialogs()
    {
        // Merchant dialog
        var merchantGreet = new DialogNode("Welcome to my shop! I buy weapons at fair prices.");
        var merchantBuy = new DialogNode("Show me what you've got!", new List<DialogOption>
        {
            new DialogOption("Sell weapon", null, (world) => {
                if (world.Stash.Count > 0)
                {
                    var item = world.Stash[0];
                    var price = (int)(item.EstValue * 0.9);
                    world.Player.Gold += price;
                    world.Stash.RemoveAt(0);
                    world.Log($"{world.CurrentNpc?.Name} bought {item.Name} for {price}g.");
                }
            }),
            new DialogOption("Never mind", merchantGreet)
        });
        merchantGreet.Options.Add(new DialogOption("I want to sell", merchantBuy));
        merchantGreet.Options.Add(new DialogOption("Goodbye", null, (w) => w.CloseDialog()));
        Dialogs["merchant"] = merchantGreet;
        
        // Quest giver dialog
        var questGreet = new DialogNode("Adventurer! I have a task for you.");
        var questActive = new DialogNode("Craft me a weapon! I'll pay well.", new List<DialogOption>
        {
            new DialogOption("I'll do it", null, (world) => {
                world.ActiveQuests.Add(new Quest
                {
                    Title = "Craft a Weapon",
                    Description = "Craft any weapon and return to me",
                    Reward = 200,
                    TargetType = QuestTarget.CraftWeapon
                });
                world.Log("Quest accepted!");
            }),
            new DialogOption("Not interested", questGreet)
        });
        questGreet.Options.Add(new DialogOption("Tell me more", questActive));
        questGreet.Options.Add(new DialogOption("Goodbye", null, (w) => w.CloseDialog()));
        Dialogs["questgiver"] = questGreet;
        
        // Blacksmith dialog
        var smithGreet = new DialogNode("I can upgrade your forge for a price.");
        var smithUpgrade = new DialogNode($"Upgrade costs {500}g. Want it?", new List<DialogOption>
        {
            new DialogOption("Yes, upgrade!", null, (world) => {
                if (world.Player.Gold >= 500)
                {
                    world.Player.Gold -= 500;
                    world.UpgradeLevel++;
                    world.Log("Forge upgraded!");
                }
            }),
            new DialogOption("Too expensive", smithGreet)
        });
        smithGreet.Options.Add(new DialogOption("Upgrade forge", smithUpgrade));
        smithGreet.Options.Add(new DialogOption("Goodbye", null, (w) => w.CloseDialog()));
        Dialogs["blacksmith"] = smithGreet;
    }
    
    public DialogNode GetDialog(string key)
    {
        return Dialogs.GetValueOrDefault(key);
    }
}

