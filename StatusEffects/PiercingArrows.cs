public class PiercingArrows : StatusEffect {

    public List<string> AffectedList = Action.SkillsWithDamage;
    public PiercingArrows(int amount, Entity owner) {
        this.amount = amount;
        this.name = "Piercing Arrows";
        this.description = "Next X shots pierce through Block and Toughness.";
        this.owner = owner;
    }


    // New version: only affect actions within the list. Modifies the action in place until it resolves.
    public override Action beforeUseAction(Action actionBeingUsed)
    {
        if(AffectedList.Contains(actionBeingUsed.name))
        {
            actionBeingUsed.ApplyModifierToProperties(new PiercingMod());
            Console.WriteLine("This shot gains piercing!");
            this.Decrease(1); // Wears down by 1
        }
        return actionBeingUsed;
    }

}