public class Wisdom : ActionCard {

    public Wisdom() {
        this.name = this.originalName = "Wisdom";
        this.description = this.originalDescription = "Perform a spell action, then refresh an ally.";
        this.actionType = ActionType.SPELL;
    }

    public override bool AfterUse(Entity entityToUseAction, Entity? target, Action hoveredAction)
    {   
        // Refresh an ally
        List<Entity> validAllies = new List<Entity>();
        // Compile a list of exhausted allies
        foreach(Entity ent in Battlefield.PlayerSide)
        {
            if(ent.exhausted)
            {
                validAllies.Add(ent);
            }
        }
        if(validAllies == null || validAllies.Count < 1) {
            Console.WriteLine("No exhausted allies to refresh.");
            return base.BeforeUse(entityToUseAction, target, hoveredAction);
        }
        // Only 1 option, do it automatically
        if(validAllies.Count == 1)
        {
            validAllies[0].exhausted = false;
            Console.WriteLine(validAllies[0].name+" has been refreshed!");
            return base.BeforeUse(entityToUseAction, target, hoveredAction);
        }
        // Prompt the player to choose one
        while (true)
        {
            Console.WriteLine("Choose an ally to refresh, by entering its number:\n");
            for(int i = 0; i < validAllies.Count; i++) {
                Console.WriteLine("\t["+(i+1)+"] " + validAllies[i].name);
            }            
            Console.WriteLine("");
            Console.Write("\n> ");
            string? cmd2 = Console.ReadLine();
            if (cmd2 == null) continue;
            if (int.TryParse(cmd2.ToLower().Trim(), out int allySelection))
            {
                // If they entered a valid number for ally selection, refresh them:
                if (allySelection <= validAllies.Count && allySelection > 0)
                {
                    validAllies[allySelection - 1].exhausted = false;
                    Console.WriteLine(validAllies[allySelection - 1].name+" has been refreshed!");
                    return base.BeforeUse(entityToUseAction, target, hoveredAction);
                }
                else
                {
                    Console.WriteLine("Must enter a number between 1 and "+validAllies.Count+".\n");
                }
            }
            else
            {
                Console.WriteLine("Must enter a number between 1 and "+validAllies.Count+".\n");
            }
        }
    }

}