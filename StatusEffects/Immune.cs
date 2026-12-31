public class Immune : StatusEffect {

    
    public Immune(int amount, Entity owner) {
        this.amount = amount;
        this.name = "Immune";
        this.description = "Cannot lose HP for that many turns.";
        this.owner = owner;
    }

    public override int onHPChange(int HPdelta)
    {// If HPdelta is negative, set it to 0
        if(HPdelta < 0) HPdelta = 0;
        return HPdelta;
    }

    // Decrement every turn
    public override void startOfTurn() {
        this.Decrease(1);
    }
}