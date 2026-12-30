public class Dagger : EquipmentItem {

    Stab stabInstance;

    public Dagger()
    {
        this.stabInstance = new Stab();
        this.stabInstance.equippedItem = this; // Still show dagger as equipped
        this.name = "Dagger";
        this.description = "Gain the '" + stabInstance + "' action.";
        this.slot = ActionType.ANY;
        this.tier = 1;
    }

    public override void onEquip() {
        base.onEquip();
        if(this.getOwner() == null) {
            return;
        }
        this.getOwner()!.ActionList.Add(stabInstance);
        this.getOwner()!.assignActionOwnership();
    }


    public override void onUnequip() {
        base.onUnequip();
        this.getOwner()!.ActionList.Remove(stabInstance);
        this.getOwner()!.assignActionOwnership();
    }

}