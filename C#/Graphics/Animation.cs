using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival.Graphics
{
    public class Animation
    {
        // La planche contenant toutes les images
        private Texture2D _texture;

        // Les zones correspondant aux différentes images
        private Rectangle[] _frames;

        // L'indice de l'image actuellement affichée
        private int _currentFrame;

        // Durée d'affichage d'une image
        private float _frameDuration;

        // Temps écoulé depuis la dernière image
        private float _timer;

        public Animation(Texture2D texture, Rectangle[] frames, float frameDuration)
        {
            _texture = texture;
            _frames = frames;
            _frameDuration = frameDuration;

            _currentFrame = 0;
            _timer = 0;
        }

        // Mettre à jour l'animation
        public void Update(GameTime gameTime)
        {
            _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_timer >= _frameDuration)
            {
                _timer = 0;

                _currentFrame++;

                // Revenir à la première image à la fin
                if (_currentFrame >= _frames.Length)
                {
                    _currentFrame = 0;
                }
            }
        }

        // Récupérer l'image actuellement sélectionnée
        public Rectangle CurrentFrame => _frames[_currentFrame];

        // Récupérer la texture complète
        public Texture2D Texture => _texture;
        
        
        public static Rectangle[] CreerFramesHorizontales(
            int nombreFrames,
            int largeurFrame,
            int hauteurFrame)
        {
            Rectangle[] frames = new Rectangle[nombreFrames];

            for (int i = 0; i < nombreFrames; i++)
            {
                frames[i] = new Rectangle(
                    i * largeurFrame,
                    0,
                    largeurFrame,
                    hauteurFrame
                );
            }

            return frames;
        }
    }
}