// Both player characters and enemies extend from this class
public class Entity : Events
{
    public string name = "Missing entity name!";
    public string description = "Missing entity description!";
    public int maxHP = 1;
    public bool hostile = true; // Whether the entity appears on the Enemy side of the battlefield, or player side
    public bool playerControlled = false; // Whether the entity requires the player to play action cards to get them to act
    public int currentHP = 1;
    public bool exhausted = false;
    public bool hasDied = false;


    public List<Action> ActionList = new List<Action>(); // Equipment is tied to actions.
    public List<Action> ActionListMinusPassives = new List<Action>(); // Used for enemies determining what action to use next
    public List<StatusEffect> EffectList = new List<StatusEffect>(); // All status effects currently on the entity.
    public Action? previousAction = null;
    public Action? nextAction = null;

    // For non-player controlled entities only:
    // Tracks what the entity is about to do each turn.
    // For most enemies, just increments by 1 until it hits a usable action each turn.
    public int nextActionIndex = 0;

    // For non-player controlled entities only:
    public Entity? nextTarget; // The next entity that will be targeted. Can be null for actions that do not require a target

    public bool fleeing = false;

    public bool isInanimate = false;

    public Action idle = new Idle();

    public string? master; // Used by minions

    // Default constuctor
    public Entity()
    {

    }

    // Full constructor
    public Entity(string name, int maxHP, bool hostile, bool playerControlled)
    {
        this.name = name;
        this.maxHP = maxHP;
        this.hostile = hostile;
        this.playerControlled = playerControlled;
        currentHP = maxHP;
        exhausted = false;
        idle.owner = this;
    }

    // Constructor from data
    public Entity(string characterID)
    {
        EntityData? data = DataRegistry.CharacterData.getEntityDataByName(characterID);
        if (data == null)
        {
            Console.WriteLine("Could not generate entity; ID not found.");
            return;
        }
        foreach (string actionName in data.ActionList)
        {
            Action? newAction = DataRegistry.ActionData.getActionByName(actionName);
            if (newAction == null)
            {
                Console.WriteLine("Could not generate entity; action not found.");
                return;
            }
            ActionList.Add(newAction);
        }
        idle.owner = this;
        name = data.Name;
        description = data.Description;
        maxHP = data.HP;
        exhausted = false;
        currentHP = maxHP;
        master = data.Master;
        assignActionOwnership();
        idle.owner = this;
    }

    // Prints out full details about the entity
    public override string ToString()
    {
        string str = name + " -- " + description;
        str += "\nHP: " + currentHP + "/" + maxHP;
        str = str + "\nActions:";
        for (int i = 0; i < ActionList.Count; i++)
        {
            Action action = ActionList[i];
            str += "\n\t";
            str += action.ToString();
        }
        return str;
    }

    public bool isAlive()
    { // Inanimates are always considered dead
        return !isInanimate && currentHP > 0;
    }


    // Fills in the 'owner' field for all actions in the ActionList to be this entity.
    // Updates ActionListMinusPassives.
    public void assignActionOwnership()
    {
        ActionListMinusPassives = new List<Action>();
        foreach (Action act in ActionList)
        {
            act.owner = this;
            if (act.actionType != ActionType.PASSIVE)
            { // Assign ActionListMinusPassives:
                ActionListMinusPassives.Add(act);
            }
        }
        // Just to be sure...
        idle.owner = this;
    }

    // Should always be used instead of direct HP operations
    public void changeHP(int delta)
    {
        delta = onHPChange(delta);
        currentHP += delta;
        if (currentHP > maxHP) currentHP = maxHP; // Cap healing
    }

    // Should always be used instead of direct max HP operations
    // No events associated with changes to max HP for now.
    public void changeMaxHP(int delta)
    {
        maxHP += delta;
        if (currentHP > maxHP) currentHP = maxHP; // Cap healing
    }

    public virtual void ReceiveHealing(int healing)
    {
        Console.WriteLine(name + " was healed for " + healing + " HP.");
        changeHP(healing);
    }


