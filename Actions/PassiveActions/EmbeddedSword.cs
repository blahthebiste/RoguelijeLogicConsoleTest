public class EmbeddedSword : Action {

    PlayerCharacter? lastAttacker;

    public EmbeddedSword()
    {
        this.name = "Embedded Sword";
        this.actionType = ActionType.PASSIVE;
        this.description = "The sword calls to you.";
        this.lastAttacker = null;
    }


    // Track who is responsible for the killing blow
    public override Attack onReceiveAttack(Attack atk)
    {
        if(atk.source is PlayerCharacter)
        {
            lastAttacker = (PlayerCharacter)atk.source;            
        }
        return atk;
    }

    // Grant Excalibur (for this combat only)
    public override void onDeath()
    {
        if (this.owner == null)
        {
            Console.WriteLine("ERROR: " + this.name + " has null owner!");
            return;
        }
        Excalibur sword = new Excalibur();
        sword.temporary = true;
        sword.AddToInventory();
        Console.WriteLine("You have unseated the blade. The King's Court await your command.");
        if(lastAttacker != null) {
            CurrentRun.equipItem(sword.name, lastAttacker.name, true);
        }
    }
}