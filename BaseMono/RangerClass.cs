using System;
using System.Collections.Generic;

public class ranger : Character
{
    public ranger (string rangerName)
    {
        //Initial info
        name = rangerName;
        maxHealth = 30;
        currentHealth = maxHealth;
        maxMana = 4;
        currentMana = 0;
        classType = "ranger";
        level = 0;
        experience = 0;
        statPoints = 0;

        //Initial Stats
        strength = 0;
        dexterity = 3;
        constitution = 0;
        intelligence = 0;
        faith = 0;

        //Cooldown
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
                currentMana--;

                double staticDamage = 5 * (1 + (dexterity * 0.05));
                double rolledDamage = staticDamage *(rng.Next(7,14) / 10.0);
                
                

                int bleedRandomizer = rng.Next(1,21);

                if (bleedRandomizer == 20)
                    target.bleedStacks++;

                if (target.currentHealth > rolledDamage)
                {
                    target.currentHealth -= rolledDamage;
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

        public override void useSkillTwo(IReadOnlyList<Combatant> targets, Combatant target, Random rng, TurnManager turnManager, Leveling leveling)
        {
            if (targets == null || targets.Count == 0)
            {
                return;
            }

            //Start attack logic
            if (currentMana >= 2 && ability2CoolDown <= 0)
            {
                ability2CoolDown--;
                currentMana -= 2;

                for(int targetIndex = 0; targetIndex < targets.Count; targetIndex++)
                {
                    Combatant currentTarget = targets[targetIndex];

                    double staticDamage = 7 * (1 + (dexterity * 0.04));
                    double rolledDamage = staticDamage * (rng.Next(7, 14) / 10.0);

                    if (currentTarget.currentHealth > rolledDamage)
                    {
                        currentTarget.currentHealth -= rolledDamage;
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

                ability2CoolDown = 2;

                turnManager.isTurnDone = true;
                turnManager.advanceTurn();

                ability2CoolDown--;

            }

        }

}