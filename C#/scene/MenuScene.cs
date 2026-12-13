using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival.scene;

/// <summary>
/// Écran du menu principal : Nouvelle partie ou Quitter, au clavier ou à la souris.
/// </summary>
public class MenuScene : Scene
{
    private Texture2D _background;

    // les deux boutons du menu
    private Rectangle _newGameButton;
    private Rectangle _quitButton;

    // 0 = Nouvelle partie, 1 = Quitter
    private int _selectedButton = 0;

    // états précédents pour détecter les nouveaux appuis
    private KeyboardState _previousKeyboard;
    private MouseState _previousMouse;

    public MenuScene(Game1 game) : base(game)
    {
    }

    // CHANGÉ : Initialize() devient LoadContent().
    // POURQUOI : Scene n'a plus de Initialize() (comme GameScreen du Shooter) : l'ancien override ne compilait plus.
    public override void LoadContent()
    {
        _background = Game.Content.Load<Texture2D>("Assets/Backgrounds/Menu");

        // CHANGÉ : plus de SpriteBatch, de _pixel ni de _font créés ici.
        // POURQUOI : Game1 les possède et les partage (Game._Pixel, Game._Font).

        // CHANGÉ : positions calculées avec Game1.Largeur (avant : 350 et 380 écrits en dur pour 1280x720).
        // POURQUOI : la fenêtre du jeu fait 850x500.
        int largeurBouton = 400;
        int hauteurBouton = 65;
        int x = (Game1.Largeur - largeurBouton) / 2;
        _newGameButton = new Rectangle(x, 260, largeurBouton, hauteurBouton);
        _quitButton = new Rectangle(x, 345, largeurBouton, hauteurBouton);

        // AJOUT : on part de l'état actuel du clavier et de la souris.
        // POURQUOI : sinon une touche Entrée encore enfoncée de l'écran précédent valide le menu tout de suite.
        _previousKeyboard = Keyboard.GetState();
        _previousMouse = Mouse.GetState();
    }

    public override void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();

        // navigation au clavier
        if (keyboard.IsKeyDown(Keys.Down) && _previousKeyboard.IsKeyUp(Keys.Down))
        {
            _selectedButton = (_selectedButton + 1) % 2;
        }
        if (keyboard.IsKeyDown(Keys.Up) && _previousKeyboard.IsKeyUp(Keys.Up))
        {
            _selectedButton = (_selectedButton + 1) % 2;
        }

        // la souris peut aussi sélectionner un bouton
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

        // AJOUT : on mémorise l'état AVANT de lancer la course.
        // POURQUOI : StartNewGame change de scène, il doit être la dernière instruction de la méthode.
        bool entree = keyboard.IsKeyDown(Keys.Enter) && _previousKeyboard.IsKeyUp(Keys.Enter);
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

    private void StartNewGame()
    {
        // CHANGÉ : AVANT File.WriteAllText("test-clic.txt", ...) puis new World1Trial1Scene(Game).
        // APRÈS : on lance la course, qui est toujours gérée par Game1.
        // POURQUOI : le fichier de test était un reste de débogage ; World1Trial1Scene n'existe plus.
        Game.LancerCourse();
    }

    // CHANGÉ : Draw(GameTime) devient Draw(SpriteBatch spriteBatch), sans Begin ni End.
    // POURQUOI : comme GameScreen.Draw(SpriteBatch) du Shooter, c'est Game1 qui ouvre et ferme le lot.
    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_background, new Rectangle(0, 0, Game1.Largeur, Game1.Hauteur), Color.White);

        // CHANGÉ : EcrireCentre de Scene remplace le calcul « 550 - titleSize.X / 2 » fait à la main
        EcrireCentre(spriteBatch, "L3 SURVIVAL", 130, 1.8f, Color.White);

        DrawButton(spriteBatch, _newGameButton, "NOUVELLE PARTIE", _selectedButton == 0);
        DrawButton(spriteBatch, _quitButton, "QUITTER", _selectedButton == 1);
    }

    // CHANGÉ : ajout du paramètre spriteBatch, et Game._Pixel / Game._Font à la place des champs supprimés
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

    // SUPPRIMÉ : Dispose() (il n'y a plus de ressource à libérer)
    // SUPPRIMÉ : _spriteBatch, _pixel, _font, _ancienEtatSouris, _message (inutiles ou jamais utilisés) et using System.IO
}