using System;
using System.Collections.Generic;

public class wizard : Character
{
    public wizard (string wizardName)
    {
        //Initial info
        name = wizardName;
        maxHealth = 30;
        currentHealth = maxHealth;
        maxMana = 4;
        currentMana = 0;
        level = 0;
        experience = 0;
        statPoints = 0;

        //Initial Stats
        strength = 0;
        dexterity = 0;
        constitution = 0;
        intelligence = 3;
        faith = 0;

        //cooldown
        ability2CoolDown = 0;

        //Chances
        dodgeChance = 10;
        critChance = 10;
        missChance = 10;
        
        damageDone = 0;
    }

    //Abilities
        public override void useSkillOne(Combatant target, Random rng, TurnManager turnManager, Leveling leveling)
        {
            
            //Start attack logic
            if (currentMana >= 1)
            {
                ability2CoolDown--;
                currentMana --;

                double staticDamage = 4 * (1 + (intelligence * 0.05));
                double rolledDamage = staticDamage *(rng.Next(7,14) / 10.0);

                if (target.currentHealth > rolledDamage)
                {
                    target.currentHealth -= rolledDamage;

                    target.burnStacks++;
                }
                else if (target.currentHealth > 0 && target.currentHealth - rolledDamage <= 0.0)
                {
                    Character character = (Character) turnManager.allCombatants[turnManager.currentCharacter];
                    leveling.GainExperience(turnManager, character);
                    target.currentHealth = 0;
                }
                else
                {
                    target.currentHealth = 0.0;
                }   

                turnManager.isTurnDone = true;
                turnManager.advanceTurn();
            }
        }

        public override void useSkillTwo(IReadOnlyList<Combatant> targets, Combatant selectedTarget, Random rng, TurnManager turnManager, Leveling leveling)
        {
            if (targets == null || targets.Count == 0)
            {
                return;
            }

            //Start attack logic
            if (currentMana >= 2 && ability2CoolDown <= 0)
            {
                currentMana -= 2;
                for (int targetIndex = 0; targetIndex < targets.Count; targetIndex++)
                {
                    Combatant target = targets[targetIndex];

                    double staticDamage = 2 * (1 + (intelligence * 0.04));
                    double rolledDamage = staticDamage * (rng.Next(7, 14) / 10.0);

                    if (target.currentHealth > rolledDamage)
                    {
                        target.currentHealth -= rolledDamage;
                        target.poisonStacks += 2;
                    }
                    else if (target.currentHealth > 0 && target.currentHealth - rolledDamage <= 0.0)
                    {
                        Character character = (Character) turnManager.allCombatants[turnManager.currentCharacter];
                        leveling.GainExperience(turnManager, character);
                        target.currentHealth = 0;
                    }
                    else
                    {
                        target.currentHealth = 0.0;
                    }
                }
                
                ability2CoolDown = 3;

                turnManager.isTurnDone = true;
                turnManager.advanceTurn();
            }

            ability2CoolDown--;

        }

}