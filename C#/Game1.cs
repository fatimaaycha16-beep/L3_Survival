using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Xsl; //pour les fichier xslt  cest pour transformer les xml avec les feuilles xslt

namespace L3_Survival;

using L3_Survival.Core;
using L3_Survival.Scenes;
using L3_Survival.Models;

    /// <summary>
    /// Classe principale du jeu L3_Survival.
    /// Elle ne contient plus la logique d'une epreuve : elle cree la fenetre,
    /// charge les regles depuis jeu.xml (via XMLManager), sauvegarde les parties
    /// dans joueur.xml (via XMLManager) + genere les exports XSLT, et confie tout le reste
    /// au SceneManager (menu, epreuves, victoire...).
    /// </summary>
    public class Game1 : Game {

        // Gestionnaire des scenes du jeu.
        private readonly SceneManager _sceneManager = new SceneManager();

        // gere la fenetre (taille, plein ecran) et le peripherique graphique.
        private GraphicsDeviceManager _graphics;

        // contient les donnees globales du jeu lues dans jeu.xml (_Titre, _ViesInitiales, listeMonde).
        private JeuData _donneesJeu;

        // regles de l'epreuve 1 (la course).
        private JeuData.Course _course;

        // regles de l'epreuve 2 (temps par CV, nombre de CV, competences = ingredients).
        private JeuData.AtelierCV _atelierCV;

        // regles de l'epreuve 3 (recruteur, vitesse de chute...).
        private JeuData.Entretien _entretien;

        // identifiant (idP) de la partie en cours dans joueur.xml (vide tant que rien n'est sauvegarde)
        private string _idPartieCourante = String.Empty;

        // Taille fixe de la fenetre en pixels.
        private const int Largeur = 1280;
        private const int Hauteur = 720;

        /// <summary>
        /// Regles de la course lues dans jeu.xml (null si le XML n'a pas pu etre lu).
        /// Utilise par les scenes (ex : World1Trial1Scene).
        /// </summary>
        public JeuData.Course Course => _course;

        /// <summary>
        /// Regles de l'atelier CV (epreuve 2) lues dans jeu.xml (null si le XML n'a pas pu etre lu).
        /// </summary>
        public JeuData.AtelierCV AtelierCV => _atelierCV;

        /// <summary>
        /// Regles de l'entretien final (epreuve 3) lues dans jeu.xml (null si le XML n'a pas pu etre lu).
        /// </summary>
        public JeuData.Entretien Entretien => _entretien;

        /// <summary>
        /// Message d'erreur si jeu.xml n'a pas pu etre lu (null si tout va bien).
        /// </summary>
        public string ErreurXml { get; private set; }

        /// <summary>
        /// Nombre de vies au depart, lu dans jeu.xml (3 par defaut).
        /// </summary>
        public int ViesDepart {
            get {
                if (_donneesJeu != null)
                    return _donneesJeu._ViesInitiales;
                else
                    return 3; // valeur par defaut si le XML n'est pas charge
            }
        }

        // Titre de la fenetre, lu dans jeu.xml.
        private string TitreJeu {
            get {
                if (_donneesJeu != null && !string.IsNullOrWhiteSpace(_donneesJeu._Titre))
                    return _donneesJeu._Titre;
                else
                    return "L3 Survival"; // titre par defaut
            }
        }

        /// <summary>
        /// Constructeur de Game1 : taille de la fenetre, dossier Content et curseur souris visible.
        /// </summary>
        public Game1() {
            _graphics = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = Largeur, PreferredBackBufferHeight = Hauteur };

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        /// <summary>
        /// Permet de changer la scene actuellement affichee.
        /// </summary>
        public void ChangeScene(Scene nouvelleScene) {
            _sceneManager.ChangeScene(nouvelleScene);
        }

        /// <summary>
        /// Methode generique : parcourt les mondes et retourne la premiere epreuve du type T
        /// (ex : ExtraireEpreuve&lt;JeuData.Course&gt;(jeu)). Retourne null si elle n'existe pas.
        /// </summary>
        private static T ExtraireEpreuve<T>(JeuData jeu) where T : JeuData.Epreuve {
            if (jeu == null || jeu.listeMonde == null) return null;
            foreach (JeuData.Monde monde in jeu.listeMonde) {
                if (monde == null || monde.listeEpreuve == null) continue;
                foreach (JeuData.Epreuve epreuve in monde.listeEpreuve) {
                    if (epreuve is T trouvee) return trouvee;
                }
            }
            return null;
        }

        /// <summary>
        /// Charge XML/jeu.xml via XMLManager et recupere les regles des 3 epreuves.
        /// </summary>
        protected override void Initialize() {
            string cheminXml = Path.Combine(ObtenirDossierProjet(), "XML", "jeu.xml");
            if (!File.Exists(cheminXml)) {
                ErreurXml = "Fichier introuvable : " + cheminXml;
                Console.WriteLine(ErreurXml);
            }
            else {
                try {
                    var xmlManager = new XMLManager<JeuData>();
                    _donneesJeu = xmlManager.Load(cheminXml);
                }
                catch (Exception ex) {
                    // on garde le message pour l'afficher et on l'ecrit dans erreur_xml.txt
                    ErreurXml = ex.Message;
                    if (ex.InnerException != null)
                        ErreurXml += " / " + ex.InnerException.Message;
                    File.WriteAllText("erreur_xml.txt", ex.ToString());
                    Console.WriteLine(ex);
                }
                _course = ExtraireEpreuve<JeuData.Course>(_donneesJeu);
                _atelierCV = ExtraireEpreuve<JeuData.AtelierCV>(_donneesJeu);
                _entretien = ExtraireEpreuve<JeuData.Entretien>(_donneesJeu);

                // tests console : on verifie que les epreuves 2 et 3 sont bien lues
                Console.WriteLine(_atelierCV);
                Console.WriteLine(_entretien);
                if (_entretien != null)
                    EpreuveEntretien.TestConsole(_entretien);
                if (_atelierCV != null && _course != null)
                    EpreuveAtelierCV.TestConsole(_atelierCV, _course);
            }
            base.Initialize();
        }

        /// <summary>
        /// Met le titre de la fenetre et demarre le jeu sur le menu principal.
        /// Chaque scene charge elle-meme ses textures.
        /// </summary>
        protected override void LoadContent() {
            Window.Title = TitreJeu;
            ChangeScene(new MenuScene(this));
        }

        /// <summary>
        /// Commence une nouvelle partie : la prochaine sauvegarde creera une nouvelle
        /// &lt;partie&gt; dans joueur.xml (appele au debut de la course).
        /// </summary>
        public void NouvellePartie() {
            _idPartieCourante = String.Empty;
        }

        /// <summary>
        /// Sauvegarde la fin d'une epreuve dans joueur.xml (via XMLManager) : ajoute un &lt;resultat&gt;
        /// a la partie en cours, met a jour score, duree et progression, puis genere les exports XSLT.
        /// Reprend la methode SauvegarderPartie de la course pour qu'elle serve aux 3 epreuves.
        /// </summary>
        public void SauvegarderEpreuve(JeuData.Epreuve epreuve, bool reussie, int viesRestantes, int erreurs,
            int duree, int points, JoueurData.Partie.Statut statut, List<string> offresIdO = null) {
            JoueurData.Resultat resultat = new JoueurData.Resultat {
                _Epreuve = epreuve._IdE,
                _Reussie = reussie,
                _ViesPerdues = ViesDepart - viesRestantes,
                _Erreurs = erreurs,
                _Duree = duree
            };
            SauvegarderPartie(epreuve, viesRestantes, duree, points, statut, offresIdO, resultat);
        }

        /// <summary>
        /// Le joueur quitte une epreuve avant la fin (Echap) : la partie est enregistree "abandonnee".
        /// </summary>
        public void AbandonnerPartie(JeuData.Epreuve epreuve, int viesRestantes, int duree, List<string> offresIdO = null) {
            SauvegarderPartie(epreuve, viesRestantes, duree, 0, JoueurData.Partie.Statut.ABANDONNEE, offresIdO, null);
        }

        //on a ajouter ca pour garder les donner dun joueur pandant une partie donc on va sovgarder sont score et nbvies
        private void SauvegarderPartie(JeuData.Epreuve epreuve, int viesRestantes, int duree, int points,
            JoueurData.Partie.Statut statut, List<string> offresIdO, JoueurData.Resultat resultat) {
            if (epreuve == null)
                return;

            try {
                string dossierProjet = ObtenirDossierProjet();
                string cheminJoueur = Path.Combine(dossierProjet, "XML", "joueur.xml");

                XMLManager<JoueurData> joueurManager = new XMLManager<JoueurData>();
                JoueurData profil = File.Exists(cheminJoueur)
                    ? joueurManager.Load(cheminJoueur)
                    : new JoueurData { _IdJ = "01", _Pseudo = "Joueur" };

                // on retrouve la partie en cours, sinon on en cree une nouvelle
                JoueurData.Partie partie = null;
                foreach (JoueurData.Partie p in profil._Parties.listePartie) {
                    if (p._IdP == _idPartieCourante)
                        partie = p;
                }
                if (partie == null) {
                    string prochainIdP = (profil._Parties.listePartie.Count + 1).ToString("D2");
                    partie = new JoueurData.Partie { _IdP = prochainIdP };
                    profil._Parties.listePartie.Add(partie);
                    _idPartieCourante = prochainIdP;
                }

                partie._Statut = statut;
                partie._Score += points;
                partie._Duree += duree;
                partie._Progression._EpreuveCourante = epreuve._IdE;
                partie._Progression._ViesRestantes = viesRestantes;
                if (offresIdO != null)
                    partie._Progression.listeOffreCollectee = new List<string>(offresIdO);
                if (resultat != null)
                    partie.listeResultat.Add(resultat);

                joueurManager.Save(cheminJoueur, profil);

                GenererExportsXslt(dossierProjet, cheminJoueur);
            }
            catch (Exception ex) {
                Console.WriteLine("[erreur de sauvegarde] " + ex.Message);
            }
        }

        //execute les 3 transformations XSLT demandees dans un dossier HTML a cote du code
        private static void GenererExportsXslt(string dossierProjet, string cheminJoueur) {
            string dossierHtml = Path.Combine(dossierProjet, "HTML");
            Directory.CreateDirectory(dossierHtml);

            string xslJoueur = Path.Combine(dossierProjet, "XSLT", "joueur.xsl");
            string xslHistorique = Path.Combine(dossierProjet, "XSLT", "historique.xsl");
            string xslHiscores = Path.Combine(dossierProjet, "XSLT", "hiscores.xsl");

            string htmlJoueur = Path.Combine(dossierHtml, "joueur.html");
            string historiqueXml = Path.Combine(dossierHtml, "historique.xml");
            string htmlHiscores = Path.Combine(dossierHtml, "hiscores.html");

            TransformerXslt(cheminJoueur, xslJoueur, htmlJoueur);
            TransformerXslt(cheminJoueur, xslHistorique, historiqueXml);
            TransformerXslt(historiqueXml, xslHiscores, htmlHiscores);
        }

        //methode utilitaire pour charger une feuille .xsl et transformer un fichier XML
        private static void TransformerXslt(string cheminEntree, string cheminXsl, string cheminSortie) {
            if (!File.Exists(cheminEntree) || !File.Exists(cheminXsl))
                return;

            XslCompiledTransform transform = new XslCompiledTransform();
            transform.Load(cheminXsl);
            transform.Transform(cheminEntree, cheminSortie);
        }

        // on a ajouter cette methpde pour que les classe de xml cree por les fichier de xslt serons sovgarder
        // (remonte de bin/Debug/net9.0 jusqu'au dossier du projet)
        private static string ObtenirDossierProjet() {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 4; i++) {
                DirectoryInfo parent = Directory.GetParent(dir);
                if (parent == null) break;
                dir = parent.FullName;
            }
            return dir;
        }

        /// <summary>
        /// Met a jour la scene active.
        /// </summary>
        protected override void Update(GameTime gameTime) {
            _sceneManager.Update(gameTime);
            base.Update(gameTime);
        }

        /// <summary>
        /// Efface l'ecran puis dessine la scene active.
        /// </summary>
        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.Black);
            _sceneManager.Draw(gameTime);
            base.Draw(gameTime);
        }
    }
