using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

// ============================================================================
// AffichageEpreuve2.cs  (NOUVEAU FICHIER - il n'existait pas)
// POURQUOI : World1Trial2Scene declare "private AffichageEpreuve2 _affichage" et utilise
//   ZoneComptoir, BoutonPreparer, BoutonPoubelle, BoutonServir et Draw(...), mais la classe n'avait jamais ete ecrite.
// ROLE : uniquement DESSINER l'epreuve 2 et dire OU sont les zones cliquables. Aucune regle de jeu ici
//   (les regles sont dans EpreuveAtelierCV), comme le cours separe les donnees et les comportements (chap. 14 p.161).
// Fenetre 850 x 500 (Game1.Largeur / Game1.Hauteur).
// Syntaxe du cours uniquement : proprietes { get; init; }, tableaux "new Texture2D[n]", foreach, if, List<T>.
// ============================================================================
// ----------------------------------------------------------------------------
// [MODIF] CHARGEMENT DES IMAGES (derniere modification)
//   AVANT   : ChargerLogos faisait   content.Load<Texture2D>("Assets/Ingredients/" + comptoir[i].Image)
//             -> ce dossier n'existe pas dans Content.mgcb, donc toutes les images etaient "manquantes".
//   MAINTENANT : les images sont dans  Content/Epreuve2/  (bug, cloud, git, java, pizza, python, reseau,
//             sablier, someil, sql, web). Dans Content.mgcb elles s'appellent "Epreuve2/java.png", et en C#
//             on charge SANS l'extension : Load<Texture2D>("Epreuve2/java") (comme le reste du jeu : "cat_walk_side").
//   POURQUOI : sinon le jeu ne trouve aucune image et affiche seulement les noms.
//   [AJOUT] methode privee Charger(...) : essaie d'abord le nom du fichier lu dans jeu.xml (champ Image),
//             sans ".png" et en minuscules ; si ca echoue, essaie le NOM de la competence (ex "Java" -> "java").
//             Si rien ne marche on renvoie null et on affiche le nom (le jeu ne plante pas).
//   [MODIF] Draw : AVANT le logo etait etire dans tout le rectangle (image deformee si elle n'est pas carree).
//             MAINTENANT on garde les proportions (echelle = le plus petit des deux rapports largeur/hauteur)
//             et on centre l'image dans la carte.
//   [MODIF] namespace : L3_Survival.Epreuve2 (comme les autres classes du dossier Epreuve2 chez toi).
// ----------------------------------------------------------------------------
namespace L3_Survival.Epreuve2;

    /// <summary>
    /// Affichage de l'atelier CV : comptoir d'ingredients, commande en cours, planche, boutons
    /// </summary>
    public class AffichageEpreuve2
    {
        // zones cliquables (la scene les lit pour tester les clics)
        public Rectangle ZoneComptoir { get; init; }
        public Rectangle BoutonPreparer { get; init; }
        public Rectangle BoutonPoubelle { get; init; }
        public Rectangle BoutonServir { get; init; }

        // un logo par ingredient du comptoir (meme index que epreuve.Comptoir), null si pas d'image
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
            if (nom == null || nom == "")
            {
                return null;
            }
            // "Java.png" -> "java" ; "Reseau" -> "reseau" (les fichiers sont en minuscules et sans accent)
            string sansExtension = nom.Replace(".png", "").Replace("\u00e9", "e").Replace("\u00e8", "e");
            try
            {
                return content.Load<Texture2D>("Epreuve2/" + sansExtension);
            }
            catch
            {
            }
            try
            {
                return content.Load<Texture2D>("Epreuve2/" + sansExtension.ToLower());
            }
            catch
            {
            }
            return null;
        }

        /// <summary>
        /// Charge les images des ingredients dont l'affichage est "logo". Si une image est absente
        /// on garde null et on affichera le nom a la place (le jeu ne plante pas).
        /// </summary>
        public void ChargerLogos(ContentManager content, List<Ingredient> comptoir)
        {
            _logos = new Texture2D[comptoir.Count];
            for (int i = 0; i < comptoir.Count; i++)
            {
                _logos[i] = null;
                if (comptoir[i].AfficherLogo)
                {
                    // 1) le nom d'image du xml, 2) sinon le nom de la competence
                    _logos[i] = Charger(content, comptoir[i].Image);
                    if (_logos[i] == null)
                    {
                        _logos[i] = Charger(content, comptoir[i].Nom);
                    }
                    if (_logos[i] == null)
                    {
                        Console.WriteLine("[IMAGE MANQUANTE] " + comptoir[i].Image + " / " + comptoir[i].Nom);
                    }
                }
            }
        }

        /// <summary>
        /// Rectangle de la carte numero i du comptoir : 5 cartes par ligne.
        /// La scene utilise AUSSI cette methode pour les clics, donc dessin et clic restent toujours alignes.
        /// </summary>
        public Rectangle RectangleCarte(int i)
        {
            int col = i % 5;
            int lig = i / 5;
            return new Rectangle(ZoneComptoir.X + 20 + col * 134, ZoneComptoir.Y + 60 + lig * 120, 124, 105);
        }

        /// <summary>
        /// ecrit un texte (rien si la police n'est pas chargee)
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

            // en-tete : vies et CV servis
            Ecrire(spriteBatch, font, "Vies : " + epreuve.Vies + "     CV servis : " + epreuve.CVServis + "/" + epreuve.CVAServir, 20, 8, Color.White);

            // commande en cours + barre de temps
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

            // comptoir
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
                    // [MODIF] AVANT : Draw(_logos[i], Rectangle(carte.X+10, carte.Y+10, largeur-20, hauteur-20)) -> image deformee
                    // MAINTENANT : on garde les proportions de l'image et on la centre dans la carte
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

            // planche : 3 emplacements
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

            // boutons : Preparer n'est actif que si la planche est pleine et pas encore preparee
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