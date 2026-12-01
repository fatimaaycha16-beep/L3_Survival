using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using L3_Survival.Core;
using L3_Survival.Scenes;

namespace L3_Survival
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;

        // Gestionnaire des scènes
        private SceneManager? _sceneManager;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);

            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }
        
        // Permet de changer la scène active du jeu
        public void ChangeScene(Scene nouvelleScene)
        {
            _sceneManager?.ChangeScene(nouvelleScene);
        }

        protected override void Initialize()
        {
            // Création du gestionnaire de scènes
            _sceneManager = new SceneManager();

            // Affichage du menu au démarrage
            _sceneManager.ChangeScene(new MenuScene(this));

            base.Initialize();
        }

        protected override void Update(GameTime gameTime)
        {
            // Fermer le jeu avec la touche Echap
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Mise à jour de la scène active
            _sceneManager?.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            // Couleur de fond temporaire
            GraphicsDevice.Clear(Color.DarkSlateBlue);

            // Dessin de la scène active
            _sceneManager?.Draw(gameTime);

            base.Draw(gameTime);
        }
    }
}