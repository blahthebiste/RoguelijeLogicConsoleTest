public class Stitch : Action {

    public Stitch() {
        this.name = "Stitch";
        this.actionType = ActionType.SKILL;
        this.healing = 4;
        this.targetting = TargetCategory.SINGLE_ALLY;
        this.description = "Heal "+healing+" HP. Replace the target's Bleed with Toughness.";
    }

    public override bool useOnTarget(Entity? target) {
        if (target == null) {
            Console.WriteLine("ERROR: null target for action '"+this+"'.");
            return false;
        }
        // Restore HP.
        target.ReceiveHealing((int)(properties.healing*properties.healingMult));
        StatusEffect? bleedEffect = target.GetStatusEffect("Bleed");
        if(bleedEffect != null)
        {
            Console.WriteLine(target.name+" was bleeding! Stitching that up...");
            target.AddStatusEffect(new Toughness(bleedEffect.amount, target));
        }
        return true;
    }
}