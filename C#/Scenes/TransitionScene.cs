using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using L3_Survival.Core;

namespace L3_Survival.Scenes
{
    /// <summary>
    /// Ecran de transition entre deux epreuves : un titre, un message,
    /// puis le joueur appuie sur Entree (ou clique) pour passer a la scene suivante.
    /// On la reutilise pour chaque enchainement (epreuve 2 -> 3, 3 -> monde 2...).
    /// </summary>
    public class TransitionScene : Scene
    {
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private Texture2D _fond;
        private SpriteFont _font;

        private String _titre;
        private String _message;

        // la scene qui sera lancee quand le joueur valide
        private Scene _sceneSuivante;

        private KeyboardState _ancienClavier;
        private MouseState _ancienneSouris;

        public TransitionScene(Game1 game, String titre, String message, Scene sceneSuivante) : base(game)
        {
            _titre = titre;
            _message = message;
            _sceneSuivante = sceneSuivante;
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
            _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _fond = Game.Content.Load<Texture2D>("Assets/Backgrounds/Menu");
            _font = Game.Content.Load<SpriteFont>("Fonts/GameFont");

            // on part de l'etat actuel : l'appui sur Entree de l'ecran precedent ne compte pas
            _ancienClavier = Keyboard.GetState();
            _ancienneSouris = Mouse.GetState();
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState clavier = Keyboard.GetState();
            MouseState souris = Mouse.GetState();

            bool entree = clavier.IsKeyDown(Keys.Enter) && _ancienClavier.IsKeyUp(Keys.Enter);
            bool clic = souris.LeftButton == ButtonState.Pressed
                        && _ancienneSouris.LeftButton == ButtonState.Released;

            _ancienClavier = clavier;
            _ancienneSouris = souris;

            if (entree || clic)
                Game.ChangeScene(_sceneSuivante);
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin();

            _spriteBatch.Draw(_fond, new Rectangle(0, 0, 1280, 720), Color.White);
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.65f);

            Rectangle cadre = new Rectangle(190, 200, 900, 320);
            _spriteBatch.Draw(_pixel, cadre, new Color(20, 80, 40) * 0.9f);

            EcrireCentre(_titre, 250, 1.6f, Color.Gold);
            EcrireCentre(_message, 360, 1f, Color.White);
            EcrireCentre("Appuie sur Entrée pour continuer", 450, 0.7f, Color.LightGray);

            _spriteBatch.End();
        }

        private void EcrireCentre(String texte, int y, float echelle, Color couleur)
        {
            Vector2 taille = _font.MeasureString(texte) * echelle;
            _spriteBatch.DrawString(_font, texte, new Vector2((1280 - taille.X) / 2, y), couleur,
                0f, Vector2.Zero, echelle, SpriteEffects.None, 0f);
        }

        public override void Dispose()
        {
            _spriteBatch?.Dispose();
            _pixel?.Dispose();
        }
    }
}
