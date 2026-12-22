public class DaggerThrow : Action {

    public DaggerThrow()
    {
        this.name = "Dagger Throw";
        this.actionType = ActionType.SKILL;
        this.damage = 5;
        this.freeAction = true;
        this.hasLimitedUses = true;
        this.uses = 3;
        this.maxUses = this.uses;
        this.targetting = TargetCategory.SINGLE_ENEMY;
        this.description = "Free Action. Deal "+this.damage+" damage.";
    }


    public override bool useOnTarget(Entity? target) {
        if (target == null) {
            Console.WriteLine("ERROR: null target for action '"+this+"'.");
            return false;
        }
        // Deal damage to the target.
        Attack atk = new Attack(properties, this.owner!, target);
        // Not considered a direct attack, so do not trigger onAttack?
        target!.onReceiveAttack(atk);
        return true;
    }
    
    
}