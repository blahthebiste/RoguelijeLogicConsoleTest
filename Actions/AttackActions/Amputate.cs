public class Amputate : Action {

    public Amputate() {
        this.name = "Amputate";
        this.actionType = ActionType.ATTACK;
        this.damage = 10;
        this.targetting = TargetCategory.SINGLE_ENEMY;
        this.description = "Deal "+damage+" damage. Cannot remove HP below half.";
    }

    public override bool useOnTarget(Entity? target) {
        if (target == null) {
            Console.WriteLine("ERROR: null target for action '"+this+"'.");
            return false;
        }
        double halfHP = target.maxHP/2.0;
        int halfHPRounded = (int)Math.Floor(halfHP); // Round down
        int HPAboveHalf = target.currentHP - halfHPRounded;
        if(HPAboveHalf > 0)
        {
            // Cap damage
            if(HPAboveHalf < 10)
            {
                properties.damage = HPAboveHalf;
            }
            // Deal damage to the target.
            Attack atk = new Attack(properties, this.owner!, target);
            Battlefield.performAttack(atk);
        }
        else
        {
            Console.WriteLine("Target is already below half HP. Amputate deals no damage!");
        }
        this.damage = 10;
        return true;
    }
    
    
}