// DEPRECATED; POSITIONING IS LARGELY IGNORED
public class Reposition : ActionCard {

    public Swap swapAction;

    public Reposition() {
        this.name = this.originalName = "Reposition";
        this.description = this.originalDescription = "Perform a skill action, then swap places with an ally.";
        this.actionType = ActionType.SKILL;
        this.swapAction = new Swap();
    }

    public override bool AfterUse(Entity entityToUseAction, Entity? target, Action hoveredAction)
    {
        // Swap places with an ally.
        this.swapAction.owner = hoveredAction.owner;
        swapAction.promptUse();
        return base.BeforeUse(entityToUseAction, target, hoveredAction);        
    }

}