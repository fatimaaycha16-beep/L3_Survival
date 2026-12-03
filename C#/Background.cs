using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival
{
    public class Background
    {
        private readonly Texture2D _texture;
        private readonly float _posY;
        private readonly float _scale;
        private readonly float _vitesseBase;
        private readonly int _largeurEcran;
        private readonly float _espacement;   // vide entre deux copies de l'image (en pixels)
        private readonly Color _couleur;      // teinte (plus sombre/bleutée = plus lointain)

        private float _decalage;

        // Distance entre le début d'une copie de l'image et le début de la suivante
        private float Pas => _texture.Width * _scale + _espacement;

        public Background(Texture2D texture, float posY, float vitesseBase, float scale,
                          int largeurEcran, float espacement = 0f, Color? couleur = null)
        {
            _texture = texture;
            _posY = posY;
            _vitesseBase = vitesseBase;
            _scale = scale;
            _largeurEcran = largeurEcran;
            _espacement = espacement;
            _couleur = couleur ?? Color.White;
            _decalage = 0f;
        }

        public void Update(GameTime gameTime, float multiplicateurVitesse = 1f)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _decalage += _vitesseBase * multiplicateurVitesse * dt * 60f;
            _decalage %= Pas;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // On répète l'image autant de fois que nécessaire pour remplir toute la largeur
            for (float x = -_decalage; x < _largeurEcran; x += Pas)
            {
                spriteBatch.Draw(
                    _texture,
                    new Vector2(x, _posY),
                    null,
                    _couleur,
                    0f,
                    Vector2.Zero,
                    _scale,
                    SpriteEffects.None,
                    0f
                );
            }
        }
    }
}