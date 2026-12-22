public class GatherBreath : Action
{

    public GatherBreath()
    {
        this.name = "Gather Breath";
        this.actionType = ActionType.REST;
        this.targetting = TargetCategory.SELF;
        this.magicNumber = 1;
        this.description = "Regain all Spell uses. Next Spell deals double damage/block/healing.";
    }

    public override bool useOnce()
    {
        if (this.owner == null)
        {
            Console.WriteLine("ERROR: null owner for action '" + this.name + "'.");
            return false;
        }
        // Restore spell uses.
        foreach (Action action in this.owner.ActionList)
        {
            if (action.hasLimitedUses && action.uses < action.maxUses)
            {
                Console.WriteLine("Regaining uses for " + action.name + " up to " + action.maxUses);
                action.uses = action.maxUses;
            }
        }
        // Apply Surging status effect
        this.owner.AddStatusEffect(new Surging(magicNumber, this.owner));
        return true;
    }
    
}