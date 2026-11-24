using System;
using System.Collections.Generic;

public class Leveling
{
    private readonly TurnManager turnManager;

    public int experienceGained {get; set;}
    public int experienceForLevel {get; set;}

    public virtual void GainExperience(TurnManager turnManager, Character character)
    {
        turnManager.allCombatants[turnManager.currentCharacter].experience += (5 * character.);
    }
    
    public virtual void LevelUp(TurnManager turnManager)
    {
        
    }
}