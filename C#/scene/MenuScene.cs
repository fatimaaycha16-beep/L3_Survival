using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival.scene;

/// <summary>
///ecran du menu principal(nouvelle partie ou quitter)
/// </summary>
public class MenuScene : Scene
{
    private Texture2D _background;

    //les deux boutons du menu
    private Rectangle _newGameButton;
    private Rectangle _quitButton;

    //0= nouvelle partie, 1=quitter
    private int _selectedButton = 0;

    // états précédents pour détecter les nouveaux appuis
    private KeyboardState _previousKeyboard;
    private MouseState _previousMouse;

    public MenuScene(Game1 game) : base(game)
    {
    }
    
    /// <summary>
    /// charge l'image du  background calcule la position des boutons
    /// </summary>
    public override void LoadContent()
    {
        _background = Game.Content.Load<Texture2D>("Assets/Backgrounds/Menu");

        int largeurBouton = 400;
        int hauteurBouton = 65;
        int x = (Game1.Largeur - largeurBouton) / 2;
        _newGameButton = new Rectangle(x, 260, largeurBouton, hauteurBouton);
        _quitButton = new Rectangle(x, 345, largeurBouton, hauteurBouton);

        _previousKeyboard = Keyboard.GetState();
        _previousMouse = Mouse.GetState();
    }

    /// <summary>
    /// met a jour la selection(clvier/souris) et declenche l'action choisie
    /// </summary>
    public override void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();

        // navigation au clavier entre les deux options
        if (keyboard.IsKeyDown(Keys.Down) && _previousKeyboard.IsKeyUp(Keys.Down))
        {
            _selectedButton =(_selectedButton + 1)%2;
        }
        if (keyboard.IsKeyDown(Keys.Up) && _previousKeyboard.IsKeyUp(Keys.Up))
        {
            _selectedButton =(_selectedButton + 1)%2;
        }

        // la souris peut aussi selectionner un bouton
        Point mousePosition = new Point(mouse.X, mouse.Y);
        bool hoverNewGame = _newGameButton.Contains(mousePosition);
        bool hoverQuit = _quitButton.Contains(mousePosition);
        if (hoverNewGame)
            _selectedButton = 0;
        if (hoverQuit)
            _selectedButton = 1;

        // détection d'un clic gauche
        bool mouseClicked = mouse.LeftButton == ButtonState.Pressed
                            && _previousMouse.LeftButton == ButtonState.Released;
        bool entree = keyboard.IsKeyDown(Keys.Enter) && _previousKeyboard.IsKeyUp(Keys.Enter);
        //enregistre l'etat courant avant de changer l ecran ou de quitter
        _previousKeyboard = keyboard;
        _previousMouse = mouse;

        if (mouseClicked)
        {
            if (hoverNewGame)
            {
                StartNewGame();
                return;
            }
            if (hoverQuit)
                Game.Exit();
        }

        if (entree)
        {
            if (_selectedButton == 0)
            {
                StartNewGame();
                return;
            }
            Game.Exit();
        }
    }

    // lance la course
    private void StartNewGame()
    {
        Game.LancerCourse();
    }

    /// <summary>
    /// affiche le bachground le titre et les boutons
    /// </summary>
    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_background, new Rectangle(0, 0, Game1.Largeur, Game1.Hauteur), Color.White);
        EcrireCentre(spriteBatch, "L3 SURVIVAL", 130, 1.8f, Color.White);

        DrawButton(spriteBatch, _newGameButton, "NOUVELLE PARTIE", _selectedButton == 0);
        DrawButton(spriteBatch, _quitButton, "QUITTER", _selectedButton == 1);
    }
    
    // dessine un bouton et centre son texte a l interieur
    private void DrawButton(SpriteBatch spriteBatch, Rectangle rectangle, string text, bool selected)
    {
        Color buttonColor = selected ? Color.DarkOrange : Color.DarkSlateGray;
        spriteBatch.Draw(Game._Pixel, rectangle, buttonColor);

        // centrage du texte dans le bouton
        Vector2 textSize = Game._Font.MeasureString(text);
        Vector2 textPosition = new Vector2(
            rectangle.X + (rectangle.Width - textSize.X) / 2,
            rectangle.Y + (rectangle.Height - textSize.Y) / 2);
        spriteBatch.DrawString(Game._Font, text, textPosition, Color.White);
    }
}