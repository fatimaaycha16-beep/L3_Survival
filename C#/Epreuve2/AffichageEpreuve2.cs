using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival.Epreuve2;

    /// <summary>
    ///affichage de la deuxieem epreuve: comptoir d'ingredients, commande en cours et boutons
    /// </summary>
    public class AffichageEpreuve2
    {
        // zones cliquables(lues par world1Trial2scene pour tester les clics souris)
        public Rectangle ZoneComptoir { get; init; }
        public Rectangle BoutonPreparer { get; init; }
        public Rectangle BoutonPoubelle { get; init; }
        public Rectangle BoutonServir { get; init; }

        // un logo par ingredient du comptoir
        private Texture2D[] _logos;

        public AffichageEpreuve2()
        {
            ZoneComptoir = new Rectangle(20, 85, 700, 300);
            BoutonPreparer = new Rectangle(500, 395, 100, 35);
            BoutonPoubelle = new Rectangle(610, 395, 100, 35);
            BoutonServir = new Rectangle(720, 395, 110, 35);
            _logos = null;
        }

        /// <summary>
        /// essaie de charger une image du dossier Content/Epreuve2 (sans extension). Renvoie null si introuvable.
        /// </summary>
        private Texture2D Charger(ContentManager content, string nom)
        {
            if (nom == null||nom == "")
            {
                return null;
            }
            // les photos qui on comme nom java.png deviennet "java",et les nom en majuscule "Reseau" deviennet "reseau"
            string nomFichier = nom.ToLowerInvariant();     
            try
            {
                return content.Load<Texture2D>("Epreuve2/" + nomFichier);
            }
            catch
            {
                Console.WriteLine("[IMAGE MANQUANTE] " + nomFichier);
                return null;
            }
        }

        /// <summary>
        /// charge les images des ingredients dont l'affichage est "logo". 
        ///si une image est absente on garde null et on affichera le nom a la place(pour que l jeu ne plante pas)
        /// </summary>
        public void ChargerLogos(ContentManager content, List<Ingredient> comptoir)
        {
            _logos = new Texture2D[comptoir.Count];
            for (int i = 0; i < comptoir.Count; i++)
            {
                _logos[i] = null;
                if (comptoir[i].AfficherLogo)
                {
                    //1le nom d'image du xml,2 sinon le nom de la competence
                    _logos[i] = Charger(content, comptoir[i].Image);
                    if (_logos[i] == null)
                    {
                        _logos[i] = Charger(content, comptoir[i].Nom);
                    }
                    if (_logos[i] == null)
                    {
                        Console.WriteLine("[IMAGE MANQUANTE] "+comptoir[i].Image +"/ "+comptoir[i].Nom);
                    }
                }
            }
        }

        /// <summary>
        /// rectangle de la carte numero i(du piege ou competence)du comptoir, il ya 5 cartes par ligne
        /// la scene utilise aussi cette methode pour les clics
        /// </summary>
        public Rectangle RectangleCarte(int i)
        {
            int col = i % 5;
            int lig = i / 5;
            return new Rectangle(ZoneComptoir.X + 20 + col * 134, ZoneComptoir.Y + 60 + lig * 120, 124, 105);
        }

        /// <summary>
        /// ecrit un texte aux coordonees indiquees
        /// </summary>
        private void Ecrire(SpriteBatch spriteBatch, SpriteFont font, string texte, int x, int y, Color couleur)
        {
            if (font == null)
            {
                return;
            }
            spriteBatch.DrawString(font, texte, new Vector2(x, y), couleur);
        }

        /// <summary>
        /// ecrit un texte centre dans un rectangle
        /// </summary>
        private void EcrireDans(SpriteBatch spriteBatch, SpriteFont font, string texte, Rectangle zone, Color couleur)
        {
            if (font == null)
            {
                return;
            }
            Vector2 taille = font.MeasureString(texte);
            Vector2 position = new Vector2(zone.X + (zone.Width - taille.X) / 2, zone.Y + (zone.Height - taille.Y) / 2);
            spriteBatch.DrawString(font, texte, position, couleur);
        }

        /// <summary>
        /// dessine tout l'ecran de l'epreuve 2
        /// </summary>
        public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font, EpreuveAtelierCV epreuve)
        {
            if (epreuve == null)
            {
                return;
            }

            // en tete(vies et CV servis)
            Ecrire(spriteBatch, font, "Vies : " + epreuve.Vies + "     CV servis : " + epreuve.CVServis + "/" + epreuve.CVAServir, 20, 8, Color.White);

            // barre de temps(la commande en cours)
            CommandeCV commande = epreuve.CommandeEnCours;
            if (commande != null)
            {
                Ecrire(spriteBatch, font, commande.ToString(), 20, 32, Color.Gold);
                spriteBatch.Draw(pixel, new Rectangle(20, 62, 500, 12), Color.DarkSlateGray);
                if (commande.TempsTotal > 0)
                {
                    float progression = MathHelper.Clamp(commande.Progression, 0f, 1f);
                    spriteBatch.Draw(pixel, new Rectangle(20, 62, (int)(500 * progression), 12), Color.OrangeRed);
                }
            }

            //dessiner le comptoir
            spriteBatch.Draw(pixel, ZoneComptoir, new Color(40, 40, 55));
            Ecrire(spriteBatch, font, "Comptoir", ZoneComptoir.X + 20, ZoneComptoir.Y + 15, Color.LightGray);
            for (int i = 0; i < epreuve.Comptoir.Count; i++)
            {
                Ingredient ingredient = epreuve.Comptoir[i];
                Rectangle carte = RectangleCarte(i);

                // carte verte si l'ingredient est deja sur la planche
                Color fond = new Color(70, 70, 95);
                if (epreuve.Planche.Ingredients.Contains(ingredient))
                {
                    fond = Color.DarkGreen;
                }
                spriteBatch.Draw(pixel, carte, fond);

                if (_logos != null && i < _logos.Length && _logos[i] != null)
                {
                    //pour conserver les proportions de l image et la centre dans la carte
                    Texture2D logo = _logos[i];
                    int zoneL = carte.Width - 16;
                    int zoneH = carte.Height - 16;
                    float echelleL = (float)zoneL / logo.Width;
                    float echelleH = (float)zoneH / logo.Height;
                    float echelle = echelleL;
                    if (echelleH < echelleL)
                    {
                        echelle = echelleH;
                    }
                    int largeur = (int)(logo.Width * echelle);
                    int hauteur = (int)(logo.Height * echelle);
                    spriteBatch.Draw(logo, new Rectangle(carte.X + (carte.Width - largeur) / 2, carte.Y + (carte.Height - hauteur) / 2, largeur, hauteur), Color.White);
                }
                else
                {
                    EcrireDans(spriteBatch, font, ingredient.Nom, carte, Color.White);
                }
            }

            // planche de selection (3selections max)
            for (int k = 0; k < PlancheAssemblage.TailleMax; k++)
            {
                Rectangle emplacement = new Rectangle(20 + k * 160, 395, 150, 35);
                Color couleur = new Color(55, 55, 70);
                if (epreuve.Planche.EstPreparee)
                {
                    couleur = Color.Goldenrod;
                }
                spriteBatch.Draw(pixel, emplacement, couleur);
                if (k < epreuve.Planche.Ingredients.Count)
                {
                    EcrireDans(spriteBatch, font, epreuve.Planche.Ingredients[k].Nom, emplacement, Color.White);
                }
            }

            // boutons (preparer n'est actif que si la planche est pleine(et aussi doit etre preparee))
            Color couleurPreparer = Color.DimGray;
            if (epreuve.Planche.EstPleine && !epreuve.Planche.EstPreparee)
            {
                couleurPreparer = Color.SteelBlue;
            }
            spriteBatch.Draw(pixel, BoutonPreparer, couleurPreparer);
            EcrireDans(spriteBatch, font, "Preparer", BoutonPreparer, Color.White);

            spriteBatch.Draw(pixel, BoutonPoubelle, Color.Firebrick);
            EcrireDans(spriteBatch, font, "Jeter", BoutonPoubelle, Color.White);

            spriteBatch.Draw(pixel, BoutonServir, Color.SeaGreen);
            EcrireDans(spriteBatch, font, "Servir", BoutonServir, Color.White);
        }
    }