    // Determines whether an entity has the given item equipped (slot irrelevant)
    public bool hasItem(EquipmentItem item)
    {
        foreach (Action act in ActionList)
        {
            if (act.equippedItem != null && act.equippedItem.name == item.name)
            {
                return true;
            }
        }
        return false;
    }


    public virtual void AddStatusEffect(StatusEffect newEffect)
    {
        if (this.hasItem(new Grog()) && newEffect.isDebuff && newEffect.amount > 0)
        {
            Console.WriteLine("Grog reduced incoming " + newEffect.name + "!");
            newEffect.amount -= 1;
        }
        string newEffectName = newEffect.name;
        Console.WriteLine(name + " gained new effect: " + newEffectName + " with value " + newEffect.amount + ".");
        foreach (StatusEffect existingEffect in EffectList)
        {
            string existingEffectName = existingEffect.name;
            //Console.WriteLine("Comparing to '"+existingEffectName+"'...");
            if (existingEffectName == newEffectName)
            {
                // If the entity already has the effect, just add to it
                existingEffect.amount += newEffect.amount;
                existingEffect.onAmountChanged(newEffect.amount);
                return;
            }
        }
        // Entity does not have this effect, add it
        EffectList.Add(newEffect);
        newEffect.onApplied();
    }

    // Bool value is whether the effect was successfully removed
    public virtual bool RemoveStatusEffectByName(string effectName)
    {
        Console.WriteLine("Removing effect named '" + effectName + "'.");
        foreach (StatusEffect existingEffect in EffectList.ToList())
        {
            string existingEffectName = existingEffect.name;
            //Console.WriteLine("Comparing to '"+existingEffectName+"'...");
            if (existingEffectName == effectName)
            {
                // If the entity has the effect, remove it
                existingEffect.onRemoved();
                EffectList.Remove(existingEffect);
                return true;
            }
        }
        // Entity does not have this effect, return false
        return false;
    }

    // Returns a reference to the status effect object, if it exists.
    // Otherwise returns null.
    public StatusEffect? GetStatusEffect(string effectName)
    {
        foreach (StatusEffect existingEffect in EffectList)
        {
            string existingEffectName = existingEffect.name;
            //Console.WriteLine("Comparing to '"+existingEffectName+"'...");
            if (existingEffectName == effectName)
            {
                return existingEffect;
            }
        }
        return null;
    }

    public bool HasStatusEffect(string effectName)
    {
        foreach (StatusEffect existingEffect in EffectList)
        {
            string existingEffectName = existingEffect.name;
            //Console.WriteLine("Comparing to '"+existingEffectName+"'...");
            if (existingEffectName == effectName)
            {
                return true;
            }
        }
        return false;
    }

    // Check the entity's ActionList for the named passive
    public bool HasPassive(string passiveName)
    {
        foreach (Action act in ActionList)
        {
            string actName = act.name;
            if (passiveName == actName)
            {
                return true;
            }
        }
        return false;
    }

    // Kill this entity and remove it from combat.
    public virtual void die()
    {
        // Trigger events for death
        onDeath();
        if (Battlefield.PlayerSide.Contains(this))
        {
            Battlefield.DeadHeroes.Add(this);
        }
        else if (Battlefield.EnemySide.Contains(this))
        {
            Battlefield.DeadEnemies.Add(this);
        }
        Battlefield.RemoveEntity(this);
    }

    // Don't kill this entity, but do remove it from combat.
    public void flee()
    {
        // Does not trigger events for death
        Console.WriteLine(this.name + " has exited combat!");
        Battlefield.RemoveEntity(this);
    }


    public int getIndex()
    {
        if(hostile)
        {
            return Battlefield.EnemySide.IndexOf(this);
        }
        else
        {
            return Battlefield.PlayerSide.IndexOf(this);
        }
    }

    //=========================== AI ===========================
    //===
    //===
    //===

