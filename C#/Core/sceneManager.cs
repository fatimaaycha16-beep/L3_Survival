#nullable enable 

using Microsoft.Xna.Framework;
namespace L3_Survival.Core
{
    /// <summary>
    /// Gère les différentes scènes du jeu.
    /// Il permet de changer de scène, de la mettre à jour
    /// et de l'afficher.
    /// </summary>
    public class SceneManager
    {
        // Scène actuellement utilisée.
        private Scene? _currentScene;

        /// <summary>
        /// Retourne la scène actuellement active.
        /// </summary>
        public Scene? CurrentScene => _currentScene;

        /// <summary>
        /// Remplace la scène actuelle par une nouvelle scène.
        /// </summary>
        public void ChangeScene(Scene newScene)
        {
            // On vérifie que la nouvelle scène existe.
            if (newScene == null)
                return;

            // On libère les ressources de l'ancienne scène.
            _currentScene?.Dispose();

            // On mémorise la nouvelle scène.
            _currentScene = newScene;

            // On initialise la nouvelle scène.
            _currentScene.Initialize();
        }

        /// <summary>
        /// Met à jour la scène actuellement active.
        /// </summary>
        ///
        
        public void Update(GameTime gameTime)
        {
            _currentScene?.Update(gameTime);
        }

        /// <summary>
        /// Dessine la scène actuellement active.
        /// </summary>
        public void Draw(GameTime gameTime)
        {
            _currentScene?.Draw(gameTime);
        }
    }
}