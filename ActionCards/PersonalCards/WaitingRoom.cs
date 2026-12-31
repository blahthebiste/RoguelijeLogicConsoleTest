public class WaitingRoom : ActionCard {

    public WaitingRoom() {
        this.name = this.originalName = "Waiting Room";
        this.description = this.originalDescription = "Perform a rest action. Return this to your hand.";
        this.actionType = ActionType.REST;
    }

    // Return this to hand after use.
    public override bool AfterUse(Entity entityToUseAction, Entity? target, Action hoveredAction)
    {
        CardManager.returnCardToHand(this);
        Console.WriteLine("Waiting Room returns to your hand.");
        return base.AfterUse(entityToUseAction, target, hoveredAction);      
    }
}