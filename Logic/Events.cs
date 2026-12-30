/* Base class containing all common events.
 * Utilized by entities, items, actions, and status effects.
 * Entities are the only ones who explicitly trigger events;
 * they are responsible for iterating through all of their own
 * actions, items, and status effects, and passing the event triggers on.
 * 
 * Note that each of the afforementioned clases may also have some
 * unique events of their own, handled seperately.
*/

public class Events
{

    public virtual void startOfCombat()
    {//

    }

    public virtual void endOfCombat()
    { // Not used by Enemies, since if combat is over, they are already dead.

    }

    public virtual void startOfRound()
    {// Triggers before start of player turn

    }

    public virtual void startOfTurn()
    {// Enemy start of turn is after player end of turn

    }

    public virtual void endOfTurn()
    {//

    }

    public virtual void endOfRound()
    {//

    }

    // Triggered any time an action is determining whether its targeting is valid.
    // Only called by the entity using the action.
    public virtual ActionProperties ModifyActionProperties(ActionProperties prop)
	{
		return prop;
	}

    // Triggered every time this entity acts, before the action takes place.
    public virtual Action beforeUseAction(Action actionBeingUsed)
    {//
        return actionBeingUsed;
    }

    // Triggered every time this entity acts, after the action resolves.
    public virtual void afterUseAction(Action actionBeingUsed)
    {//
        
    }

    // Triggered every time an opposing entity acts
    public virtual Action onEnemyUsedAction(Action actionBeingUsed)
    {//
        return actionBeingUsed;
    }

    // Triggered every time ANY entity completes, and fully resolves, an action
    public virtual void onActionResolved(Action actionUsed)
    {//
        
    }

    public virtual Attack onAttack(Attack atk)
    {//
        return atk;
    }

    public virtual Attack onReceiveAttack(Attack atk)
    {//
        return atk;
    }

    public virtual int onGainBlock(int block)
    {//
        return block;
    }


    public virtual int onHPChange(int HPdelta)
    {//
        return HPdelta;
    }


    public virtual void onDeath()
    {//

    }
}