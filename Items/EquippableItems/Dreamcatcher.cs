public class Dreamcatcher : EquipmentItem {


    public Dreamcatcher()
    {
        this.name = "Dreamcatcher";
        this.description = "Your Rest action also removes all debuffs.";
        this.slot = ActionType.REST;
        this.tier = 1;
    }

    // Triggers after the action that the item is equipped to is used successfully
    public override Action onUseEquippedAction(Action actionBeingUsed) {
        if(this.getOwner() != null) {
            List<StatusEffect> newEffectList = new List<StatusEffect>();
            foreach(StatusEffect eff in this.getOwner()!.EffectList) {
                if(!eff.isDebuff) {
                    newEffectList.Add(eff);
                }
            }
            this.getOwner()!.EffectList = newEffectList;
            Console.WriteLine("Dreamcatcher purged all debuffs!");
        }
        return actionBeingUsed;
    }
}