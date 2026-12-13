using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using L3_Survival.scene;

namespace L3_Survival.Epreuve2;

/// <summary>
/// Scène de l'épreuve 2 (atelier CV) : relie la logique (EpreuveAtelierCV) et l'affichage (AffichageEpreuve2).
/// </summary>
public class World1Trial2Scene : Scene
{
    private EpreuveAtelierCV _epreuve;
    private AffichageEpreuve2 _affichage;
    private MouseState _ancienneSouris;
    private KeyboardState _ancienClavier;
    private string _messageEtat;

    // AJOUT : fin d'épreuve gérée dans la scène (gagnée ou perdue), on attend Entrée pour revenir au menu
    private bool _terminee;
    private bool _gagnee;

    public World1Trial2Scene(Game1 game) : base(game)
    {
        _affichage = new AffichageEpreuve2();
        _messageEtat = "";
    }

    public override void LoadContent()
    {
        JeuData.AtelierCV atelier = Game._AtelierCV;
        JeuData.Course course = Game._Course;

        // la création de l'épreuve se fait seulement si le XML contient les données
        if (atelier != null && course != null)
        {
            // note : on reprend les vies restantes de la course (Game._Vies)
            _epreuve = new EpreuveAtelierCV(atelier, course, Game._Vies);

            // AJOUT : AVANT ChargerLogos n'était jamais appelée, donc aucun logo ne s'affichait.
            _affichage.ChargerLogos(Game.Content, _epreuve.Comptoir);
        }
        _ancienneSouris = Mouse.GetState();
        _ancienClavier = Keyboard.GetState();
    }

    public override void Update(GameTime gameTime)
    {
        // CHANGÉ : AVANT Game.RetourCourse() ; APRÈS Game.LancerCourse() (même rôle, nom plus clair)
        if (_epreuve == null)
        {
            Game.LancerCourse();
            return;
        }

        KeyboardState clavier = Keyboard.GetState();
        MouseState souris = Mouse.GetState();
        bool entree = clavier.IsKeyDown(Keys.Enter) && _ancienClavier.IsKeyUp(Keys.Enter);
        bool clic = souris.LeftButton == ButtonState.Pressed
                    && _ancienneSouris.LeftButton == ButtonState.Released;
        _ancienClavier = clavier;
        _ancienneSouris = souris;

        // CHANGÉ : AVANT une TransitionScene puis new MenuScene(Game) ; cette classe a été supprimée.
        // APRÈS : on affiche le message dans cette scène et Entrée ramène au menu.
        if (_terminee)
        {
            if (entree)
                Game.ChangeScene(new MenuScene(Game));   // dernière instruction de la méthode
            return;
        }

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _epreuve.MettreAJour(dt);

        // CHANGÉ : EstGagnee() et EstPerdue() sont devenues des propriétés (sans parenthèses),
        // comme EstPleine et EstPreparee de la planche.
        if (_epreuve.EstGagnee)
        {
            _terminee = true;
            _gagnee = true;
            return;
        }
        if (_epreuve.EstPerdue)
        {
            _terminee = true;
            _gagnee = false;
            return;
        }

        if (clic)
        {
            Point pos = souris.Position;

            // clic sur un ingrédient du comptoir
            for (int i = 0; i < _epreuve.Comptoir.Count; i++)
            {
                Rectangle carte = _affichage.RectangleCarte(i);
                if (carte.Contains(pos))
                {
                    _epreuve.ChoisirIngredient(_epreuve.Comptoir[i]);
                    return;
                }
            }
            if (_affichage.BoutonPreparer.Contains(pos))
            {
                _epreuve.Preparer();
            }
            else if (_affichage.BoutonPoubelle.Contains(pos))
            {
                _epreuve.Jeter();
            }
            else if (_affichage.BoutonServir.Contains(pos))
            {
                ResultatCV res = _epreuve.Servir();
                _messageEtat = "Resultat : " + res;
            }
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        // CHANGÉ : AVANT GraphicsDevice.Clear(...) ; Scene n'a pas de GraphicsDevice.
        // APRÈS : on dessine un rectangle plein avec le pixel de Game1.
        spriteBatch.Draw(Game._Pixel, new Rectangle(0, 0, Game1.Largeur, Game1.Hauteur), new Color(22, 20, 28));

        _affichage.Draw(spriteBatch, Game._Pixel, Game._Font, _epreuve);

        if (!string.IsNullOrEmpty(_messageEtat))
        {
            spriteBatch.DrawString(Game._Font, _messageEtat, new Vector2(60, Game1.Hauteur - 40), Color.Yellow);
        }

        // AJOUT : écran de fin d'épreuve
        if (_terminee)
        {
            spriteBatch.Draw(Game._Pixel, new Rectangle(0, 0, Game1.Largeur, Game1.Hauteur), Color.Black * 0.7f);
            if (_gagnee)
            {
                EcrireCentre(spriteBatch, "ATELIER CV TERMINE !", 170, 1.4f, Color.Gold);
                EcrireCentre(spriteBatch, "Bravo, tu as servi tous les CV demandes", 250, 0.9f, Color.White);
            }
            else
            {
                EcrireCentre(spriteBatch, "ECHEC EPREUVE 2", 170, 1.4f, Color.OrangeRed);
                EcrireCentre(spriteBatch, "Tu n'as plus de vies", 250, 0.9f, Color.White);
            }
            EcrireCentre(spriteBatch, "Entree : retour au menu", 340, 0.7f, Color.LightGray);
        }
    }
}