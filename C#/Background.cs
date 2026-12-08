using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival
{
    public class Background
    {
        private readonly Texture2D _texture;
        private readonly float _posY;
        private readonly float _vitesseBase;
        private readonly float _scale;
        private readonly int _largeurEcran;

        private float _decalageX;

        private float LargeurTuile =>
            _texture.Width * _scale;

        public Background(
            Texture2D texture,
            float posY,
            float vitesseBase,
            int largeurEcran,
            float scale = 1f)
        {
            _texture = texture;
            _posY = posY;
            _vitesseBase = vitesseBase;
            _largeurEcran = largeurEcran;
            _scale = scale;
            _decalageX = 0f;
        }

        public void Update(
            GameTime gameTime,
            float multiplicateurVitesse = 1f)
        {
            float dt =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            _decalageX -=
                _vitesseBase * multiplicateurVitesse * dt * 60f;

            if (_decalageX <= -LargeurTuile)
            {
                _decalageX += LargeurTuile;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            float x = _decalageX;

            while (x < _largeurEcran)
            {
                spriteBatch.Draw(
                    _texture,
                    new Vector2(x, _posY),
                    null,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    _scale,
                    SpriteEffects.None,
                    0f
                );

                x += LargeurTuile;
            }
        }
    }
}