public class Foretell : Action {

    public Foretell() {
        this.name = "Foretell";
        this.actionType = ActionType.SPELL;
        this.hasLimitedUses = true;
        this.uses = 3;
        this.maxUses = this.uses;
        this.targetting = TargetCategory.NONE;
        this.description = "Add '"+new Destiny()+"' to your discard pile.";
    }

    public override bool useOnce()
    {
        ActionCard destinyInstance = new Destiny();
        return CardManager.ShuffleCardIntoPile(destinyInstance, "discard");
    }
}