public class Backflip : Action
{

    public Backflip()
    {
        this.name = "Backflip";
        this.actionType = ActionType.DEFEND;
        this.block = 3;
        this.magicNumber = 1;
        this.targetting = TargetCategory.SELF;
        this.description = "Dodge the next attack this turn. Generate "+block+" Block.";
    }


    public override bool useOnce() {
        if (this.owner == null) {
            Console.WriteLine("ERROR: null owner for action '"+this+"'.");
            return false;
        }
        // Apply the Dodge status effect
        this.owner.AddStatusEffect(new Dodging(magicNumber, this.owner));
        // Generate Block.
        Battlefield.addBlock((int)(properties.block*properties.blockMult), this.owner);
        return true;
    }
}