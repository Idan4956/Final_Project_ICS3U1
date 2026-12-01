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

    public Leveling()
    {
        experienceNeeded[0] = (int) (20 * Math.Max(rng.NextDouble() * 2, 1));

        for (int i = 1; i < MAXLEVEL; i++)
        {
            experienceNeeded[i] = experienceNeeded[i - 1] * (15 / 10) * (rng.Next(7,13) / 10);
        }
    }
    public virtual void GainExperience(TurnManager turnManager, Character character)
    {
        experienceGained = (int) (5 * currentWave * Math.Max(rng.NextDouble() * 2, 1));
        turnManager.allCombatants[turnManager.currentCharacter].experience += experienceGained;
    }
    
    public virtual void LevelUp(TurnManager turnManager)
    {
        experienceForLevel = experienceNeeded[turnManager.allCombatants[turnManager.currentCharacter].level];
        if (turnManager.allCombatants[turnManager.currentCharacter].experience >= experienceForLevel)
        {
            turnManager.allCombatants[turnManager.currentCharacter].experience -= experienceForLevel;
            turnManager.allCombatants[turnManager.currentCharacter].level++;
        }
    }
}