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

        private float _posX1;
        private float _posX2;

        private float LargeurReelle => _texture.Width * _scale;

        public Background(Texture2D texture, float posY, float vitesseBase, float scale = 1f)
        {
            _texture = texture;
            _posY = posY;
            _vitesseBase = vitesseBase;
            _scale = scale;

            _posX1 = 0f;
            _posX2 = LargeurReelle;
        }

        // multiplicateurVitesse vient de la logique de la Course (liée aux seuils de jeu.xml)
        public void Update(GameTime gameTime, float multiplicateurVitesse = 1f)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float deplacement = _vitesseBase * multiplicateurVitesse * dt * 60f;

            _posX1 -= deplacement;
            _posX2 -= deplacement;

            if (_posX1 <= -LargeurReelle)
            {
                _posX1 = _posX2 + LargeurReelle;
            }

            if (_posX2 <= -LargeurReelle)
            {
                _posX2 = _posX1 + LargeurReelle;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(
                _texture,
                new Vector2(_posX1, _posY),
                null,
                Color.White,
                0f,
                Vector2.Zero,
                _scale,
                SpriteEffects.None,
                0f
            );

            spriteBatch.Draw(
                _texture,
                new Vector2(_posX2, _posY),
                null,
                Color.White,
                0f,
                Vector2.Zero,
                _scale,
                SpriteEffects.None,
                0f
            );
        }
    }
}