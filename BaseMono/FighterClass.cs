using System;
using System.Collections.Generic;

public class fighter : Character 
{ 
    public fighter (string fighterName)
    {
        //Initial info
        name = fighterName;
        maxHealth = 30;
        currentHealth = maxHealth;
        maxMana = 4;
        currentMana = 0;
        classType = "fighter";
        level = 0;
        experience = 0;
        statPoints = 0;

        //Initial Stats
        strength = 3;
        dexterity = 0;
        constitution = 0;
        intelligence = 0;
        faith = 0;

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

                double staticDamage = 5 * (1 + (strength * 0.05));
                double rolledDamage = staticDamage *(rng.Next(7,14) / 10.0);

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
                currentMana -= 2;

                for (int hit = 0; hit < 2; hit++)
                {
                    double staticDamage = 6 * (1 + (strength * 0.04));
                    double rolledDamage = staticDamage * (rng.Next(7, 14) / 10.0);
                    if (target.currentHealth - rolledDamage >= 0.0)
                        target.currentHealth -= rolledDamage;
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

                ability2CoolDown--;
            }
        }

}