using System;
using System.Collections.Generic;
using System.Transactions;

public class Leveling
{
    static readonly Random rng = new Random();

    const int MAXLEVEL = 20;

    public int currentWave {get; set;}

    public int experienceGained {get; set;}
    public int experienceForLevel {get; set;}
    
    public int [] experienceNeeded = new int [MAXLEVEL];

    public int statPoints = 0;

    public Leveling()
    {
        experienceNeeded[0] = (int) Math.Max(20 * rng.NextDouble() * 2, 10);

        for (int i = 1; i < MAXLEVEL; i++)
        {
            experienceNeeded[i] = experienceNeeded[i - 1] * (int) (1.5 * (rng.Next(7,13) / 10.0));
        }
    }
    public virtual void GainExperience(TurnManager turnManager, Character character)
    {
        experienceGained = (int) Math.Max(5 * currentWave * rng.NextDouble() * 4, 1);
        turnManager.allCombatants[turnManager.currentCharacter].experience += experienceGained;
    }
    
    public virtual void LevelUp(TurnManager turnManager)
    {
        //Why does the level auto go to 20?
        
        experienceForLevel = experienceNeeded[turnManager.allCombatants[turnManager.currentCharacter].level];
        if (turnManager.allCombatants[turnManager.currentCharacter].experience >= experienceForLevel)
        {
            turnManager.allCombatants[turnManager.currentCharacter].experience -= experienceForLevel;
            turnManager.allCombatants[turnManager.currentCharacter].level++;

            turnManager.allCombatants[turnManager.currentCharacter].statPoints += 3;
        }
    }
}