using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using L3_Survival.Core;
using L3_Survival.Models;

namespace L3_Survival.Scenes
{
    /// <summary>
    /// Monde 1 - Epreuve 2 : l'atelier CV ("Master CV Chef").
    /// Cette scene ne fait qu'AFFICHER l'objet EpreuveAtelierCV (la logique est dans Models).
    /// Etape 4 : affichage + chrono. Etape 5 : clics + messages + fin d'epreuve.
    /// </summary>
    public class World1Trial2Scene : Scene
    {
        // Couleurs de l'interface (inspirees de la maquette)
        private static readonly Color COULEUR_FOND = new Color(24, 20, 16);
        private static readonly Color COULEUR_PANNEAU = new Color(38, 32, 26);
        private static readonly Color COULEUR_BORD = new Color(200, 130, 30);
        private static readonly Color COULEUR_ORANGE = new Color(240, 150, 20);
        private static readonly Color COULEUR_VERT = new Color(30, 130, 90);

        // Zones de l'ecran
        private readonly Rectangle _zoneBandeau = new Rectangle(40, 20, 1200, 70);
        private readonly Rectangle _zoneTicket = new Rectangle(40, 105, 1200, 150);
        private readonly Rectangle _zoneComptoir = new Rectangle(40, 275, 700, 425);
        private readonly Rectangle _zonePlanche = new Rectangle(760, 275, 480, 425);

        // Boutons de la planche
        private readonly Rectangle _boutonPreparer = new Rectangle(780, 555, 350, 55);
        private readonly Rectangle _boutonPoubelle = new Rectangle(1145, 555, 75, 55);
        private readonly Rectangle _boutonServir = new Rectangle(780, 625, 440, 55);

        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private SpriteFont _font;
        private Texture2D _coeurPlein;
        private Texture2D _coeurVide;

        // image de chaque ingredient (cle = nom du fichier), null si l'image manque
        private Dictionary<String, Texture2D> _imagesIngredients = new Dictionary<String, Texture2D>();

        // la logique de l'epreuve
        private EpreuveAtelierCV _epreuve;
        private int _viesMax;

        // position de chaque carte du comptoir (meme ordre que _epreuve._Comptoir)
        private List<Rectangle> _cartesComptoir = new List<Rectangle>();

        // etats precedents pour detecter un nouveau clic / un nouvel appui
        private MouseState _ancienneSouris;
        private KeyboardState _ancienClavier;

        // message affiche quelques secondes sous la planche (ex : "CV accepte !")
        private String _message = "";
        private Color _couleurMessage = Color.White;
        private float _tempsMessage;
        private const float DUREE_MESSAGE = 2.5f;

        // duree de l'epreuve (secondes) et sauvegarde unique du resultat dans joueur.xml
        private float _temps;
        private bool _resultatSauvegarde = false;

        public World1Trial2Scene(Game1 game) : base(game)
        {
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
            _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _font = Game.Content.Load<SpriteFont>("Fonts/GameFont");
            // un caractere absent de la police (ex : apostrophe typographique) sera remplace par '?'
            _font.DefaultCharacter = '?';
            _coeurPlein = Game.Content.Load<Texture2D>("icon_heart_full");
            _coeurVide = Game.Content.Load<Texture2D>("icon_heart_empty");

            // on part de l'etat actuel pour ne pas compter un clic deja en cours
            _ancienneSouris = Mouse.GetState();
            _ancienClavier = Keyboard.GetState();

            // Si le XML n'a pas pu etre lu, on ne peut pas lancer l'epreuve
            if (Game.AtelierCV == null || Game.Course == null)
                return;

            _viesMax = Game.ViesDepart;
            _epreuve = new EpreuveAtelierCV(Game.AtelierCV, Game.Course, _viesMax);

            // Chargement des images des ingredients
            foreach (Ingredient ingredient in _epreuve._Comptoir)
            {
                _imagesIngredients[ingredient._Image] = ChargerImage("Assets/Ingredients/" + ingredient._Image);
            }

            // Placement des cartes du comptoir : 2 rangees de 5
            int largeurCarte = 124;
            int hauteurCarte = 160;
            int espace = 10;
            for (int i = 0; i < _epreuve._Comptoir.Count; i++)
            {
                int colonne = i % 5;
                int rangee = i / 5;
                int x = _zoneComptoir.X + 20 + colonne * (largeurCarte + espace);
                int y = _zoneComptoir.Y + 60 + rangee * (hauteurCarte + espace);
                _cartesComptoir.Add(new Rectangle(x, y, largeurCarte, hauteurCarte));
            }
        }