    // Selects the next action and target automatically.
    // Should never be called for a playerControlled character.
    public void prepareTurn()
    {
        if (playerControlled)
        {
            Console.WriteLine("ERROR: entity is under player control, and should not be preparing their turn!");
            return;
        }
        // Loop through actions until we find a usable one
        for (int failedActions = 0; failedActions < ActionListMinusPassives.Count; failedActions++)
        {
            // Some actions do not require a target, but still need to be checked for usability:
            if (!getNextAction().requiresTarget() && getNextAction().canUse(null))
            {
                nextAction = getNextAction();
                setNextTarget(null);
                return;
            }
            // For actions that do require a target, validate that we can find a valid target:
            Entity? chosenTarget = chooseNextTarget(getNextAction());
            if (chosenTarget != null)
            {
                nextAction = getNextAction();
                setNextTarget(chosenTarget);
                return;
            }
            // That action could not find a valid target. Move onto the next.
            decideNextActionIndex();
        }
        // Every non-passive action was unable to find a valid target. Skip turn
        Console.WriteLine(this.name+" has no usable actions!");
        setNextTarget(null);
        nextAction = idle;
    }

    // Entity takes its turn. This involves using their action, and then selecting the next one.
    // Many enemies/summons will override this
    // Should never be called for a playerControlled character.
    public void takeTurn()
    {
        if(nextAction == null && !exhausted)
        {
            Console.WriteLine("ERROR: null nextAction!");
            return;
        }
        if (playerControlled)
        {
            Console.WriteLine("ERROR: entity is under player control, and should not automatically take their turn!");
            return;
        }
		// If owner is exhausted, they cannot act
		if(nextAction != null && exhausted && !nextAction.freeAction) {
            Console.WriteLine(name+" cannot act, for they are exhausted!");
            return;
		}
		if(nextAction == null && exhausted) {
            Console.WriteLine(name+" cannot act, for they are exhausted!");
            return;
		}
        if(nextAction == null)
        {
            Console.WriteLine("ERROR: null nextAction!");
            return;
        }
        nextAction.use(nextTarget, null); // Null modifier, entities outside of player control don't use cards
        Battlefield.TriggerOnActionResolved(getNextAction()); // Post-Resolve events for AI actions
        nextAction = null;
        decideNextActionIndex();
        Thread.Sleep(500); // Add a delay when an entity finishes its turn.
    }

