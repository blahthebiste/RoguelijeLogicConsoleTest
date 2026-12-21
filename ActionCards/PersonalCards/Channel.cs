public class Channel : ActionCard {

    public Channel() {
        this.name = this.originalName = "Channel";
        this.description = this.originalDescription = "Regain all Spell uses, then perform a spell action.";
        this.actionType = ActionType.SPELL;
        this.hiddenModifiers.Add(new RefreshUsesMod());
    }


}