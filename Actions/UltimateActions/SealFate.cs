public class SealFate : Action {

    public SealFate() {
        this.name = "Seal Fate";
        this.actionType = ActionType.ULTIMATE;
        this.magicNumber = 99;
        this.hasLimitedUses = true;
        this.uses = 1;
        this.maxUses = this.uses;
        this.targetting = TargetCategory.SINGLE_ENEMY;
        this.description = "Apply "+magicNumber+" Curse. The target can no longer Dodge.";
    }

    public override bool useOnTarget(Entity? target) {
        // Not affected by spell power or charged.
        // Apply the curse to the target.
        target!.AddStatusEffect(new Curse(magicNumber, target));
        target!.AddStatusEffect(new Impeded(magicNumber, target));
        return true;
    }
}