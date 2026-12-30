public class Poison : StatusEffect {


    public Poison(int amount, Entity owner) {
        this.amount = amount;
        this.name = "Poison";
        this.description = "Lose this much HP at the start of each turn until you rest.";
        this.owner = owner;
        this.isDebuff = true;
    }

    // Remove HP at the start of every turn
    public override void startOfTurn() {
        if(this.owner != null){
            Console.WriteLine("Poison saps "+this.amount+" HP from "+this.owner.name+"!");
            this.owner.changeHP(-this.amount);
        }
    }

    // Remove poison when resting
    public override void afterUseAction(Action actionBeingUsed) {
        if(owner != null && actionBeingUsed.actionType == ActionType.REST) {
            owner.RemoveStatusEffectByName(this.name);
        }
    }
}