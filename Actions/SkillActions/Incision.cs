public class Incision : Action {

    public Incision() {
        this.name = "Incision";
        this.actionType = ActionType.SKILL;
        this.targetting = TargetCategory.SINGLE_ANY;
        this.magicNumber = 2;
        this.description = "Apply "+magicNumber+" Bleed.";
    }


    public override bool useOnTarget(Entity? target) {
        // Apply the Bleed status effect
        target!.AddStatusEffect(new Bleed(magicNumber, target));
        return true;
    }
}