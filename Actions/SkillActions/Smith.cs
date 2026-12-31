public class Smith : Action {

    public Smith() {
        this.name = "Smith";
        this.actionType = ActionType.SKILL;
        this.magicNumber = 1;
        this.maxUses = this.uses;
        this.targetting = TargetCategory.SINGLE_ALLY;
        this.description = "Grant an ally +"+magicNumber+" Strength.";
    }


    // Requires an ally, cannot target self
    // public override bool canUse(Entity? target)
    // {
    //     if (this.owner == null)
    //     {
    //         Console.WriteLine("ERROR: null owner for action '" + this.name + "'.");
    //         return false;
    //     }
    //     if (target == null)
    //     {
    //         Console.WriteLine("ERROR: null target for action '" + this.name + "'.");
    //         return false;
    //     }
    //     if (target == this.owner)
    //     {
    //         Console.WriteLine(this.name + " cannot target self!");
    //         return false;
    //     }
    //     return base.canUse(target);
    // }

    public override bool useOnTarget(Entity? target)
    {
        if (this.owner == null)
        {
            Console.WriteLine("ERROR: null owner for action '" + this.name + "'.");
            return false;
        }
        if (target == null)
        {
            Console.WriteLine("ERROR: null target for action '" + this.name + "'.");
            return false;
        }
        // Apply strength
        target.AddStatusEffect(new Strength(magicNumber, target));
        return true;
    }
}