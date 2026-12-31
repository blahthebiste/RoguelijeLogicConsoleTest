public class ExposingMod : Modifier {
    
    public ExposingMod()
    {
        this.name = "Exposing";
        this.description = "Applies 1 Exposed to the target.";
    }

    public override void useOnTarget(Action act, Entity? target)
    {
        if (target == null)
        {
            Console.WriteLine("ERROR: null target passed to modifier " + this.name + "!");
            return;
        }
        Console.WriteLine("Applying Exposed due to Exposing modifier!");
        target.AddStatusEffect(new Exposed(1, target));
    }
}