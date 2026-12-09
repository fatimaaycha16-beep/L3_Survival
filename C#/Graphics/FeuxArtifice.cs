using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival.Graphics
{
    /// <summary>
    /// Une particule de feu d'artifice : un petit carre de couleur qui vole puis s'eteint.
    /// C'est une struct IMMUABLE (readonly, voir le cours C#) : pour la faire avancer,
    /// on ne la modifie pas, on cree une nouvelle particule avec les nouvelles valeurs.
    /// </summary>
    public readonly struct Particule(Vector2 position, Vector2 vitesse, Color couleur, float vie, float vieMax)
    {
        public Vector2 Position { get; init; } = position;
        public Vector2 Vitesse { get; init; } = vitesse;
        public Color Couleur { get; init; } = couleur;

        // temps de vie restant et temps de vie de depart (en secondes)
        public float Vie { get; init; } = vie;
        public float VieMax { get; init; } = vieMax;

        public bool EstMorte => Vie <= 0;

        // entre 1 (vient de naitre) et 0 (eteinte) : sert a la faire disparaitre en douceur
        public float Opacite => Vie / VieMax;

        /// <summary>
        /// Retourne la particule une fraction de seconde plus tard :
        /// elle avance, la gravite la fait retomber, et elle perd de la vie.
        /// </summary>
        public Particule Avancer(float dt)
        {
            const float GRAVITE = 120f;
            Vector2 nouvelleVitesse = new Vector2(Vitesse.X * 0.98f, Vitesse.Y + GRAVITE * dt);
            return new Particule(Position + nouvelleVitesse * dt, nouvelleVitesse, Couleur, Vie - dt, VieMax);
        }
    }

    /// <summary>
    /// Gere plusieurs feux d'artifice : chaque explosion cree des dizaines de particules
    /// qui partent en cercle dans toutes les directions.
    /// </summary>
    public class FeuxArtifice
    {
        private static readonly Color[] COULEURS =
        {
            Color.Gold, Color.OrangeRed, Color.DeepSkyBlue, Color.LimeGreen, Color.HotPink, Color.White
        };

        private readonly Random _hasard = new Random();
        private List<Particule> _particules = new List<Particule>();

        /// <summary>
        /// Fait exploser un feu d'artifice au point (x, y).
        /// </summary>
        public void Lancer(float x, float y)
        {
            Color couleur = COULEURS[_hasard.Next(COULEURS.Length)];
            int nombre = 60;

            for (int i = 0; i < nombre; i++)
            {
                // angle reparti sur tout le cercle + vitesse un peu au hasard
                float angle = MathHelper.TwoPi * i / nombre;
                float vitesse = 120f + (float)_hasard.NextDouble() * 160f;
                Vector2 direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                float vie = 1.2f + (float)_hasard.NextDouble() * 0.8f;

                _particules.Add(new Particule(new Vector2(x, y), direction * vitesse, couleur, vie, vie));
            }
        }

        /// <summary>
        /// Lance un feu d'artifice a un endroit au hasard dans la zone donnee.
        /// </summary>
        public void LancerAuHasard(Rectangle zone)
        {
            float x = zone.X + (float)_hasard.NextDouble() * zone.Width;
            float y = zone.Y + (float)_hasard.NextDouble() * zone.Height;
            Lancer(x, y);
        }

        public void Update(float dt)
        {
            // on remplace chaque particule par sa version "avancee" et on enleve les mortes
            List<Particule> suivantes = new List<Particule>();
            foreach (Particule particule in _particules)
            {
                Particule nouvelle = particule.Avancer(dt);
                if (!nouvelle.EstMorte)
                    suivantes.Add(nouvelle);
            }
            _particules = suivantes;
        }

        /// <summary>
        /// Dessine chaque particule comme un petit carre (pixel = texture blanche 1x1).
        /// </summary>
        public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
        {
            foreach (Particule particule in _particules)
            {
                int taille = particule.Opacite > 0.5f ? 5 : 3;
                Rectangle carre = new Rectangle((int)particule.Position.X, (int)particule.Position.Y, taille, taille);
                spriteBatch.Draw(pixel, carre, particule.Couleur * particule.Opacite);
            }
        }
    }
}
