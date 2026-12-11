using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using L3_Survival.Core;
using L3_Survival.Models;
using L3_Survival.Graphics;

namespace L3_Survival.Scenes
{
    /// <summary>
    /// Les differents moments de l'epreuve 3.
    /// </summary>
    public enum PhaseEntretien { JEU, CONVENTION, PORTAIL, GAME_OVER }

    /// <summary>
    /// Monde 1 - Epreuve 3 : l'entretien final.
    /// Les competences tombent, le chat les attrape (fleches ou Q/D).
    /// La jauge du recruteur se remplit et son visage change selon son humeur.
    /// A 10/10, il remet la Convention de stage puis le portail vers le Monde 2 s'ouvre.
    /// Comme pour l'epreuve 2, la logique est dans Models/EpreuveEntretien.
    /// </summary>
    public class World1Trial3Scene : Scene
    {
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private SpriteFont _font;

        private Texture2D _fond;
        private Texture2D _chatCourse;
        private Texture2D _coeurPlein;
        private Texture2D _coeurVide;
        private Texture2D _convention;
        private Texture2D _portail;

        // un visage par humeur du recruteur
        private Dictionary<JeuData.Recruteur.TypeHumeur, Texture2D> _visages =
            new Dictionary<JeuData.Recruteur.TypeHumeur, Texture2D>();

        // image de chaque competence (cle = nom du fichier)
        private Dictionary<String, Texture2D> _imagesIngredients = new Dictionary<String, Texture2D>();

        private EpreuveEntretien _epreuve;
        private PhaseEntretien _phase = PhaseEntretien.JEU;
        private int _viesMax;

        // animation et sens du chat
        private float _tempsAnimation;
        private bool _regardeAGauche;

        // message affiche quelques secondes
        private String _message = "";
        private Color _couleurMessage = Color.White;
        private float _tempsMessage;

        private KeyboardState _ancienClavier;

        // duree de l'epreuve (secondes) et sauvegarde unique du resultat dans joueur.xml
        private float _temps;
        private bool _resultatSauvegarde = false;

        // feux d'artifice de l'ecran du portail
        private FeuxArtifice _feux = new FeuxArtifice();
        private float _chronoFeux;

        public World1Trial3Scene(Game1 game) : base(game)
        {
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
            _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _font = Game.Content.Load<SpriteFont>("Fonts/GameFont");
            _font.DefaultCharacter = '?';

            _fond = ChargerImage("Assets/Backgrounds/bureau");
            _chatCourse = Game.Content.Load<Texture2D>("Assets/Characters/ChatCourseDroite");
            _coeurPlein = Game.Content.Load<Texture2D>("icon_heart_full");
            _coeurVide = Game.Content.Load<Texture2D>("icon_heart_empty");
            _convention = ChargerImage("Assets/Objects/convention");
            _portail = ChargerImage("Assets/Objects/portail");

            _visages[JeuData.Recruteur.TypeHumeur.ENERVE] = ChargerImage("Assets/Characters/recruteur_enerve");
            _visages[JeuData.Recruteur.TypeHumeur.NEUTRE] = ChargerImage("Assets/Characters/recruteur_neutre");
            _visages[JeuData.Recruteur.TypeHumeur.CONQUIS] = ChargerImage("Assets/Characters/recruteur_conquis");

            _ancienClavier = Keyboard.GetState();

            if (Game.Entretien == null || Game.AtelierCV == null)
                return;

            _viesMax = Game.ViesDepart;
            _epreuve = new EpreuveEntretien(Game.Entretien, Game.AtelierCV, _viesMax);

            foreach (JeuData.Competence competence in Game.AtelierCV._Competences.listeCompetence)
            {
                _imagesIngredients[competence._Image] = ChargerImage("Assets/Ingredients/" + competence._Image);
            }
        }

        /// <summary>
        /// Charge une image ; retourne null si elle manque (on dessinera autre chose a la place).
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