        /// <summary>
        /// Charge une image ; si elle n'existe pas (pas encore dans Content.mgcb),
        /// on retourne null et on dessinera une case de couleur a la place.
        /// </summary>
        private Texture2D ChargerImage(String nom)
        {
            try
            {
                return Game.Content.Load<Texture2D>(nom);
            }
            catch (Exception)
            {
                Console.WriteLine("[IMAGE MANQUANTE] " + nom);
                return null;
            }
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState clavier = Keyboard.GetState();
            MouseState souris = Mouse.GetState();

            bool clic = souris.LeftButton == ButtonState.Pressed
                        && _ancienneSouris.LeftButton == ButtonState.Released;
            bool entree = clavier.IsKeyDown(Keys.Enter) && _ancienClavier.IsKeyUp(Keys.Enter);
            bool toucheR = clavier.IsKeyDown(Keys.R) && _ancienClavier.IsKeyUp(Keys.R);
            bool toucheF2 = clavier.IsKeyDown(Keys.F2) && _ancienClavier.IsKeyUp(Keys.F2);
            Point position = new Point(souris.X, souris.Y);

            _ancienneSouris = souris;
            _ancienClavier = clavier;

            if (clavier.IsKeyDown(Keys.Escape))
            {
                // epreuve quittee avant la fin : partie "abandonnee" dans joueur.xml
                if (_epreuve != null && !_resultatSauvegarde)
                {
                    _resultatSauvegarde = true;
                    Game.AbandonnerPartie(Game.AtelierCV, _epreuve._Vies, (int)_temps);
                }
                Game.ChangeScene(new MenuScene(Game));
                return;
            }

            if (_epreuve == null)
                return;

            // RACCOURCI DE TEST : F2 = epreuve 2 reussie directement (a retirer pour le rendu final)
            if (toucheF2)
            {
                AllerEpreuve3();
                return;
            }

            // Fin de l'epreuve : on sauvegarde le resultat une seule fois dans joueur.xml
            if (_epreuve.EstGagnee || _epreuve.EstPerdue)
                SauvegarderResultat();

            // Fin de l'epreuve : on attend que le joueur choisisse la suite
            if (_epreuve.EstGagnee)
            {
                if (entree)
                    AllerEpreuve3();
                return;
            }
            if (_epreuve.EstPerdue)
            {
                if (toucheR)
                    Game.ChangeScene(new World1Trial2Scene(Game)); // on recommence l'epreuve 2
                return;
            }

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _temps += dt;
            if (_tempsMessage > 0)
                _tempsMessage -= dt;

            // le chrono : si le temps est ecoule, l'epreuve enleve une vie
            int viesAvant = _epreuve._Vies;
            _epreuve.MettreAJour(dt);
            if (_epreuve._Vies < viesAvant)
                AfficherMessage("Temps écoulé ! Le recruteur est parti...", Color.Red);

            if (clic)
                GererClic(position);
        }