    // Figures out who the given action should target.
    // Selects a random target index from the appropriate side of combat.
    // If no valid target could be found, returns null.
    // If the entity has no actions, or their next action does not require a target, returns null.
    // Should never be called for a playerControlled character.
    public Entity? chooseNextTarget(Action act)
    {
        if (playerControlled)
        {
            Console.WriteLine("ERROR: entity is under player control, and should not be automatically selecting targets!");
            return null;
        }
        // Get random order for targetting priority:
        List<int> targetPriorityList = new List<int>();
        switch (act.targetting)
        {
            case TargetCategory.DEAD_ENEMY:
                if (hostile)
                {
                    for (int i = 0; i < Battlefield.DeadHeroes.Count; i++)
                    {
                        targetPriorityList.Add(i);
                    }
                    CurrentRun.Shuffle(targetPriorityList);
                    foreach (int targetIndex in targetPriorityList)
                    {
                        // Try each target in order.
                        if (act.canUse(Battlefield.DeadHeroes[targetIndex]))
                        {
                            Console.WriteLine("Action " + act + " can be used on " + Battlefield.DeadHeroes[targetIndex].name + "!");
                            return Battlefield.DeadHeroes[targetIndex];
                        }
                    }
                }
                else
                { // If the entity is on the player's side:
                    for (int i = 0; i < Battlefield.DeadEnemies.Count; i++)
                    {
                        targetPriorityList.Add(i);
                    }
                    CurrentRun.Shuffle(targetPriorityList);
                    foreach (int targetIndex in targetPriorityList)
                    {
                        // Try each target in order.
                        if (act.canUse(Battlefield.DeadEnemies[targetIndex]))
                        {
                            Console.WriteLine("Action " + act + " can be used on " + Battlefield.DeadEnemies[targetIndex].name + "!");
                            return Battlefield.DeadEnemies[targetIndex];
                        }
                    }
                }                
                Console.WriteLine("Action has no valid targets.");
                return null;
            case TargetCategory.DEAD_ALLY:
                if (hostile)
                {
                    for (int i = 0; i < Battlefield.DeadEnemies.Count; i++)
                    {
                        targetPriorityList.Add(i);
                    }
                    CurrentRun.Shuffle(targetPriorityList);
                    foreach (int targetIndex in targetPriorityList)
                    {
                        // Try each target in order.
                        if (act.canUse(Battlefield.DeadEnemies[targetIndex]))
                        {
                            Console.WriteLine("Action " + act + " can be used on " + Battlefield.DeadEnemies[targetIndex].name + "!");
                            return Battlefield.DeadEnemies[targetIndex];
                        }
                    }
                }
                else
                { // If the entity is on the player's side:
                    for (int i = 0; i < Battlefield.DeadHeroes.Count; i++)
                    {
                        targetPriorityList.Add(i);
                    }
                    CurrentRun.Shuffle(targetPriorityList);
                    foreach (int targetIndex in targetPriorityList)
                    {
                        // Try each target in order.
                        if (act.canUse(Battlefield.DeadHeroes[targetIndex]))
                        {
                            Console.WriteLine("Action " + act + " can be used on " + Battlefield.DeadHeroes[targetIndex].name + "!");
                            return Battlefield.DeadHeroes[targetIndex];
                        }
                    }
                }                
                Console.WriteLine("Action has no valid targets.");
                return null;
            case TargetCategory.SINGLE_ENEMY:
                if (hostile)
                {
                    for (int i = 0; i < Battlefield.PlayerSide.Count; i++)
                    {
                        targetPriorityList.Add(i);
                    }
                    CurrentRun.Shuffle(targetPriorityList);
                    foreach (int targetIndex in targetPriorityList)
                    {
                        // Try each target in order.
                        if (act.canUse(Battlefield.PlayerSide[targetIndex]))
                        {
                            Console.WriteLine("Action " + act + " can be used on " + Battlefield.PlayerSide[targetIndex].name + "!");
                            return Battlefield.PlayerSide[targetIndex];
                        }
                    }
                }
                else
                { // If the entity is on the player's side:
                    for (int i = 0; i < Battlefield.EnemySide.Count; i++)
                    {
                        targetPriorityList.Add(i);
                    }
                    CurrentRun.Shuffle(targetPriorityList);
                    foreach (int targetIndex in targetPriorityList)
                    {
                        // Try each target in order.
                        if (act.canUse(Battlefield.EnemySide[targetIndex]))
                        {
                            Console.WriteLine("Action " + act + " can be used on " + Battlefield.EnemySide[targetIndex].name + "!");
                            return Battlefield.EnemySide[targetIndex];
                        }
                    }
                }
                Console.WriteLine("Action has no valid targets.");
                return null;
            case TargetCategory.SINGLE_ALLY:
                if (hostile)
                {
                    for (int i = 0; i < Battlefield.EnemySide.Count; i++)
                    {
                        targetPriorityList.Add(i);
                    }
                    CurrentRun.Shuffle(targetPriorityList);
                    foreach (int targetIndex in targetPriorityList)
                    {
                        // Try each target in order.
                        if (act.canUse(Battlefield.EnemySide[targetIndex]))
                        {
                            Console.WriteLine("Action " + act + " can be used on " + Battlefield.EnemySide[targetIndex].name + "!");
                            return Battlefield.EnemySide[targetIndex];
                        }
                    }
                }
                else
                { // If the entity is on the player's side:
                    for (int i = 0; i < Battlefield.PlayerSide.Count; i++)
                    {
                        targetPriorityList.Add(i);
                    }
                    CurrentRun.Shuffle(targetPriorityList);
                    foreach (int targetIndex in targetPriorityList)
                    {
                        // Try each target in order.
                        if (act.canUse(Battlefield.PlayerSide[targetIndex]))
                        {
                            Console.WriteLine("Action " + act + " can be used on " + Battlefield.PlayerSide[targetIndex].name + "!");
                            return Battlefield.PlayerSide[targetIndex];
                        }
                    }
                }

                Console.WriteLine("Action has no valid targets.");
                return null;
            default:
                //Console.WriteLine("Next action does not use targeting.");
                return null;
        }
    }