        private bool Appui(KeyboardState clavier, Keys touche)
        {
            return clavier.IsKeyDown(touche) && _ancienClavier.IsKeyUp(touche);
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState clavier = Keyboard.GetState();
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (clavier.IsKeyDown(Keys.Escape))
            {
                // entretien quitte avant la fin : partie "abandonnee" dans joueur.xml
                if (_epreuve != null && !_resultatSauvegarde)
                {
                    _resultatSauvegarde = true;
                    Game.AbandonnerPartie(Game.Entretien, _epreuve._Vies, (int)_temps);
                }
                Game.ChangeScene(new MenuScene(Game));
                return;
            }

            if (_epreuve == null)
            {
                _ancienClavier = clavier;
                return;
            }

            switch (_phase)
            {
                case PhaseEntretien.JEU:
                    MettreAJourJeu(clavier, gameTime, dt);
                    break;

                case PhaseEntretien.CONVENTION:
                    // Entree : on ouvre le portail
                    if (Appui(clavier, Keys.Enter))
                    {
                        _phase = PhaseEntretien.PORTAIL;
                        // trois feux d'artifice tout de suite pour feter ca
                        for (int i = 0; i < 3; i++)
                            _feux.LancerAuHasard(new Rectangle(150, 80, 980, 350));
                    }
                    break;

                case PhaseEntretien.PORTAIL:
                    // un nouveau feu d'artifice toutes les 0,4 secondes
                    _chronoFeux += dt;
                    if (_chronoFeux >= 0.4f)
                    {
                        _chronoFeux = 0;
                        _feux.LancerAuHasard(new Rectangle(100, 60, 1080, 380));
                    }
                    _feux.Update(dt);

                    // Entree : on entre dans le portail (le Monde 2 n'existe pas encore -> menu)
                    if (Appui(clavier, Keys.Enter))
                    {
                        Game.ChangeScene(new MenuScene(Game));
                        return;
                    }
                    break;

                case PhaseEntretien.GAME_OVER:
                    if (Appui(clavier, Keys.R))
                    {
                        Game.ChangeScene(new World1Trial3Scene(Game));
                        return;
                    }
                    break;
            }

            _ancienClavier = clavier;
        }

        private void MettreAJourJeu(KeyboardState clavier, GameTime gameTime, float dt)
        {
            // RACCOURCI DE TEST : F2 = entretien reussi directement (a retirer pour le rendu final)
            if (Appui(clavier, Keys.F2))
            {
                _phase = PhaseEntretien.CONVENTION;
                return;
            }

            // deplacement du chat : fleches, ou Q/D (A aussi au cas ou le clavier est en QWERTY)
            int direction = 0;
            if (clavier.IsKeyDown(Keys.Left) || clavier.IsKeyDown(Keys.Q) || clavier.IsKeyDown(Keys.A))
                direction = -1;
            if (clavier.IsKeyDown(Keys.Right) || clavier.IsKeyDown(Keys.D))
                direction = 1;

            _temps += dt;
            _epreuve.DeplacerJoueur(direction, dt);
            if (direction != 0)
            {
                _tempsAnimation += dt;
                _regardeAGauche = direction < 0;
            }

            if (_tempsMessage > 0)
                _tempsMessage -= dt;

            // la logique de l'epreuve nous dit ce qui s'est passe
            EvenementEntretien evenement = _epreuve.MettreAJour(gameTime);
            switch (evenement)
            {
                case EvenementEntretien.COMPETENCE_ATTRAPEE:
                    AfficherMessage("+1 " + _epreuve._DernierIngredient._Nom + " !", Color.LightGreen);
                    break;
                case EvenementEntretien.PIEGE_ATTRAPE:
                    AfficherMessage("Piège : " + _epreuve._DernierIngredient._Nom + " ! -1 vie", Color.Red);
                    break;
                case EvenementEntretien.COMPETENCE_RATEE:
                    AfficherMessage(_epreuve._DernierIngredient._Nom + " ratée... -1", Color.Orange);
                    break;
            }

            if (_epreuve.EstGagnee)
                _phase = PhaseEntretien.CONVENTION;
            else if (_epreuve.EstPerdue)
                _phase = PhaseEntretien.GAME_OVER;

            // fin de l'entretien : on sauvegarde le resultat une seule fois dans joueur.xml
            if (_epreuve.EstGagnee || _epreuve.EstPerdue)
                SauvegarderResultat();
        }

        /// <summary>
        /// Enregistre le resultat de l'entretien dans joueur.xml (via Game1.SauvegarderEpreuve).
        /// Score : 50 points par point de jauge du recruteur, + 50 par vie restante si l'entretien est reussi.
        /// Entretien reussi = fin du monde 1, la partie est terminee.
        /// </summary>
        private void SauvegarderResultat()
        {
            if (_resultatSauvegarde)
                return;
            _resultatSauvegarde = true;

            bool reussie = _epreuve.EstGagnee;
            int score = _epreuve._Recruteur._Jauge * 50 + (reussie ? _epreuve._Vies * 50 : 0);

            Game.SauvegarderEpreuve(Game.Entretien, reussie, _epreuve._Vies, _viesMax - _epreuve._Vies,
                (int)_temps, score, JoueurData.Partie.Statut.TERMINEE);
        }

        private void AfficherMessage(String texte, Color couleur)
        {
            _message = texte;
            _couleurMessage = couleur;
            _tempsMessage = 1.5f;
        }

        // ===============================================================
        // DESSIN
        // ===============================================================
        public override void Draw(GameTime gameTime)
        {
            Game.GraphicsDevice.Clear(new Color(24, 20, 16));
            _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);