        /// <summary>
        /// Regarde sur quoi le joueur a clique : un ingredient du comptoir,
        /// le bouton Preparer, la poubelle ou le bouton Servir.
        /// </summary>
        private void GererClic(Point position)
        {
            // 1) un ingredient du comptoir
            for (int i = 0; i < _cartesComptoir.Count; i++)
            {
                if (_cartesComptoir[i].Contains(position))
                {
                    bool ajoute = _epreuve.ChoisirIngredient(_epreuve._Comptoir[i]);
                    if (!ajoute && _epreuve._Planche.EstPleine)
                        AfficherMessage("La planche est pleine (3 ingrédients max)", Color.Orange);
                    return;
                }
            }

            // 2) le bouton Preparer
            if (_boutonPreparer.Contains(position))
            {
                if (_epreuve.Preparer())
                    AfficherMessage("CV préparé ! Tu peux le servir.", Color.LightGreen);
                else
                    AfficherMessage("Il faut 3 ingrédients pour préparer le CV", Color.Orange);
                return;
            }

            // 3) la poubelle
            if (_boutonPoubelle.Contains(position))
            {
                _epreuve.Jeter();
                AfficherMessage("Planche vidée", Color.LightGray);
                return;
            }

            // 4) le bouton Servir
            if (_boutonServir.Contains(position) && _epreuve.CommandeEnCours != null)
            {
                ResultatCV resultat = _epreuve.Servir();
                switch (resultat)
                {
                    case ResultatCV.REUSSI:
                        AfficherMessage("CV accepté ! Le recruteur est conquis.", Color.LightGreen);
                        break;
                    case ResultatCV.PIEGE:
                        AfficherMessage("Piège ! Ton CV contenait un ingrédient périmé.", Color.Red);
                        break;
                    case ResultatCV.MAUVAIS_INGREDIENTS:
                        AfficherMessage("Raté : ce ne sont pas les compétences demandées.", Color.Red);
                        break;
                    case ResultatCV.PAS_PREPARE:
                        AfficherMessage("Prépare d'abord ton CV !", Color.Orange);
                        break;
                    case ResultatCV.TEMPS_ECOULE:
                        AfficherMessage("Trop tard !", Color.Red);
                        break;
                }
            }
        }

        /// <summary>
        /// Passe a l'epreuve 3 en affichant d'abord un ecran de transition.
        /// </summary>
        private void AllerEpreuve3()
        {
            Game.ChangeScene(new TransitionScene(Game,
                "ÉPREUVE 2 RÉUSSIE !",
                "Ton CV est prêt. Place à l'entretien final !",
                new World1Trial3Scene(Game)));
        }

        /// <summary>
        /// Enregistre le resultat de l'atelier CV dans joueur.xml (via Game1.SauvegarderEpreuve).
        /// Score : 100 points par CV servi, + 50 par vie restante si l'epreuve est reussie.
        /// </summary>
        private void SauvegarderResultat()
        {
            if (_resultatSauvegarde)
                return;
            _resultatSauvegarde = true;

            bool reussie = _epreuve.EstGagnee;
            int score = _epreuve._CVServis * 100 + (reussie ? _epreuve._Vies * 50 : 0);
            JoueurData.Partie.Statut statut = reussie
                ? JoueurData.Partie.Statut.ENCOURS    // la partie continue avec l'entretien
                : JoueurData.Partie.Statut.TERMINEE;  // plus de vies (R relance l'epreuve)

            Game.SauvegarderEpreuve(Game.AtelierCV, reussie, _epreuve._Vies, _viesMax - _epreuve._Vies,
                (int)_temps, score, statut);
        }

        private void AfficherMessage(String texte, Color couleur)
        {
            _message = texte;
            _couleurMessage = couleur;
            _tempsMessage = DUREE_MESSAGE;
        }

        public override void Draw(GameTime gameTime)
        {
            Game.GraphicsDevice.Clear(COULEUR_FOND);
            _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);

            if (_epreuve == null)
            {
                Ecrire("Erreur : impossible de lire l'atelier CV dans jeu.xml", new Vector2(80, 300), 1f, Color.White);
                if (Game.ErreurXml != null)
                    Ecrire(Game.ErreurXml, new Vector2(80, 350), 0.6f, Color.Orange);
                _spriteBatch.End();
                return;
            }

            DessinerBandeau();
            DessinerTicket();
            DessinerComptoir();
            DessinerPlanche();
            DessinerFinEpreuve();

            _spriteBatch.End();
        }

