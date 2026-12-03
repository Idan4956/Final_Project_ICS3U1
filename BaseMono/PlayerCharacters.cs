using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

public abstract class Character : Combatant
{
    //CoolDown
    public int ability2CoolDown { get; set;}

    //Basic Attacks
    public virtual void basicStrike(Combatant target, Random rng, TurnManager turnManager, Leveling leveling)
    {        
        int missRoll = rng.Next(1, 101);
        int dodgeRoll = rng.Next(1, 101);
        int critRoll = rng.Next(1, 101);

        ability2CoolDown--;

        double staticDamage = 4 * (1 + (this.strength * 0.05));

        double rolledDamage = staticDamage * (rng.Next(7,14) /10.0);
        //Apply crit chance roll and create setup for showing to user
        if (turnManager.allCombatants[turnManager.currentCharacter].missChance < missRoll && turnManager.allCombatants[turnManager.currentCharacter].dodgeChance < dodgeRoll)
        {
            if (turnManager.allCombatants[turnManager.currentCharacter].critChance >= critRoll)
            {
                Trace.WriteLine("Crit Success");
                
                if (target.currentHealth > rolledDamage * 2)
                {
                    target.currentHealth -= rolledDamage * 2;              
                }
                else if (target.currentHealth > 0 && target.currentHealth <= rolledDamage)
                {
                    Character character = (Character) turnManager.allCombatants[turnManager.currentCharacter];
                    leveling.GainExperience(turnManager, character);
                    target.currentHealth = 0.0;
                }
                else
                {
                    target.currentHealth = 0.0;
                }
            }
            else
            {
                if (target.currentHealth > rolledDamage)
                {
                    target.currentHealth -= rolledDamage;              
                }
                else if (target.currentHealth > 0 && target.currentHealth <= rolledDamage)
                {
                    Character character = (Character) turnManager.allCombatants[turnManager.currentCharacter];
                    leveling.GainExperience(turnManager, character);
                    target.currentHealth = 0.0;
                }
                else
                {
                    target.currentHealth = 0.0;
                }
            }
            
        }
        else{                 Trace.WriteLine("Hit Failed"); }
        
        

        turnManager.isTurnDone = true;
        turnManager.advanceTurn();
    }

    public virtual void guard(TurnManager turnManager)
    {
        guardStacks ++;

        turnManager.isTurnDone = true;
        turnManager.advanceTurn();
    }

    public virtual void focus(TurnManager turnManager)
    {
        if (currentMana < maxMana)
        {
            currentMana++;
        }
        turnManager.isTurnDone = true;
        turnManager.advanceTurn();
    }


    //Abilities
    public abstract void useSkillOne(Combatant target, Random rng, TurnManager turnManager, Leveling leveling);
    public abstract void useSkillTwo(IReadOnlyList<Combatant> targets, Combatant target,Random rng, TurnManager turnManager, Leveling leveling);

}