            // fond : le bureau, assombri pour bien voir les competences
            if (_fond != null)
                _spriteBatch.Draw(_fond, new Rectangle(0, 0, 1280, 720), Color.White);
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.55f);

            if (_epreuve == null)
            {
                Ecrire("Erreur : impossible de lire l'entretien dans jeu.xml", new Vector2(80, 300), 1f, Color.White);
                if (Game.ErreurXml != null)
                    Ecrire(Game.ErreurXml, new Vector2(80, 350), 0.6f, Color.Orange);
                _spriteBatch.End();
                return;
            }

            DessinerInterface();
            DessinerObjets();
            DessinerChat();

            if (_tempsMessage > 0)
                EcrireCentre(_message, new Rectangle(0, 560, 1280, 40), 0.9f, _couleurMessage);

            if (_phase == PhaseEntretien.CONVENTION)
                DessinerConvention();
            else if (_phase == PhaseEntretien.PORTAIL)
                DessinerPortail();
            else if (_phase == PhaseEntretien.GAME_OVER)
                DessinerGameOver();

            _spriteBatch.End();
        }

        /// <summary>
        /// Haut de l'ecran : titre, coeurs, jauge de satisfaction et visage du recruteur.
        /// </summary>
        private void DessinerInterface()
        {
            Recruteur recruteur = _epreuve._Recruteur;

            Ecrire("MONDE 1 - ÉPREUVE 3 : L'ENTRETIEN FINAL", new Vector2(30, 20), 0.8f, Color.Orange);

            for (int i = 0; i < _viesMax; i++)
            {
                Texture2D coeur = i < _epreuve._Vies ? _coeurPlein : _coeurVide;
                _spriteBatch.Draw(coeur, new Rectangle(30 + i * 42, 60, 36, 36), Color.White);
            }

            // jauge : 10 cases, couleur selon l'humeur
            Color couleurJauge = Color.Red;
            if (recruteur.Humeur == JeuData.Recruteur.TypeHumeur.NEUTRE)
                couleurJauge = Color.Orange;
            else if (recruteur.Humeur == JeuData.Recruteur.TypeHumeur.CONQUIS)
                couleurJauge = Color.LimeGreen;

            Ecrire("Satisfaction du recruteur : " + recruteur._Jauge + "/" + recruteur._JaugeMax,
                new Vector2(30, 110), 0.7f, Color.White);
            int largeurCase = 52;
            for (int i = 0; i < recruteur._JaugeMax; i++)
            {
                Rectangle caseJauge = new Rectangle(30 + i * (largeurCase + 4), 145, largeurCase, 22);
                Color couleur = i < recruteur._Jauge ? couleurJauge : Color.Black * 0.6f;
                _spriteBatch.Draw(_pixel, caseJauge, couleur);
            }

            // visage du recruteur en haut a droite
            Rectangle cadre = new Rectangle(1000, 15, 250, 250);
            _spriteBatch.Draw(_pixel, cadre, couleurJauge);
            Rectangle interieur = new Rectangle(cadre.X + 4, cadre.Y + 4, cadre.Width - 8, cadre.Height - 8);
            _spriteBatch.Draw(_pixel, interieur, Color.Black);
            Texture2D visage = _visages[recruteur.Humeur];
            if (visage != null)
                DessinerImageAjustee(visage, interieur, Color.White);

            String texteHumeur = "Énervé";
            if (recruteur.Humeur == JeuData.Recruteur.TypeHumeur.NEUTRE)
                texteHumeur = "Neutre / Curieux";
            else if (recruteur.Humeur == JeuData.Recruteur.TypeHumeur.CONQUIS)
                texteHumeur = "Conquis !";
            EcrireCentre(texteHumeur, new Rectangle(cadre.X, cadre.Bottom + 5, cadre.Width, 30), 0.75f, couleurJauge);
        }

        /// <summary>
        /// Les competences qui tombent : carte noire, image et nom en minuscules.
        /// </summary>
        private void DessinerObjets()
        {
            foreach (ObjetTombant objet in _epreuve._Objets)
            {
                Rectangle carte = objet.Bounds;
                _spriteBatch.Draw(_pixel, carte, Color.DimGray);
                _spriteBatch.Draw(_pixel, new Rectangle(carte.X + 2, carte.Y + 2, carte.Width - 4, carte.Height - 4), Color.Black);

                Texture2D image = _imagesIngredients[objet._Ingredient._Image];
                if (image != null)
                    DessinerImageAjustee(image, new Rectangle(carte.X + 6, carte.Y + 6, carte.Width - 12, carte.Height - 34), Color.White);

                String nom = objet._Ingredient._Nom.ToLower();
                float echelle = Math.Min(0.5f, (carte.Width - 8) / _font.MeasureString(nom).X);
                EcrireCentre(nom, new Rectangle(carte.X, carte.Bottom - 28, carte.Width, 24), echelle, Color.White);
            }

            // ligne du sol
            _spriteBatch.Draw(_pixel, new Rectangle(0, EpreuveEntretien.SOL_Y, 1280, 4), Color.Orange * 0.6f);
        }

        /// <summary>
        /// Le chat (meme planche d'animation que la course), retourne quand il va a gauche.
        /// </summary>
        private void DessinerChat()
        {
            const int nombreFrames = 6;
            int largeurFrame = _chatCourse.Width / nombreFrames;
            int frame = (int)(_tempsAnimation * 12f) % nombreFrames;
            Rectangle source = new Rectangle(frame * largeurFrame, 210, largeurFrame, 310);

            Rectangle b = _epreuve._Joueur.Bounds;
            int largeur = 130;
            int hauteur = largeur * 310 / largeurFrame;
            Rectangle destination = new Rectangle(b.Center.X - largeur / 2, b.Bottom - hauteur + 4, largeur, hauteur);

            SpriteEffects effet = _regardeAGauche ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            _spriteBatch.Draw(_chatCourse, destination, source, Color.White, 0f, Vector2.Zero, effet, 0f);
        }

        private void DessinerConvention()
        {
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.8f);
            EcrireCentre("Le recruteur te remet ta Convention de stage !", new Rectangle(0, 30, 1280, 50), 1f, Color.Gold);
            if (_convention != null)
                DessinerImageAjustee(_convention, new Rectangle(440, 100, 400, 520), Color.White);
            EcrireCentre("Entrée : ouvrir le portail", new Rectangle(0, 640, 1280, 40), 0.8f, Color.White);
        }

        /// <summary>
        /// Le portail prend tout l'ecran, avec des feux d'artifice par-dessus.
        /// </summary>
        private void DessinerPortail()
        {
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, 1280, 720), Color.Black);
            if (_portail != null)
                DessinerImagePleinEcran(_portail);

            _feux.Draw(_spriteBatch, _pixel);

            // bandeaux noirs transparents pour que le texte reste lisible
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, 1280, 90), Color.Black * 0.6f);
            _spriteBatch.Draw(_pixel, new Rectangle(0, 640, 1280, 80), Color.Black * 0.6f);
            EcrireCentre("Le portail vers le Monde 2 : Les Examens est ouvert !", new Rectangle(0, 20, 1280, 50), 1f, Color.Gold);
            EcrireCentre("Entrée : traverser le portail", new Rectangle(0, 655, 1280, 40), 0.8f, Color.White);
        }

        private void DessinerGameOver()
        {
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.7f);
            Rectangle cadre = new Rectangle(290, 250, 700, 200);
            _spriteBatch.Draw(_pixel, cadre, new Color(90, 20, 20));
            EcrireCentre("GAME OVER", new Rectangle(cadre.X, cadre.Y + 25, cadre.Width, 60), 1.5f, Color.White);
            EcrireCentre("Le recruteur n'est pas convaincu...", new Rectangle(cadre.X, cadre.Y + 95, cadre.Width, 40), 0.8f, Color.White);
            EcrireCentre("R : recommencer     Échap : menu", new Rectangle(cadre.X, cadre.Y + 140, cadre.Width, 40), 0.7f, Color.LightGray);
        }

        // ===============================================================
        // Petites fonctions de dessin
        // ===============================================================
        private void DessinerImageAjustee(Texture2D image, Rectangle zone, Color teinte)
        {
            float echelle = Math.Min((float)zone.Width / image.Width, (float)zone.Height / image.Height);
            int largeur = (int)(image.Width * echelle);
            int hauteur = (int)(image.Height * echelle);
            Rectangle destination = new Rectangle(zone.X + (zone.Width - largeur) / 2,
                zone.Y + (zone.Height - hauteur) / 2, largeur, hauteur);
            _spriteBatch.Draw(image, destination, teinte);
        }

        /// <summary>
        /// Remplit tout l'ecran avec une image sans la deformer :
        /// on coupe un peu les bords de l'image si ses proportions ne sont pas celles de l'ecran.
        /// </summary>
        private void DessinerImagePleinEcran(Texture2D image)
        {
            float rapportEcran = 1280f / 720f;
            float rapportImage = (float)image.Width / image.Height;
            Rectangle source;
            if (rapportImage < rapportEcran)
            {
                // image trop haute : on coupe en haut et en bas
                int hauteur = (int)(image.Width / rapportEcran);
                source = new Rectangle(0, (image.Height - hauteur) / 2, image.Width, hauteur);
            }
            else
            {
                // image trop large : on coupe a gauche et a droite
                int largeur = (int)(image.Height * rapportEcran);
                source = new Rectangle((image.Width - largeur) / 2, 0, largeur, image.Height);
            }
            _spriteBatch.Draw(image, new Rectangle(0, 0, 1280, 720), source, Color.White);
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