        // ---------------------------------------------------------------
        // Bandeau du haut : monde/epreuve, titre, vies, CV servis
        // ---------------------------------------------------------------
        private void DessinerBandeau()
        {
            DessinerPanneau(_zoneBandeau);

            Rectangle badge = new Rectangle(_zoneBandeau.X + 15, _zoneBandeau.Y + 17, 240, 36);
            _spriteBatch.Draw(_pixel, badge, COULEUR_ORANGE);
            EcrireCentre("MONDE 1 - ÉPREUVE 2", badge, 0.65f, Color.Black);

            Ecrire("MASTER CV CHEF", new Vector2(_zoneBandeau.X + 275, _zoneBandeau.Y + 17), 1.1f, COULEUR_ORANGE);

            // coeurs
            for (int i = 0; i < _viesMax; i++)
            {
                Texture2D coeur = i < _epreuve._Vies ? _coeurPlein : _coeurVide;
                _spriteBatch.Draw(coeur, new Rectangle(_zoneBandeau.X + 820 + i * 40, _zoneBandeau.Y + 18, 34, 34), Color.White);
            }

            String cvServis = "CV servis : " + _epreuve._CVServis + "/" + _epreuve._CVAServir;
            Ecrire(cvServis, new Vector2(_zoneBandeau.X + 970, _zoneBandeau.Y + 20), 0.85f, Color.White);
        }

        // ---------------------------------------------------------------
        // Ticket : l'offre en cours, les ingredients demandes et le chrono
        // ---------------------------------------------------------------
        private void DessinerTicket()
        {
            DessinerPanneau(_zoneTicket);

            CommandeCV commande = _epreuve.CommandeEnCours;
            if (commande == null)
            {
                Ecrire("Plus de commande !", new Vector2(_zoneTicket.X + 30, _zoneTicket.Y + 50), 1f, Color.White);
                return;
            }

            // avatar du recruteur (pas encore d'image : un carre)
            Rectangle avatar = new Rectangle(_zoneTicket.X + 20, _zoneTicket.Y + 20, 85, 85);
            _spriteBatch.Draw(_pixel, avatar, COULEUR_ORANGE * 0.3f);
            EcrireCentre("?", avatar, 1.5f, COULEUR_ORANGE);

            int numeroTicket = _epreuve._CVServis + 1;
            Ecrire("TICKET #" + numeroTicket.ToString("00"), new Vector2(_zoneTicket.X + 125, _zoneTicket.Y + 15), 0.7f, Color.Gray);
            Ecrire(commande._Poste.ToUpper(), new Vector2(_zoneTicket.X + 125, _zoneTicket.Y + 40), 1.3f, COULEUR_ORANGE);

            // "recette demandee" a droite
            Ecrire("RECETTE DEMANDÉE :", new Vector2(_zoneTicket.X + 700, _zoneTicket.Y + 15), 0.7f, COULEUR_ORANGE);
            int x = _zoneTicket.X + 700;
            foreach (Ingredient ingredient in commande._IngredientsDemandes)
            {
                Rectangle etiquette = new Rectangle(x, _zoneTicket.Y + 50, 150, 40);
                _spriteBatch.Draw(_pixel, etiquette, Color.Black * 0.5f);
                EcrireCentre(ingredient._Nom, etiquette, 0.7f, Color.White);
                x += 160;
            }

            // barre de temps (devient rouge quand il reste peu de temps)
            Rectangle barre = new Rectangle(_zoneTicket.X + 20, _zoneTicket.Y + 120, 1160, 12);
            _spriteBatch.Draw(_pixel, barre, Color.Black * 0.6f);
            Color couleurBarre = commande.Progression > 0.25f ? COULEUR_ORANGE : Color.Red;
            _spriteBatch.Draw(_pixel, new Rectangle(barre.X, barre.Y, (int)(barre.Width * commande.Progression), barre.Height), couleurBarre);
        }

