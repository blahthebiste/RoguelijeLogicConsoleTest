public class Purify : Action {

    public Purify() {
        this.name = "Purify";
        this.actionType = ActionType.SPELL;
        this.healing = 6;
        this.hasLimitedUses = true;
        this.uses = 4;
        this.maxUses = this.uses;
        this.targetting = TargetCategory.SINGLE_ANY;
        this.description = "Restore "+healing+" HP. Cleanse ALL debuffs from the target.";
    }

    public override bool useOnTarget(Entity? target) {
        List<StatusEffect> newEffectList = new List<StatusEffect>();
        // Cleanse debuffs
        foreach (StatusEffect eff in target!.EffectList)
        {
            if(!eff.isDebuff)
            {
                newEffectList.Add(eff);
            }
            else
            {
                Console.WriteLine("Cleansed "+eff.name+" from "+target.name+"!");
            }
        }
        target.EffectList = newEffectList;
        // Apply healing
        target!.ReceiveHealing((int)(properties.healing*properties.healingMult));
        return true;
    }
}