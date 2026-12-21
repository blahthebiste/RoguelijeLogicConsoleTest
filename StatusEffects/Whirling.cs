public class Whirling : StatusEffect {

    public Whirling(int amount, Entity owner) {
        this.amount = amount;
        this.name = "Whirling";
        this.description = "Next X attacks also hit adjacent targets.";
        this.owner = owner;
    }

    // Hit above and below
    public override ActionProperties ModifyActionProperties(ActionProperties prop)
	{
        prop.hitsAbove = true;
        prop.hitsBelow = true;
		return prop;
	}
    
    // Also hit adjacent targets (above and below)
    public override Attack onAttack(Attack atk) {
        atk.hitsAbove = true;
        atk.hitsBelow = true;
        this.Decrease(1); // Wears down by 1
        return base.onAttack(atk);
    }

}