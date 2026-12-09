using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival
{
    // Le chat contrôlé par le joueur. Il hérite de Entity (Position, Width, Height)
    public class Joueur : Entity
    {
        private const float Gravite = 900f;
        private const float ForceSaut = -420f;

        private float _vitesseX;
        private float _vitesseY;
        private float _solY;
        private bool _estAuSol;
        private Rectangle _zoneJeu; // limites de l'écran

        // la vitesse ne peut pas être négative
        public float VitesseX
        {
            get { return _vitesseX; }
            set { _vitesseX = value >= 0 ? value : 0; }
        }
        public Joueur(float x, float y, int width, int height, float solY)
            : base(x, y, width, height)
        {
            _solY = solY;
            _vitesseX = 240f;
            _vitesseY = 0f;
            _estAuSol = true;
            _zoneJeu = Rectangle.Empty;
        }

        // définit la zone où le chat peut aller
        public void SetZoneJeu(Rectangle zone)
        {
            _zoneJeu = zone;
        }

        public void Update(GameTime gameTime) {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            KeyboardState clavier = Keyboard.GetState();

            // déplacement horizontal
            if (clavier.IsKeyDown(Keys.Left) || clavier.IsKeyDown(Keys.Q))
                Position.X -= _vitesseX * dt;
            if (clavier.IsKeyDown(Keys.Right) || clavier.IsKeyDown(Keys.D))
                Position.X += _vitesseX * dt;

            // saut, seulement si on est au sol
            if ((clavier.IsKeyDown(Keys.Space) || clavier.IsKeyDown(Keys.Up)) && _estAuSol) {
                _vitesseY = ForceSaut;
                _estAuSol = false;
            }

            // gravité
            _vitesseY += Gravite * dt;
            Position.Y += _vitesseY * dt;

            // collision avec le sol
            if (Position.Y >= _solY - Height) {
                Position.Y = _solY - Height;
                _vitesseY = 0f;
                _estAuSol = true;
            }

            // le chat reste dans l'écran (comme Player.cs du prof)
            if (_zoneJeu.Width > 0)
                Position.X = Math.Clamp(Position.X, _zoneJeu.Left, _zoneJeu.Right - Width);
        }
    }
}