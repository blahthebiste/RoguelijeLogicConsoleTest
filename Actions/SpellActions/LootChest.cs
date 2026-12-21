public class LootChest : Action {

    int timesUsed;
    public LootChest() {
        this.name = "Loot Chest";
        this.actionType = ActionType.SPELL;
        this.hasLimitedUses = true;
        this.uses = 1;
        this.maxUses = this.uses;
        this.targetting = TargetCategory.NONE;
        this.description = "Steal a tier 1 item.";
        this.timesUsed = 0;
    }

    public override bool useOnce() {
        if (this.owner == null) {
            Console.WriteLine("ERROR: null owner for action '"+this+"'.");
            return false;
        }
        if(timesUsed > 0)
        {
            Console.WriteLine("Already looted the chest!");
            return false;
        }
        // Get the next one
        EquipmentItem scavengedItem = CurrentRun.getRandomItemFromPool(1, true);
        CurrentRun.Inventory.Add(scavengedItem);
        Console.WriteLine("Got " + scavengedItem.name);
        timesUsed++;
        return true;
    }

    public override void startOfCombat()
    {
        timesUsed = 0;
        base.startOfCombat();
    }
}