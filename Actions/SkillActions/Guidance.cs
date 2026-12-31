public class Guidance : Action {

    public Guidance() {
        this.name = "Guidance";
        this.actionType = ActionType.SKILL;
        this.targetting = TargetCategory.NONE;
        this.description = "Choose a card to draw from your draw pile.";
    }

    public override bool useOnce() {
        Console.WriteLine(this.description);
        return CardManager.RetrieveCardFromDrawPile();
    }
}