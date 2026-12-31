public class IntensiveCare : Action {

    public IntensiveCare() {
        this.name = "Intensive Care";
        this.actionType = ActionType.DEFEND;
        this.magicNumber = 1;
        this.targetting = TargetCategory.SINGLE_ALLY;
        this.description = "Stun an ally. They cannot lose HP this turn.";
    }

    public override bool useOnTarget(Entity? target) {
        if (this.owner == null) {
            Console.WriteLine("ERROR: null owner for action '"+this+"'.");
            return false;
        }
        if (target == null) {
            Console.WriteLine("ERROR: null target for action '"+this+"'.");
            return false;
        }
        // Special case when targeting self or exhausted targets. 
        // Have to apply 2 stun so it does not wear off immediately.
        if (target == this.owner || target.exhausted)
        {
            // Apply the Stun status effect
            target.AddStatusEffect(new Stun(magicNumber+1, target));
        }
        else
        {            
            // Apply the Stun status effect
            target.AddStatusEffect(new Stun(magicNumber, target));
        }
        // Apply the Immune status effect
        target.AddStatusEffect(new Immune(magicNumber, target));
        return true;
    }
    
}