        // ---------------------------------------------------------------
        // Comptoir : les 10 ingredients (logo seul ou nom seul selon le XML)
        // ---------------------------------------------------------------
        private void DessinerComptoir()
        {
            DessinerPanneau(_zoneComptoir);
            Ecrire("COMPTOIR DES INGRÉDIENTS", new Vector2(_zoneComptoir.X + 20, _zoneComptoir.Y + 15), 0.85f, Color.White);
            Ecrire("Clique pour ajouter au CV", new Vector2(_zoneComptoir.X + 470, _zoneComptoir.Y + 22), 0.55f, Color.Gray);

            for (int i = 0; i < _epreuve._Comptoir.Count; i++)
            {
                DessinerCarteIngredient(_epreuve._Comptoir[i], _cartesComptoir[i]);
            }
        }

        /// <summary>
        /// Dessine une carte d'ingredient : fond noir, l'image en haut
        /// et le nom en minuscules en dessous.
        /// </summary>
        private void DessinerCarteIngredient(Ingredient ingredient, Rectangle carte)
        {
            // on grise la carte si l'ingredient est deja sur la planche
            bool dejaPose = _epreuve._Planche._Ingredients.Contains(ingredient);
            float opacite = dejaPose ? 0.35f : 1f;

            // fond noir avec une fine bordure grise
            _spriteBatch.Draw(_pixel, carte, Color.DimGray * opacite);
            _spriteBatch.Draw(_pixel, new Rectangle(carte.X + 2, carte.Y + 2, carte.Width - 4, carte.Height - 4), Color.Black);

            // l'image dans le haut de la carte (si elle existe)
            Texture2D image = _imagesIngredients[ingredient._Image];
            Rectangle zoneImage = new Rectangle(carte.X + 8, carte.Y + 8, carte.Width - 16, carte.Height - 48);
            if (image != null)
                DessinerImageAjustee(image, zoneImage, Color.White * opacite);

            // le nom en minuscules en bas de la carte
            String nom = ingredient._Nom.ToLower();
            Rectangle zoneNom = new Rectangle(carte.X, carte.Bottom - 38, carte.Width, 32);
            float echelle = Math.Min(0.6f, (carte.Width - 12) / _font.MeasureString(nom).X);
            EcrireCentre(nom, zoneNom, echelle, Color.White * opacite);
        }

        // ---------------------------------------------------------------
        // Planche d'assemblage + boutons Preparer / poubelle / Servir
        // ---------------------------------------------------------------
        private void DessinerPlanche()
        {
            PlancheAssemblage planche = _epreuve._Planche;

            DessinerPanneau(_zonePlanche);
            Ecrire("PLANCHE D'ASSEMBLAGE", new Vector2(_zonePlanche.X + 20, _zonePlanche.Y + 15), 0.85f, COULEUR_ORANGE);
            Ecrire(planche._Ingredients.Count + "/" + PlancheAssemblage.TAILLE_MAX,
                new Vector2(_zonePlanche.X + 410, _zonePlanche.Y + 15), 0.85f, COULEUR_ORANGE);

            // la planche (3 emplacements)
            Rectangle zone = new Rectangle(_zonePlanche.X + 20, _zonePlanche.Y + 65, 440, 180);
            _spriteBatch.Draw(_pixel, zone, Color.Black * 0.4f);

            if (planche.EstVide)
            {
                EcrireCentre("[ Assiette vide ]", zone, 0.8f, Color.Gray);
            }
            else
            {
                for (int i = 0; i < planche._Ingredients.Count; i++)
                {
                    Rectangle emplacement = new Rectangle(zone.X + 15 + i * 142, zone.Y + 25, 125, 150);
                    DessinerCarteIngredient(planche._Ingredients[i], emplacement);
                }
            }

            // ligne de message sous la planche (le message recent, sinon "CV PRET")
            Rectangle ligneMessage = new Rectangle(zone.X, zone.Bottom + 2, zone.Width, 30);
            if (_tempsMessage > 0)
            {
                float echelle = Math.Min(0.7f, (ligneMessage.Width - 10) / _font.MeasureString(_message).X);
                EcrireCentre(_message, ligneMessage, echelle, _couleurMessage);
            }
            else if (planche._EstPreparee)
            {
                EcrireCentre("CV PRÊT !", ligneMessage, 0.7f, Color.LightGreen);
            }

            // boutons (Servir est grise tant que le CV n'est pas prepare)
            DessinerBouton(_boutonPreparer, "PRÉPARER", COULEUR_ORANGE, planche.EstPleine && !planche._EstPreparee);
            DessinerBouton(_boutonPoubelle, "X", Color.DimGray, !planche.EstVide);
            DessinerBouton(_boutonServir, "SERVIR AU RECRUTEUR", COULEUR_VERT, planche._EstPreparee);
        }