    // Set the nextTarget object.
    // Can be null for actions that do not require a target.
    public void setNextTarget(Entity? target)
    {
        nextTarget = target;
    }


    // Returns the currently selected next target.
    public Entity? getNextTarget()
    {
        return nextTarget;
    }

    // Returns the name of the currently selected next target,
    // or 'None' for actions that do not have a target.
    public string getNextTargetName()
    {
        if (nextTarget == null)
        {
            return "None";
        }
        return nextTarget.name;
    }

    public Action getNextAction()
    {
        if (ActionListMinusPassives.Count < 1)
        {
            //Console.WriteLine("ERROR: action list of "+getNextTargetName()+" was empty! Returning Idle for next action");
            return idle;
        }
        if(nextAction == null)
        { // If not assigned, fetch it based on index
            return ActionListMinusPassives[nextActionIndex];
        }
        // If nextActon was already assigned, just return it
        return nextAction;
    }

    public void decideNextActionIndex()
    {
        if(HasPassive("Unpredictable"))
        {
            int numPossibleActions = 0;
            Entity? chosenTarget = null;
            // Filter out actions that cannot be used:
            foreach (Action act in ActionListMinusPassives.ToList())
            {
                // Some actions do not require a target, but still need to be checked for usability:
                if (!act.requiresTarget() && act.canUse(null))
                {
                    numPossibleActions++;
                    continue;
                }
                // For actions that do require a target, validate that we can find a valid target:
                if (!playerControlled)
                {
                    chosenTarget = chooseNextTarget(act);
                    if (chosenTarget != null)
                    {
                        numPossibleActions++;
                        continue;
                    }
                }
                else
                { // Player chooses target anyway.
                    numPossibleActions++;
                    continue;
                }            
                // That action could not find a valid target. Move onto the next.
            }
            if (numPossibleActions < 1) {
                Console.WriteLine("Random Action selection could not find a valid action to use.");
                return;
            }
            // Pick a random one:
            nextActionIndex = CurrentRun.rng.Next(0,numPossibleActions);
        }
        else
        { // Normal enemies simply go down the list to the next action
            nextActionIndex++;
            if (nextActionIndex >= ActionListMinusPassives.Count)
            {
                nextActionIndex = 0;
            }
        }
    }

    //===
    //===
    //===
    //=========================== END AI ===========================

    //============================ EVENTS ============================
    //===
    //===
    //===

    // Entities are responsible for passing on events to their actions, items, and statuses.
    public override void startOfCombat()
    {
        hasDied = false; // Reset condition
        foreach (StatusEffect effect in EffectList.ToList())
        {
            effect.startOfCombat();
        }
        foreach (Action action in ActionList.ToList())
        {
            action.startOfCombat();
            if (action.equippedItem != null)
            {
                action.equippedItem.startOfCombat();
            }
        }
    }

    public override void endOfCombat()
    {
        foreach (StatusEffect effect in EffectList.ToList())
        {
            effect.endOfCombat();
        }
        foreach (Action action in ActionList.ToList())
        {
            action.endOfCombat();
            if (action.equippedItem != null)
            {
                action.equippedItem.endOfCombat();
            }
        }

    }

