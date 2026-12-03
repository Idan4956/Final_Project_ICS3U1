using System;
using System.Linq;
using System.Transactions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class Inventory
{
    public const int TOTALABILITIES = 3;

    Texture2D statsBG;
    Texture2D abilitiesBG;

    Vector2 statsBGLoc;
    Vector2 abilitiesBGLoc;

    
    //closed, hover, Open
    Texture2D [] statsTabImg = new Texture2D [3];
    Texture2D [] abilitiesTabImg = new Texture2D [3];

    //Closed, Hover, Locked, Open
    Texture2D [] abilityEntryImg = new Texture2D [4];

    //Available, Hover, Unavailable
    Texture2D [] minusBtnImg = new Texture2D [3];
    Texture2D [] plusBtnImg = new Texture2D [3];

    Rectangle abilitiesTabRec;
    Rectangle statsTabRec;

    Rectangle [] abilityEntry = new Rectangle [TOTALABILITIES];

    //strength, constitution, intelligence, faith, dexterity
    Rectangle [] statsMinusBtnRec = new Rectangle [5];
    Rectangle [] statsPlusBtnRec = new Rectangle [5];

    Vector2 [] statValueLoc = new Vector2 [5];
    String [] statValue = new string [] {"0","0","0","0","0"};

    string statPointsText = "0";

    Vector2 statPointsLoc;

    bool statsTabOpen = true;

    public void LoadContent(ContentManager Content, SpriteFont font)
    {
        statsBG = Content.Load<Texture2D>("Images/BackGrounds/StatsBG");
        abilitiesBG = Content.Load<Texture2D>("Images/BackGrounds/AbilitiesBG");

        statsTabImg[0] = Content.Load<Texture2D>("Images/Sprites/StatsTabClosed");
        statsTabImg[1] = Content.Load<Texture2D>("Images/Sprites/StatsTabHover");
        statsTabImg[2] = Content.Load<Texture2D>("Images/Sprites/StatsTabOpen");

        abilitiesTabImg[0] = Content.Load<Texture2D>("Images/Sprites/AbilitiesTabClosed");
        abilitiesTabImg[1] = Content.Load<Texture2D>("Images/Sprites/AbilitiesTabHover");
        abilitiesTabImg[2] = Content.Load<Texture2D>("Images/Sprites/AbilitiesTabOpen");

        abilityEntryImg[0] = Content.Load<Texture2D>("Images/Sprites/AbilityEntry");
        abilityEntryImg[1] = Content.Load<Texture2D>("Images/Sprites/AbilityEntryHover");
        abilityEntryImg[2] = Content.Load<Texture2D>("Images/Sprites/AbilityEntryLocked");
        abilityEntryImg[3] = Content.Load<Texture2D>("Images/Sprites/AbilityEntryOpen");

        minusBtnImg[0] = Content.Load<Texture2D>("Images/Sprites/MinusBtnAvailable");
        minusBtnImg[1] = Content.Load<Texture2D>("Images/Sprites/MinusBtnHover");
        minusBtnImg[2] = Content.Load<Texture2D>("Images/Sprites/MinusBtnUnavailable");

        plusBtnImg[0] = Content.Load<Texture2D>("Images/Sprites/PlusBtnAvailable");
        plusBtnImg[1] = Content.Load<Texture2D>("Images/Sprites/PlusBtnHover");
        plusBtnImg[2] = Content.Load<Texture2D>("Images/Sprites/PlusBtnUnavailable");

        statsBGLoc = new Vector2(0,0);
        abilitiesBGLoc = new Vector2(0,0);

        statPointsLoc = new Vector2(1012, 230);

        for (int i = 0; i < 5; i++)
        {
            int rowY = 286 + i*134;
            
            statsMinusBtnRec[i] = new Rectangle(1444, rowY + 28, minusBtnImg[0].Width, minusBtnImg[0].Height);
            statsPlusBtnRec[i] = new Rectangle(1572, rowY + 28, plusBtnImg[0].Width, plusBtnImg[0].Height);
            statValueLoc[i] = new Vector2(1540 + font.MeasureString(statValue[i]).X/2, rowY + 62 + font.MeasureString(statValue[i]).Y/2);
        }

        statsTabRec = new Rectangle(220, 138, statsTabImg[0].Width, statsTabImg[0].Height);
        abilitiesTabRec = new Rectangle(476, 138, statsTabImg[0].Width, statsTabImg[0].Height);

    }

    public void Update(TurnManager turnManager, MouseState mouse, MouseState prevMouse)
    {        
        statPointsText = Convert.ToString(turnManager.allCombatants[turnManager.currentCharacter].statPoints);

        statValue[0] = Convert.ToString(turnManager.allCombatants[turnManager.currentCharacter].strength);
        statValue[1] = Convert.ToString(turnManager.allCombatants[turnManager.currentCharacter].constitution);
        statValue[2] = Convert.ToString(turnManager.allCombatants[turnManager.currentCharacter].intelligence);
        statValue[3] = Convert.ToString(turnManager.allCombatants[turnManager.currentCharacter].faith);
        statValue[4] = Convert.ToString(turnManager.allCombatants[turnManager.currentCharacter].dexterity); 

        if (statsTabRec.Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed)
        {
            statsTabOpen = true;
        }
        else if (abilitiesTabRec.Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed)
        {
            statsTabOpen = false;
        }

        for (int i = 0; i < 5; i++)
        {
            if (statsTabOpen)
            {
                if (statsPlusBtnRec[i].Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed && !(prevMouse.LeftButton == ButtonState.Pressed) && turnManager.allCombatants[turnManager.currentCharacter].statPoints > 0)
                {
                    switch (i)
                    {
                        case 0:
                        turnManager.allCombatants[turnManager.currentCharacter].strength++;
                        turnManager.allCombatants[turnManager.currentCharacter].statPoints--;
                        break;
                        case 1:
                        turnManager.allCombatants[turnManager.currentCharacter].constitution++;
                        turnManager.allCombatants[turnManager.currentCharacter].statPoints--;
                        break;
                        case 2:
                        turnManager.allCombatants[turnManager.currentCharacter].intelligence++;
                        turnManager.allCombatants[turnManager.currentCharacter].statPoints--;
                        break;
                        case 3:
                        turnManager.allCombatants[turnManager.currentCharacter].faith++;
                        turnManager.allCombatants[turnManager.currentCharacter].statPoints--;
                        break;
                        case 4:
                        turnManager.allCombatants[turnManager.currentCharacter].dexterity++;
                        turnManager.allCombatants[turnManager.currentCharacter].statPoints--;
                        break;
                    }
                    
                }
                if (statsMinusBtnRec[i].Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed && !(prevMouse.LeftButton == ButtonState.Pressed))
                {
                    switch (i)
                    {
                        case 0:
                        if (turnManager.allCombatants[turnManager.currentCharacter].strength > 0)
                        {
                            turnManager.allCombatants[turnManager.currentCharacter].strength--;
                            turnManager.allCombatants[turnManager.currentCharacter].statPoints++;
                        }
                        break;
                        case 1:
                        if (turnManager.allCombatants[turnManager.currentCharacter].constitution > 0)
                        {
                            turnManager.allCombatants[turnManager.currentCharacter].constitution--;
                            turnManager.allCombatants[turnManager.currentCharacter].statPoints++;
                        }
                        break;
                        case 2:
                        if (turnManager.allCombatants[turnManager.currentCharacter].intelligence > 0)
                        {
                            turnManager.allCombatants[turnManager.currentCharacter].intelligence--;
                            turnManager.allCombatants[turnManager.currentCharacter].statPoints++;
                        }
                        break;
                        case 3:
                        if (turnManager.allCombatants[turnManager.currentCharacter].faith > 0)
                        {
                            turnManager.allCombatants[turnManager.currentCharacter].faith--;
                            turnManager.allCombatants[turnManager.currentCharacter].statPoints++;
                        }
                        break;
                        case 4:
                        if (turnManager.allCombatants[turnManager.currentCharacter].dexterity > 0)
                        {
                            turnManager.allCombatants[turnManager.currentCharacter].dexterity--;
                            turnManager.allCombatants[turnManager.currentCharacter].statPoints++;
                        }
                        break;
                    }
                }
            }
        }
    }

    public void Draw(SpriteBatch _spriteBatch, MouseState mouse, TurnManager turnManager, SpriteFont font)
    {
        if (statsTabOpen)
        {
            _spriteBatch.Draw(statsBG, statsBGLoc, Color.White);
            _spriteBatch.Draw(statsTabImg[2], statsTabRec, Color.White);

            _spriteBatch.DrawString(font, statPointsText, statPointsLoc, Color.White);

            if(abilitiesTabRec.Contains(mouse.Position))
            {
                _spriteBatch.Draw(abilitiesTabImg[1], abilitiesTabRec, Color.White);
            }
            else
            {
                _spriteBatch.Draw(abilitiesTabImg[0], abilitiesTabRec, Color.White);
            }
        }
        else
        {
            _spriteBatch.Draw(abilitiesBG, abilitiesBGLoc, Color.White);
            _spriteBatch.Draw(abilitiesTabImg[2], abilitiesTabRec, Color.White);

            if(statsTabRec.Contains(mouse.Position))
            {
                _spriteBatch.Draw(statsTabImg[1], statsTabRec, Color.White);
            }
            else
            {
                _spriteBatch.Draw(statsTabImg[0], statsTabRec, Color.White);
            }
        }

        for (int i = 0; i < 5; i++)
        {
            if (statsTabOpen)
            {
                _spriteBatch.DrawString(font, statValue[i], statValueLoc[i], Color.White);
                
                if (turnManager.allCombatants[turnManager.currentCharacter].statPoints > 0)
                {
                    if (statsPlusBtnRec[i].Contains(mouse.Position))
                    {
                        _spriteBatch.Draw(plusBtnImg[1], statsPlusBtnRec[i], Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(plusBtnImg[0], statsPlusBtnRec[i], Color.White);
                    }
                }
                else
                {
                    _spriteBatch.Draw(plusBtnImg[2], statsPlusBtnRec[i], Color.White);
                }
                if (Convert.ToInt32(statValue[i]) > 0)
                {
                    if (statsMinusBtnRec[i].Contains(mouse.Position))
                    {
                        _spriteBatch.Draw(minusBtnImg[1], statsMinusBtnRec[i], Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(minusBtnImg[0], statsMinusBtnRec[i], Color.White);
                    }
                }
                else
                {
                    _spriteBatch.Draw(minusBtnImg[2], statsMinusBtnRec[i], Color.White);
                }
            }
        }
    }
}