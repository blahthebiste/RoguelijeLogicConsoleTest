public class Bolster : ActionCard {

    public Bolster() {
        this.name = this.originalName = "Bolster";
        this.description = this.originalDescription = "Perform a defend action. Return this to your hand.";
        this.actionType = ActionType.DEFEND;
    }

    // Return this to hand after use.
    public override bool AfterUse(Entity entityToUseAction, Entity? target, Action hoveredAction)
    {
        CardManager.returnCardToHand(this);
        Console.WriteLine("Bolster returns to your hand.");
        return base.AfterUse(entityToUseAction, target, hoveredAction);      
    }
}