    public override void startOfRound()
    {
        foreach (StatusEffect effect in EffectList.ToList())
        {
            effect.startOfRound();
        }
        foreach (Action action in ActionList.ToList())
        {
            action.startOfRound();
            if (action.equippedItem != null)
            {
                action.equippedItem.startOfRound();
            }
        }
        exhausted = false;
        if (!playerControlled)
        {
            prepareTurn();
        }
    }
    public override void startOfTurn()
    {
        foreach (StatusEffect effect in EffectList.ToList())
        {
            effect.startOfTurn();
        }
        assignActionOwnership(); // Update action list
        foreach (Action action in ActionList.ToList())
        {
            action.startOfTurn();
            if (action.equippedItem != null)
            {
                action.equippedItem.startOfTurn();
            }
        }
        // Skip piety check if entity does not flee, or is inanimate:
        if(HasPassive("DoesNotFlee") || isInanimate)
        {
            return;
        }
        if (hostile)
        {
            // Check hero side for Piety, leave peacefully if HP < max piety
            foreach (Entity hero in Battlefield.PlayerSide)
            {
                if (hero != null && hero.HasStatusEffect("Piety") && hero.GetStatusEffect("Piety")!.amount >= currentHP)
                {
                    Console.WriteLine(hero.name + " is too pious! " + name + " leaves combat peacefully.");
                    fleeing = true;
                    return;
                }
            }
        }
        else
        {
            // Check enemy side for Piety, leave peacefully if HP < max piety
            foreach (Entity enemy in Battlefield.EnemySide)
            {
                if (enemy != null && enemy.HasStatusEffect("Piety") && enemy.GetStatusEffect("Piety")!.amount >= currentHP)
                {
                    Console.WriteLine(enemy.name + " is too pious! " + name + " leaves combat peacefully.");
                    fleeing = true;
                    return;
                }
            }
        }
    }

    public override void endOfTurn()
    {
        foreach (StatusEffect effect in EffectList.ToList())
        {
            effect.endOfTurn();
        }
        foreach (Action action in ActionList.ToList())
        {
            action.endOfTurn();
            if (action.equippedItem != null)
            {
                action.equippedItem.endOfTurn();
            }
        }
    }
    public override void endOfRound()
    {
        foreach (StatusEffect effect in EffectList.ToList())
        {
            effect.endOfRound();
        }
        foreach (Action action in ActionList.ToList())
        {
            action.endOfRound();
            if (action.equippedItem != null)
            {
                action.equippedItem.endOfRound();
            }
        }
    }

    // Triggered every time an entity acts
    public override Action beforeUseAction(Action actionBeingUsed)
    {
        // "Used action" event for all status effects on the entity
        foreach (StatusEffect eff in EffectList.ToList())
        {
            actionBeingUsed = eff.beforeUseAction(actionBeingUsed);
        }
        // "Used action" event for all actions and items on the entity
        foreach (Action act in ActionList.ToList())
        {
            act.beforeUseAction(actionBeingUsed);
            if (act.equippedItem != null)
            {
                actionBeingUsed = act.equippedItem.beforeUseAction(actionBeingUsed);
            }
        }
        return actionBeingUsed;
    }

    // Triggered every time an entity acts
    public override void afterUseAction(Action actionBeingUsed)
    {
        // "Used action" event for all status effects on the entity
        foreach (StatusEffect eff in EffectList.ToList())
        {
            eff.afterUseAction(actionBeingUsed);
        }
        // "Used action" event for all actions and items on the entity
        foreach (Action act in ActionList.ToList())
        {
            act.afterUseAction(actionBeingUsed);
            if (act.equippedItem != null)
            {
                act.equippedItem.afterUseAction(actionBeingUsed);
                if (act == actionBeingUsed)
                {
                    // "Used action" event for the item equipped to the action
                    act.equippedItem.onUseEquippedAction(actionBeingUsed);
                }
            }
        }
    }

    // Triggered every time an opposing entity acts
    public override Action onEnemyUsedAction(Action actionBeingUsed)
    {
        // "Used action" event for all status effects on the entity
        foreach (StatusEffect eff in EffectList.ToList())
        {
            actionBeingUsed = eff.onEnemyUsedAction(actionBeingUsed);
        }
        // "Used action" event for all actions and items on the entity
        foreach (Action act in ActionList.ToList())
        {
            act.onEnemyUsedAction(actionBeingUsed);
            if (act.equippedItem != null)
            {
                actionBeingUsed = act.equippedItem.onEnemyUsedAction(actionBeingUsed);
            }
        }
        return actionBeingUsed;
    }

