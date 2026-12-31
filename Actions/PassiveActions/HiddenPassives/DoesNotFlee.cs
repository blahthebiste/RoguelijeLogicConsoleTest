public class DoesNotFlee : Action {
    
    public DoesNotFlee()
    {
        this.name = "DoesNotFlee";
        this.description = "This entity is immune to effects of piety and Fear.";
        this.actionType = ActionType.PASSIVE;
        this.hiddenAction = true;
    }

    // Code for actual immunities is elsewhere, in the Entity class.
}