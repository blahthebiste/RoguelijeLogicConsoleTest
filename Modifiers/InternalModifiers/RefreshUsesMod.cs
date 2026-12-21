public class RefreshUsesMod : Modifier {

    public RefreshUsesMod()
    {
        this.name = "RefreshUses";
        this.description = "Refresh spell uses of the action before it is used.";
    }

    // Allow using the action even when out of uses
    public override void modifyProperties(ActionProperties prop, Entity? actionOwner)
    {
        prop.bypassOutOfUses = true;
    }

    public override void beforeUseOnce(Action act)
    {
        if(act.owner == null)
        {
            Console.WriteLine("ERROR: Action owner null for modifier "+this.name+" on "+act.name);
            return;
        }
        // Restore spell uses.
        foreach (Action action in act.owner.ActionList)
        {
            if (action.actionType == ActionType.SPELL && action.hasLimitedUses && action.uses < action.maxUses)
            {
                Console.WriteLine("Regaining uses for " + action.name + " up to " + action.maxUses);
                action.uses = action.maxUses;
            }
        }
    }

}