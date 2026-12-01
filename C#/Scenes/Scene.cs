using Microsoft.Xna.Framework;

namespace L3_Survival.Core
{
    /// <summary>
    /// Classe abstraite représentant une scène du jeu.
    ///
    /// Toutes les scènes (menu, épreuves, victoire...)
    /// hériteront de cette classe.
    ///
    /// Elle impose une structure commune :
    /// Initialiser, mettre à jour et dessiner.
    /// </summary>
    public abstract class Scene
    {
        // Référence vers le jeu principal.
        protected Game1 Game;

        /// <summary>
        /// Constructeur de la scène.
        /// On lui transmet le jeu principal pour
        /// accéder à ses ressources et services.
        /// </summary>
        protected Scene(Game1 game)
        {
            Game = game;
        }

        /// <summary>
        /// Initialise les éléments de la scène.
        /// Exemple : position du chat, offres, obstacles...
        /// </summary>
        public virtual void Initialize()
        {
        }

        /// <summary>
        /// Met à jour la scène à chaque image.
        /// Exemple : déplacement du joueur et collisions.
        /// </summary>
        public abstract void Update(GameTime gameTime);

        /// <summary>
        /// Dessine les éléments visibles de la scène.
        /// Exemple : personnage, décor et interface.
        /// </summary>
        public abstract void Draw(GameTime gameTime);

        /// <summary>
        /// Libère les ressources utilisées par la scène.
        /// </summary>
        public virtual void Dispose()
        {
        }
    }
}