        // ---------------------------------------------------------------
        // Ecran de fin : epreuve reussie ou perdue
        // ---------------------------------------------------------------
        private void DessinerFinEpreuve()
        {
            if (!_epreuve.EstGagnee && !_epreuve.EstPerdue)
                return;

            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.7f);

            Rectangle cadre = new Rectangle(290, 230, 700, 220);
            Color fond = _epreuve.EstGagnee ? new Color(20, 80, 40) : new Color(90, 20, 20);
            _spriteBatch.Draw(_pixel, cadre, fond);

            String titre;
            String aide;
            if (_epreuve.EstGagnee)
            {
                titre = "ÉPREUVE 2 RÉUSSIE !";
                aide = "Ton CV est prêt. Entrée : continuer";
            }
            else
            {
                titre = "GAME OVER";
                aide = "R : recommencer     Échap : menu";
            }

            EcrireCentre(titre, new Rectangle(cadre.X, cadre.Y + 30, cadre.Width, 60), 1.5f, Color.White);
            EcrireCentre("CV servis : " + _epreuve._CVServis + "/" + _epreuve._CVAServir,
                new Rectangle(cadre.X, cadre.Y + 105, cadre.Width, 40), 0.9f, Color.White);
            EcrireCentre(aide, new Rectangle(cadre.X, cadre.Y + 155, cadre.Width, 40), 0.8f, Color.LightGray);
        }

        // ---------------------------------------------------------------
        // Petites fonctions de dessin reutilisees partout
        // ---------------------------------------------------------------
        private void DessinerPanneau(Rectangle zone)
        {
            // bordure orange de 2 pixels puis le fond du panneau
            _spriteBatch.Draw(_pixel, zone, COULEUR_BORD);
            _spriteBatch.Draw(_pixel, new Rectangle(zone.X + 2, zone.Y + 2, zone.Width - 4, zone.Height - 4), COULEUR_PANNEAU);
        }

        private void DessinerBouton(Rectangle zone, String texte, Color couleur, bool actif)
        {
            Color fond = actif ? couleur : couleur * 0.35f;
            _spriteBatch.Draw(_pixel, zone, fond);
            EcrireCentre(texte, zone, 0.8f, actif ? Color.White : Color.White * 0.5f);
        }

        /// <summary>
        /// Dessine une image dans une zone en gardant ses proportions (sans la deformer).
        /// </summary>
        private void DessinerImageAjustee(Texture2D image, Rectangle zone, Color teinte)
        {
            float echelle = Math.Min((float)zone.Width / image.Width, (float)zone.Height / image.Height);
            int largeur = (int)(image.Width * echelle);
            int hauteur = (int)(image.Height * echelle);
            Rectangle destination = new Rectangle(zone.X + (zone.Width - largeur) / 2,
                zone.Y + (zone.Height - hauteur) / 2, largeur, hauteur);
            _spriteBatch.Draw(image, destination, teinte);
        }

        private void Ecrire(String texte, Vector2 position, float echelle, Color couleur)
        {
            _spriteBatch.DrawString(_font, texte, position, couleur, 0f, Vector2.Zero, echelle, SpriteEffects.None, 0f);
        }

        private void EcrireCentre(String texte, Rectangle zone, float echelle, Color couleur)
        {
            Vector2 taille = _font.MeasureString(texte) * echelle;
            Vector2 position = new Vector2(zone.X + (zone.Width - taille.X) / 2, zone.Y + (zone.Height - taille.Y) / 2);
            Ecrire(texte, position, echelle, couleur);
        }

        public override void Dispose()
        {
            _spriteBatch?.Dispose();
            _pixel?.Dispose();
        }
    }
}
