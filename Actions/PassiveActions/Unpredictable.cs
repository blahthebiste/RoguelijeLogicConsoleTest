public class Unpredictable : Action
{

    public Unpredictable()
    {
        this.name = "Unpredictable";
        this.actionType = ActionType.PASSIVE;
        this.description = "Actions are chosen randomly.";
    }

    // All actual impact of this passive is hard-coded elsewhere, in the Entity AI code.

}