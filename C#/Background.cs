using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival
{
    //fond defilant
    public class Background
    {
        //texture du fond
        private readonly Texture2D _texture;
        //position y
        private readonly float _posY;
        //vitesse de base
        private readonly float _vitesseBase;
        //echelle
        private readonly float _scale;
        //largeur ecran
        private readonly int _largeurEcran;

        //decalage x
        private float _decalageX;

        //largeur d une tuile
        private float LargeurTuile =>
            _texture.Width * _scale;

        //constructeur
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

        //met a jour le decalage
        public void Update(
            GameTime gameTime,
            float multiplicateurVitesse = 1f)
        {
            //temps ecoule
            float dt =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            //deplace le fond
            _decalageX -=
                _vitesseBase * multiplicateurVitesse * dt * 60f;

            //boucle du decalage
            if (_decalageX <= -LargeurTuile)
            {
                _decalageX += LargeurTuile;
            }
        }

        //dessine le fond
        public void Draw(SpriteBatch spriteBatch)
        {
            float x = _decalageX;

            //repete les tuiles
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