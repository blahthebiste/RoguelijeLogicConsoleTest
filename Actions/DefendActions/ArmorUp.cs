public class ArmorUp : Action {

    public ArmorUp() {
        this.name = "Armor Up";
        this.actionType = ActionType.DEFEND;
        this.magicNumber = 2;
        this.targetting = TargetCategory.SINGLE_ALLY;
        this.description = "Select an ally. Set their Toughness to "+magicNumber+".";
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
        // Remove existing toughness first
        target.RemoveStatusEffectByName("Toughness");
        // Apply the Toughness status effect
        target.AddStatusEffect(new Toughness(magicNumber, target));
        return true;
    }
    
}