
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.IO;
using L3_Survival;
using L3_Survival.Core;

namespace L3_Survival.Scenes
{
    public class MenuScene : Scene
    {
        private Texture2D _background;
        private Texture2D _pixel;
        private SpriteBatch _spriteBatch;
        private SpriteFont _font;
        private MouseState _ancienEtatSouris;

        // Les deux boutons du menu
        private Rectangle _newGameButton;
        private Rectangle _quitButton;

        // 0 = Nouvelle partie, 1 = Quitter
        private int _selectedButton = 0;

        // États précédents pour détecter les nouveaux appuis
        private KeyboardState _previousKeyboard;
        private MouseState _previousMouse;

        // Message temporaire affiché après un clic
        private string _message = "";

        public MenuScene(Game1 game) : base(game)
        {
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);

            // Chargement des ressources
            _background = Game.Content.Load<Texture2D>(
                "Assets/Backgrounds/Menu"
            );

            _font = Game.Content.Load<SpriteFont>(
                "Fonts/GameFont"
            );

            // Petite texture blanche pour dessiner les boutons
            _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            // Position et dimensions des boutons
            _newGameButton = new Rectangle(350, 380, 400, 65);
            _quitButton = new Rectangle(350, 470, 400, 65);
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();
            MouseState mouse = Mouse.GetState();

            // Navigation au clavier
            if (keyboard.IsKeyDown(Keys.Down) &&
                _previousKeyboard.IsKeyUp(Keys.Down))
            {
                _selectedButton = (_selectedButton + 1) % 2;
            }

            if (keyboard.IsKeyDown(Keys.Up) &&
                _previousKeyboard.IsKeyUp(Keys.Up))
            {
                _selectedButton = (_selectedButton + 1) % 2;
            }

            // Position de la souris
            Point mousePosition = new Point(mouse.X, mouse.Y);

            bool hoverNewGame =
                _newGameButton.Contains(mousePosition);

            bool hoverQuit =
                _quitButton.Contains(mousePosition);

            // La souris peut aussi sélectionner un bouton
            if (hoverNewGame)
                _selectedButton = 0;

            if (hoverQuit)
                _selectedButton = 1;

            // Détection d'un clic gauche
            bool mouseClicked =
                mouse.LeftButton == ButtonState.Pressed &&
                _previousMouse.LeftButton == ButtonState.Released;

            if (mouseClicked)
            {
                if (hoverNewGame)
                    StartNewGame();

                else if (hoverQuit)
                    Game.Exit();
            }

            // Validation avec Entrée
            if (keyboard.IsKeyDown(Keys.Enter) &&
                _previousKeyboard.IsKeyUp(Keys.Enter))
            {
                if (_selectedButton == 0)
                    StartNewGame();

                else
                    Game.Exit();
            }

            _previousKeyboard = keyboard;
            _previousMouse = mouse;
        }

        private void StartNewGame()
        {
            // Transition vers la première épreuve
            // Nous la programmerons à l'étape suivante.
            //_message = "Nouvelle partie : bientôt disponible !";
            File.WriteAllText("test-clic.txt", "Le bouton Nouvelle partie fonctionne !");
            
            
            Game.ChangeScene(new World1Trial1Scene(Game));
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin();

            // Arrière-plan
            _spriteBatch.Draw(
                _background,
                new Rectangle(0, 0, 1280, 720),
                Color.White
            );

            // Titre
            string title = "L3 SURVIVAL";

            Vector2 titleSize = _font.MeasureString(title);

            _spriteBatch.DrawString(
                _font,
                title,
                new Vector2(550 - titleSize.X / 2, 220),
                Color.White,
                0f,
                Vector2.Zero,
                1.8f,
                SpriteEffects.None,
                0f
            );

            // Affichage des boutons
            DrawButton(
                _newGameButton,
                "NOUVELLE PARTIE",
                _selectedButton == 0
            );

            DrawButton(
                _quitButton,
                "QUITTER",
                _selectedButton == 1
            );

            // Message temporaire
            if (!string.IsNullOrEmpty(_message))
            {
                _spriteBatch.DrawString(
                    _font,
                    _message,
                    new Vector2(350, 570),
                    Color.White
                );
            }

            _spriteBatch.End();
        }

        private void DrawButton(
            Rectangle rectangle,
            string text,
            bool selected)
        {
            // Couleur différente si le bouton est sélectionné
            Color buttonColor = selected
                ? Color.DarkOrange
                : Color.DarkSlateGray;

            _spriteBatch.Draw(
                _pixel,
                rectangle,
                buttonColor
            );

            // Centrage du texte
            Vector2 textSize = _font.MeasureString(text);

            Vector2 textPosition = new Vector2(
                rectangle.X + (rectangle.Width - textSize.X) / 2,
                rectangle.Y + (rectangle.Height - textSize.Y) / 2
            );

            _spriteBatch.DrawString(
                _font,
                text,
                textPosition,
                Color.White
            );
        }

        public override void Dispose()
        {
            _spriteBatch?.Dispose();
            _pixel?.Dispose();
        }
    }
}