    // Triggered after any entity acts
    public override void onActionResolved(Action actionUsed)
    {
        // "onActionResolved" event for all status effects on the entity
        foreach (StatusEffect eff in EffectList.ToList())
        {
            eff.onActionResolved(actionUsed);
        }
        // "onActionResolved" event for all actions and items on the entity
        foreach (Action act in ActionList.ToList())
        {
            act.onActionResolved(actionUsed);
            if (act.equippedItem != null)
            {
                act.equippedItem.onActionResolved(actionUsed);
            }
        }
    }

    public override Attack onAttack(Attack atk)
    {
        foreach (StatusEffect effect in EffectList.ToList())
        {
            atk = effect.onAttack(atk);
        }
        foreach (Action action in ActionList.ToList())
        {
            atk = action.onAttack(atk);
            if (action.equippedItem != null)
            {
                atk = action.equippedItem.onAttack(atk);
            }
        }
        return atk;
    }

    public override Attack onReceiveAttack(Attack atk)
    {
        foreach (StatusEffect effect in EffectList.ToList().ToList())
        {
            atk = effect.onReceiveAttack(atk); // Handle events
        }
        foreach (Action action in ActionList.ToList().ToList())
        {
            atk = action.onReceiveAttack(atk);
            if (action.equippedItem != null)
            {
                atk = action.equippedItem.onReceiveAttack(atk);
            }
        }
        if(!atk.ignoresBlock)
        {
            int blockedDamage = 0;
            if (!hostile && Battlefield.playerBlock > 0)
            {
                blockedDamage = Math.Min(atk.damage, Battlefield.playerBlock);
                Battlefield.playerBlock -= blockedDamage;
            }
            else if (hostile && Battlefield.enemyBlock > 0)
            {
                blockedDamage = Math.Min(atk.damage, Battlefield.enemyBlock);
                Battlefield.enemyBlock -= blockedDamage;
            }
            if (blockedDamage > 0)
            {
                Console.WriteLine(blockedDamage + " damage was blocked.");
                atk.damage -= blockedDamage;
            }
        }
        changeHP(-atk.damage);
        Console.WriteLine(name + "("+this.getIndex()+") was hit for " + atk.damage + " damage. Remaining HP: "+this.currentHP);
        return atk;
    }

    public override int onGainBlock(int block)
    {
        foreach (StatusEffect effect in EffectList.ToList())
        {
            block = effect.onGainBlock(block); // Handle events
        }
        foreach (Action action in ActionList.ToList())
        {
            block = action.onGainBlock(block);
            if (action.equippedItem != null)
            {
                block = action.equippedItem.onGainBlock(block);
            }
        }
        return block;
    }

    public override int onHPChange(int HPdelta)
    {
        foreach (StatusEffect effect in EffectList.ToList())
        {
            HPdelta = effect.onHPChange(HPdelta); // Handle events
        }
        foreach (Action action in ActionList.ToList())
        {
            HPdelta = action.onHPChange(HPdelta);
            if (action.equippedItem != null)
            {
                HPdelta = action.equippedItem.onHPChange(HPdelta);
            }
        }
        return HPdelta;
    }

    public override void onDeath()
    {
        // Can NEVER trigger more than once, unless the entity has been revived.
        if(hasDied)
        {
            // Console.WriteLine("DEBUG: skipping onDeath for "+this.name+"("+getIndex()+") (already triggered)");
            return;
        }
        // Console.WriteLine("DEBUG: onDeath for "+this.name+"("+getIndex()+")");  
        hasDied = true;
        foreach (StatusEffect effect in EffectList.ToList())
        {
            effect.onDeath();
        }
        foreach (Action action in ActionList.ToList())
        {
            action.onDeath();
            if (action.equippedItem != null)
            {
                action.equippedItem.onDeath();
            }
        }
        Console.WriteLine(name + "("+getIndex()+") has been slain!");
        Thread.Sleep(1000); // Add a delay when something dies.
    }

    //===
    //===
    //===
    //=========================== END EVENTS ===========================
}