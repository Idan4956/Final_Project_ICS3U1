using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using GameUtility;
using System.Linq;
using System.Diagnostics;
using Microsoft.Xna.Framework.Content;

namespace BaseMono;

public class Game1 : Game 
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    //Put global Variables here
    //basic screen info
    int screenWidth;
    int screenHeight;
    int targetFPS = 30;

    //Random num generator
    static readonly Random rng = new Random();

    int gameState = 1;

    public const int INTRO = 0;
    public const int PLAYERNUMSELECT = 1;
    public const int CLASSSELECT = 2;
    public const int EVENT = 3;
    public const int FIGHT = 4;
    public const int INVENTORY = 5;
    public const int VICTORY = 6;
    public const int DEFEAT = 7;

    public const double TROOPSCALESIZE = 0.2;
    
    Texture2D forestBG;

    string defeatText = "Defeat";

    //Inventory

    bool enterFight = false;

    //Fight Box

    string playerTurn = "";

    Texture2D fightBox;

    Texture2D strikeButton;
    Texture2D strikeHoverButton;

    Vector2 fightBoxLoc = new Vector2(285, 870);

    Vector2 strikeButtonLoc = new Vector2(320, 920);
    Vector2 strikeHoverButtonLoc = new Vector2(320, 920);

    Vector2 ability1ButtonLoc = new Vector2(650, 920);
    Vector2 ability1HoverButtonLoc = new Vector2(650, 920);

    Vector2 ability2ButtonLoc = new Vector2(980, 920);
    Vector2 ability2HoverButtonLoc = new Vector2(980, 920);
    
    Vector2 playerTurnLoc = new Vector2(920, 870);
    
    Rectangle strikeButtonRec = new Rectangle(320, 920, 300, 80);

    Rectangle ability1ButtonRec = new Rectangle(650, 920, 300, 80);

    Rectangle ability2ButtonRec = new Rectangle(980, 920, 300, 80);

    bool isStrikeButtonPressed;
    
    bool isAbility1ButtonPressed;

    bool isAbility2ButtonPressed;

    Timer openEnemySelectionTimer = new Timer (50, false);

    //Inventory 

    

    //PlayerCharacters
    Texture2D fighterImg;
    Texture2D rangerImg;
    Texture2D rogueImg;
    Texture2D wizardImg;
    Texture2D clericImg;

    //EnemyCharacters
    Texture2D hogImg;
    Texture2D beeImg;
    Texture2D pixieImg;
    Texture2D wandererImg;

    Rectangle forestBGRec;


    ////Player Num Select
    int playerSelectNum = 1;

    string playerSelect = "1";
    string playerSelectUp = "+";
    string playerSelectDown = "-";
    string playerSelectConfirm = "Confirm";

    Vector2 playerSelectLoc =  new Vector2(500, 500);
    Vector2 playerSelectUpLoc =  new Vector2(450, 500);
    Vector2 playerSelectDownLoc =  new Vector2(550, 500);
    Vector2 playerSelectConfirmLoc =  new Vector2(500, 600);

    Rectangle playerSelectUpRec = new Rectangle (450, 500, 50, 50);
    Rectangle playerSelectDownRec = new Rectangle (550, 500, 50, 50);
    Rectangle playerSelectConfirmRec = new Rectangle (500, 600, 100, 50);

    //Fight 

    string strikeText = "strike";

    string ability1Text = "Ability 1";

    string ability2Text = "Ability 2";

    Vector2 strikeTextLoc = new Vector2(335, 935);
    Vector2 ability1TextLoc = new Vector2(665, 935);
    Vector2 ability2TextLoc = new Vector2(995, 935);

    Vector2 currentExperienceTextLoc = new Vector2(300, 300);
    Vector2 currentExperienceNeededTextLoc = new Vector2(330, 300);
    
    // Screens
    ClassSelectScreen classSelectScreen;
    EnemyGeneration enemyGeneration;
    TurnManager turnManager = new TurnManager();
    Leveling leveling = new Leveling();
    Inventory inventory = new Inventory();
    Effects Effects;

    //Input stuff
    MouseState mouse;
    MouseState prevMouse;

    SpriteFont font;

    //troop stuff
    List<Combatant> playerTroops = new List<Combatant>();
    
    List<Combatant> enemyTroops = new List<Combatant>();

    Dictionary<Combatant, Rectangle> playerTroopRects = new();
    Dictionary<Combatant, Rectangle> enemyTroopRects = new();

    Dictionary<int, Vector2> enemyNameBoxLoc = new Dictionary<int, Vector2>();
    Dictionary<int, Rectangle> enemyNameBoxRec = new Dictionary<int, Rectangle>();

    Dictionary<int, Vector2> playerNameBoxLoc = new Dictionary<int, Vector2>();
    Dictionary<int, Rectangle> playerNameBoxRec = new Dictionary<int, Rectangle>();

    Dictionary<int, Vector2> enemyNameLoc = new Dictionary<int, Vector2>();

    Dictionary<int, Vector2> playerNameLoc = new Dictionary<int, Vector2>();



    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        //Setup Screen Dimensions
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;
        _graphics.HardwareModeSwitch = false;
        //_graphics.IsFullScreen = true;
        _graphics.ApplyChanges();

        //FPS controller
        _graphics.SynchronizeWithVerticalRetrace = false;
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromMilliseconds(1000.0f/ targetFPS);

        //Storing the Screen dimensions
        screenWidth = _graphics.GraphicsDevice.Viewport.Width;
        screenHeight = _graphics.GraphicsDevice.Viewport.Height;

        // Temporary smoke test: keep it out of the normal startup path so the game can run.
        // Call RunCombatSmokeTest() manually when you want to validate combat logic.

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        font = Content.Load<SpriteFont>("Fonts/SignFont.spritesheet");

        // TODO: use this.Content to load your game content here

        inventory.LoadContent(Content, font);

        forestBG = Content.Load<Texture2D>("Images/Backgrounds/ForestBG");

        fightBox = Content.Load<Texture2D>("Images/Sprites/ActionFrameImg");

        strikeButton = Content.Load<Texture2D>("Images/Sprites/ButtonImg");
        strikeHoverButton = Content.Load<Texture2D>("Images/Sprites/ButtonHoverImg");

        //player Characters
        fighterImg = Content.Load<Texture2D>("Images/Sprites/FighterImg");
        rangerImg = Content.Load<Texture2D>("Images/Sprites/RangerImg");
        rogueImg = Content.Load<Texture2D>("Images/Sprites/RogueImg");
        wizardImg = Content.Load<Texture2D>("Images/Sprites/WizardImg");
        clericImg = Content.Load<Texture2D>("Images/Sprites/ClericImg");

        //Enemy Characters
        hogImg = Content.Load<Texture2D>("Images/Sprites/HogImg");
        beeImg = Content.Load<Texture2D>("Images/Sprites/BeeImg");
        pixieImg = Content.Load<Texture2D>("Images/Sprites/PixieImg");
        wandererImg = Content.Load<Texture2D>("Images/Sprites/WandererImg");

        forestBGRec = new Rectangle (0, 0, screenWidth, screenHeight);

        
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        float timePassed = (float)gameTime.ElapsedGameTime.TotalSeconds;


        prevMouse = mouse;
        mouse = Mouse.GetState();
    
        switch(gameState)
        {

            case INTRO:
            //Put on title Screen
            break;

            case PLAYERNUMSELECT:
            //Put player on game set up screen
            if (mouse.LeftButton == ButtonState.Pressed && !(prevMouse.LeftButton == ButtonState.Pressed))
            {
                if (playerSelectUpRec.Contains(mouse.Position) && playerSelectNum < 5)
                {
                    playerSelectNum = Convert.ToInt32(playerSelect) + 1;
                    playerSelect = Convert.ToString(playerSelectNum);   
                }
                else if (playerSelectDownRec.Contains(mouse.Position) && playerSelectNum > 1)
                {
                    playerSelectNum = Convert.ToInt32(playerSelect) - 1;
                    playerSelect = Convert.ToString(playerSelectNum); 
                }
                else if (playerSelectConfirmRec.Contains(mouse.Position))
                {
                    classSelectScreen = new ClassSelectScreen(playerTroops, playerSelectNum);
                    gameState = CLASSSELECT;
                }  
            }

            break;

            case CLASSSELECT:
            //Put player on class selection Screen
            classSelectScreen.update(gameTime);

            //Send players to first fight
            if (classSelectScreen.IsDone)
            {
                leveling.currentWave = 1;
                StartFight();
            }
            break;

            case EVENT:
            //Put player on event selection Screen
            break;

            case FIGHT:            
            //Checks if there is anythign of type Character in list allCombatants
            bool arePlayersAlive = turnManager.allCombatants.OfType<Character>().Any();
            bool areEnemiesAlive = turnManager.allCombatants.OfType<EnemyCharacter>().Any();

            AbilityNames(turnManager);

            openEnemySelectionTimer.Update(gameTime);

            leveling.LevelUp(turnManager);

            if (!arePlayersAlive)
            {
                gameState = DEFEAT;
                break;
            }
            if (!areEnemiesAlive)
            {
                gameState = INVENTORY;
                break;
            }

            Combatant currentCombatant = turnManager.allCombatants[turnManager.currentCharacter];

            playerTurn = Convert.ToString(currentCombatant.name);

            if (turnManager.isCurrentCharacterPlayer())
            {   
                turnManager.startTurn(Effects);

                if (mouse.LeftButton == ButtonState.Pressed && !(prevMouse.LeftButton == ButtonState.Pressed))
                {
                    if (strikeButtonRec.Contains(mouse.Position) && !isStrikeButtonPressed && !isAbility1ButtonPressed && !isAbility2ButtonPressed)
                    {   
                        isStrikeButtonPressed = true;    
                        openEnemySelectionTimer.ResetTimer(true);
                    }

                    if (ability1ButtonRec.Contains(mouse.Position) && !isStrikeButtonPressed && !isAbility1ButtonPressed && !isAbility2ButtonPressed)
                    {
                        isAbility1ButtonPressed = true;
                        openEnemySelectionTimer.ResetTimer(true);
                    }
                    if (ability2ButtonRec.Contains(mouse.Position) && !isStrikeButtonPressed && !isAbility1ButtonPressed && !isAbility2ButtonPressed)
                    {
                        isAbility2ButtonPressed = true;
                        openEnemySelectionTimer.ResetTimer(true);
                    }
                }
            }
            else
            {
                //Make it so that for pixies healing abilities it will heal
                if (currentCombatant is EnemyCharacter currentPlayer)
                {
                    currentPlayer.strike(playerTroops, turnManager, rng);
                }
            }

            //Debug.WriteLine("is timer finished: " + openEnemySelectionTimer.IsFinished());
            //Trace.WriteLine("timer counter: " + openEnemySelectionTimer.GetTimeRemaining());

            if ((isStrikeButtonPressed || isAbility1ButtonPressed || isAbility2ButtonPressed) && openEnemySelectionTimer.IsFinished())
            {
                //Used to make sure that the active player is of type Character, on top of making sure the active character is a player
                if (currentCombatant is Character currentPlayer)
                {
                    enemyNameBoxLoc.Clear();
                    enemyNameBoxRec.Clear();

                    playerNameBoxLoc.Clear();
                    playerNameBoxRec.Clear();

                    for (int i = 0; i < enemyTroops.Count; i++)
                    {
                        enemyNameBoxLoc[i] = new Vector2 (330 + 330 * i, 900);   
                        enemyNameBoxRec[i] = new Rectangle (330 + 330 * i, 900, 300, 80);  

                        enemyNameLoc[i] = new Vector2 (enemyNameBoxLoc[i].X + 100, enemyNameBoxLoc[i].Y + 20);   
                    }
                    for (int i = 0; i < playerTroops.Count; i++)
                    {
                        playerNameBoxLoc[i] = new Vector2 (330 + 330 * i, 900);   
                        playerNameBoxRec[i] = new Rectangle (330 + 330 * i, 900, 300, 80);  

                        playerNameLoc[i] = new Vector2 (playerNameBoxLoc[i].X + 100, playerNameBoxLoc[i].Y + 20);   
                    }
                    if (isStrikeButtonPressed)
                    {
                        for (int i = 0; i < enemyTroops.Count; i++)
                        {
                            if (enemyNameBoxRec[i].Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed && enemyTroops[i].currentHealth > 0)
                            {
                                currentPlayer.basicStrike(enemyTroops[i], rng, turnManager, leveling);
                                isStrikeButtonPressed = false;
                            }
                        }
                    }
                    else if (isAbility1ButtonPressed)
                    {   if (currentPlayer is cleric)
                        {
                            for (int i = 0; i < playerTroops.Count; i++)
                            {
                                currentPlayer.useSkillOne(playerTroops[i], rng, turnManager, leveling);
                                isAbility1ButtonPressed = false;
                            }
                        }
                        else 
                        {
                            for (int i = 0; i < enemyTroops.Count; i++)
                            {
                                if (enemyNameBoxRec[i].Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed && enemyTroops[i].currentHealth > 0)
                                {
                                currentPlayer.useSkillOne(enemyTroops[i], rng, turnManager, leveling);
                                    isAbility1ButtonPressed = false;
                                }
                            }
                        }
                    }
                    else if (isAbility2ButtonPressed)
                    {
                        if (!(currentPlayer is cleric))
                        {
                            for (int i = 0; i < enemyTroops.Count; i++)
                            {
                                if (enemyNameBoxRec[i].Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed && enemyTroops[i].currentHealth > 0)
                                {    
                                    currentPlayer.useSkillTwo(enemyTroops, enemyTroops[i], rng, turnManager, leveling);
                                    isAbility2ButtonPressed = false;       
                                }
                            }
                        }
                        else 
                        {   for (int i = 0; i < playerTroops.Count; i++)
                            {
                                if (playerNameBoxRec[i].Contains(mouse.Position) && mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed && playerTroops[i].currentHealth > 0)
                                {
                                    currentPlayer.useSkillTwo(playerTroops, enemyTroops[i], rng, turnManager, leveling);
                                    isAbility2ButtonPressed = false;
                                }
                            }
                        }
                    }
                }
            }

            break;

            case INVENTORY:
            //Put player on inventory Screen
            enterFight = false;

            inventory.Update(turnManager, mouse, prevMouse);

            if (mouse.RightButton == ButtonState.Pressed)
            {
                enterFight = true;
            }

            if (enterFight == true)
            {
                enterFight = false;

                leveling.currentWave++;
                StartFight();
            }
            break;

            case VICTORY:
            //Put player on victory Screen
            break;

            case DEFEAT:
            //Put player on defeat screen
            break;
        }
            
    
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        mouse = Mouse.GetState();

        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin();
        
        _spriteBatch.Draw(forestBG, forestBGRec, Color.White);

        //Draw in player num select
        if (gameState == PLAYERNUMSELECT)
        {
            _spriteBatch.DrawString(font, playerSelect, playerSelectLoc, Color.White);
            _spriteBatch.DrawString(font, playerSelectDown, playerSelectDownLoc, Color.White);
            _spriteBatch.DrawString(font, playerSelectUp, playerSelectUpLoc, Color.White);
            _spriteBatch.DrawString(font, playerSelectConfirm, playerSelectConfirmLoc, Color.White);
        }

        //Draw in player class Select
        if (gameState == CLASSSELECT)
        {
            classSelectScreen.draw(_spriteBatch, font);
        }
        if (gameState == FIGHT)
        {
            if (turnManager.isCurrentCharacterPlayer())
            {
                _spriteBatch.Draw(fightBox, fightBoxLoc, Color.White);
                // _spriteBatch.DrawString(font, strikeText, strikeTextLoc, Color.White);
            
                if (!strikeButtonRec.Contains(mouse.Position) && !isStrikeButtonPressed && !isAbility1ButtonPressed && !isAbility2ButtonPressed)
                {
                    _spriteBatch.Draw(strikeButton, strikeButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, strikeText, strikeTextLoc, Color.White);

                    _spriteBatch.Draw(strikeButton, ability1ButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, ability1Text, ability1TextLoc, Color.White);

                    _spriteBatch.Draw(strikeButton, ability2ButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, ability2Text, ability2TextLoc, Color.White);
                }
                else if ((isStrikeButtonPressed || isAbility1ButtonPressed || isAbility2ButtonPressed) && openEnemySelectionTimer.IsFinished())
                {   
                    if (turnManager.allCombatants[turnManager.currentCharacter] is cleric && (isAbility1ButtonPressed || isAbility2ButtonPressed))
                    {
                        for (int i = 0; i < playerTroops.Count; i++)
                    {
                        if (playerTroops[i].currentHealth > 0)
                        {
                            if (playerNameBoxRec[i].Contains(mouse.Position))
                            {
                                _spriteBatch.Draw(strikeHoverButton, playerNameBoxLoc[i], Color.White);
                            }
                            else 
                            {
                                _spriteBatch.Draw(strikeButton, playerNameBoxLoc[i], Color.White);
                            }
                        }
                    }
                    }
                    else
                    {
                        for (int i = 0; i < enemyTroops.Count; i++)
                        {
                            if (enemyTroops[i].currentHealth > 0)
                            {
                                if (enemyNameBoxRec[i].Contains(mouse.Position))
                                {
                                    _spriteBatch.Draw(strikeHoverButton, enemyNameBoxLoc[i], Color.White);
                                }
                                else 
                                {
                                    _spriteBatch.Draw(strikeButton, enemyNameBoxLoc[i], Color.White);
                                }
                            }
                        }
                    }
                }
                else if (!isStrikeButtonPressed && strikeButtonRec.Contains(mouse.Position))
                {
                    _spriteBatch.Draw(strikeHoverButton, strikeHoverButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, strikeText, strikeTextLoc, Color.White);

                    _spriteBatch.Draw(strikeButton, ability1ButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, ability1Text, ability1TextLoc, Color.White);

                    _spriteBatch.Draw(strikeButton, ability2ButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, ability2Text, ability2TextLoc, Color.White);

                }
                if (!isAbility1ButtonPressed && !isStrikeButtonPressed && !isAbility2ButtonPressed && ability1ButtonRec.Contains(mouse.Position))
                {
                    _spriteBatch.Draw(strikeHoverButton, ability1HoverButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, ability1Text, ability1TextLoc, Color.White);

                    _spriteBatch.Draw(strikeButton, strikeButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, strikeText, strikeTextLoc, Color.White);

                    _spriteBatch.Draw(strikeButton, ability2ButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, ability2Text, ability2TextLoc, Color.White);
                }
                if (!isAbility2ButtonPressed && !isStrikeButtonPressed && !isAbility1ButtonPressed && ability2ButtonRec.Contains(mouse.Position))
                {
                    _spriteBatch.Draw(strikeButton, ability1HoverButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, ability1Text, ability1TextLoc, Color.White);

                    _spriteBatch.Draw(strikeButton, strikeButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, strikeText, strikeTextLoc, Color.White);

                    _spriteBatch.Draw(strikeHoverButton, ability2ButtonLoc, Color.White);
                    _spriteBatch.DrawString(font, ability2Text, ability2TextLoc, Color.White);
                }
            }

            for (int i = 0; i < playerTroops.Count; i++)
            {
                Combatant troop = playerTroops[i];
                string troopName = playerTroops[i].name;
                string troopHealth = Convert.ToString(Math.Round(playerTroops[i].currentHealth + 1));
                Texture2D texture = null;
                Vector2 troopCords = new Vector2 (playerTroopRects[troop].X, playerTroopRects[troop].Y - font.LineSpacing - 5);
                Vector2 troopHealthCords = new Vector2 (playerTroopRects[troop].X + 50, playerTroopRects[troop].Y - font.LineSpacing - 5);


                if (troop.currentHealth > 0)
                {
                    if (playerTroops[i] is fighter)
                    {
                        texture = fighterImg;
                    }
                    else if (playerTroops[i] is ranger)
                    {
                        texture = rangerImg;
                    }
                    else if (playerTroops[i] is rogue)
                    {
                        texture = rogueImg;
                    }
                    else if (playerTroops[i] is wizard)
                    {
                        texture = wizardImg;
                    }
                    else if (playerTroops[i] is cleric)
                    {
                        texture = clericImg;
                    }

                    if (playerTroops[i] != null)
                    {
                        _spriteBatch.Draw(texture, playerTroopRects[troop], Color.White);
                        _spriteBatch.DrawString(font, troopName, troopCords, Color.White);
                        _spriteBatch.DrawString(font, troopHealth, troopHealthCords, Color.Red);

                        if ((isStrikeButtonPressed || isAbility1ButtonPressed || isAbility2ButtonPressed) && openEnemySelectionTimer.IsFinished() && turnManager.allCombatants[turnManager.currentCharacter] is cleric)
                        {
                            _spriteBatch.DrawString(font, Convert.ToString(turnManager.allCombatants[turnManager.currentCharacter].name), playerNameLoc[i], Color.White);
                        }
                    }
                }
            }

            for (int i = 0; i < enemyTroops.Count; i++)
            {
                Combatant troop = enemyTroops[i];
                string enemyName = "";
                string enemyHealth = Convert.ToString(Math.Round(enemyTroops[i].currentHealth + 1));
                Texture2D texture = null;
                Vector2 enemyCords = new Vector2 (enemyTroopRects[troop].X, enemyTroopRects[troop].Y - font.LineSpacing - 5);
                Vector2 enemyHealthCords = new Vector2 (enemyTroopRects[troop].X + 80, enemyTroopRects[troop].Y - font.LineSpacing - 5);


                if (troop.currentHealth > 0)
                {
                    if (enemyTroops[i] is hog)
                    {
                        texture = hogImg;
                    }
                    else if (enemyTroops[i] is bee)
                    {
                        texture = beeImg;
                    }
                    else if (enemyTroops[i] is pixie)
                    {
                        texture = pixieImg;
                    }
                    else if (enemyTroops[i] is wanderer)
                    {
                        texture = wandererImg;
                    }

                    enemyName = enemyTroops[i].name;

                    if (enemyTroops[i] != null)
                    {
                        _spriteBatch.Draw(texture, enemyTroopRects[troop], Color.White);
                        _spriteBatch.DrawString(font, enemyName, enemyCords, Color.White);
                        _spriteBatch.DrawString(font, enemyHealth, enemyHealthCords, Color.Red);
                        if ((isStrikeButtonPressed || isAbility1ButtonPressed || isAbility2ButtonPressed) && openEnemySelectionTimer.IsFinished() && !(turnManager.allCombatants[turnManager.currentCharacter] is cleric))
                        {
                            _spriteBatch.DrawString(font, enemyName, enemyNameLoc[i], Color.White);
                        }
                    }
                }
            }

            _spriteBatch.DrawString(font, playerTurn, playerTurnLoc, Color.White);

            _spriteBatch.DrawString(font, Convert.ToString(turnManager.allCombatants[turnManager.currentCharacter].experience), currentExperienceTextLoc, Color.White);
            _spriteBatch.DrawString(font, Convert.ToString(leveling.experienceNeeded[turnManager.allCombatants[turnManager.currentCharacter].level]), currentExperienceNeededTextLoc, Color.White);

        }

        if (gameState == DEFEAT)
        {
            _spriteBatch.DrawString(font, defeatText, fightBoxLoc, Color.White);
        }

        if (gameState == INVENTORY)
        {
            inventory.Draw(_spriteBatch, mouse, turnManager, font);
        }

        _spriteBatch.End();
        
        base.Draw(gameTime);
    }

    private void StartFight()
    {

        for (int i = 0; i < playerTroops.Count; i++)
        {
            if (playerTroops[i].currentHealth + playerTroops[i].maxHealth * 0.3 <= playerTroops[i].maxHealth)
            {
                playerTroops[i].currentHealth += playerTroops[i].maxHealth * 0.3;
            }
            else 
            {
                playerTroops[i].currentHealth = playerTroops[i].maxHealth;
            }

            playerTroopRects[playerTroops[i]] = new Rectangle (200, screenHeight -450 - (100 * i), Convert.ToInt32(fighterImg.Width * TROOPSCALESIZE), Convert.ToInt32(fighterImg.Height * TROOPSCALESIZE));
        }

        enemyGeneration = new EnemyGeneration(playerTroops, enemyTroops);

        enemyGeneration.update(rng);

        for (int i = 0; i < enemyTroops.Count; i++)
        {
            enemyTroopRects[enemyTroops[i]] = new Rectangle (900, screenHeight -450 - (100 * i), Convert.ToInt32(fighterImg.Width * TROOPSCALESIZE), Convert.ToInt32(fighterImg.Height * TROOPSCALESIZE));
        }
        
        turnManager = new TurnManager();
        turnManager.allCombatants.AddRange(playerTroops);
        turnManager.allCombatants.AddRange(enemyTroops);
        turnManager.currentCharacter = 0;

        Effects = new Effects(turnManager);

        gameState = FIGHT;
    }

    public void AbilityNames(TurnManager turnManager)
    {
        //Planned to use a switch, but "is" is not supported in a Switch

        if (turnManager.allCombatants[turnManager.currentCharacter] is fighter)
        {
            ability1Text = "Stab";
            ability2Text = "Double Slash";
        }
        if (turnManager.allCombatants[turnManager.currentCharacter] is wizard)
        {
            ability1Text = "Fire Strike";
            ability2Text = "Poison Cloud";
        }
        if (turnManager.allCombatants[turnManager.currentCharacter] is ranger)
        {
            ability1Text = "Shoot";
            ability2Text = "Arrow Rain";
        }
        if (turnManager.allCombatants[turnManager.currentCharacter] is rogue)
        {
            ability1Text = "Small Trap";
            ability2Text = "Sneak";
        }
        if (turnManager.allCombatants[turnManager.currentCharacter] is cleric)
        {
            ability1Text = "Small Heal";
            ability2Text = "Team Heal";
        }
    }
}
