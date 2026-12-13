using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using L3_Survival.scene;

namespace L3_Survival.Epreuve2;

/// <summary>
/// scene de l epreuve2(atelier CV) relie la logique(epreuveAtelierCV) et l'affichage(affichageEpreuve2)
/// </summary>
public class World1Trial2Scene : Scene
{
    private EpreuveAtelierCV _epreuve;
    private AffichageEpreuve2 _affichage;
    private MouseState _ancienneSouris;
    private KeyboardState _ancienClavier;
    // message de retour affiche en bas apres une action, resultat d'un CV servi par ex
    private string _messageEtat;

    //fin d épreuve gérée dans la scene (gagnée/perdue)
    private bool _terminee;
    private bool _gagnee;

    public World1Trial2Scene(Game1 game) : base(game)
    {
        _affichage = new AffichageEpreuve2();
        _messageEtat = "";
    }

    //// <summary>
    /// initialise l'atelier CV a partir des donnees xml et charge les logos du comptoir
    /// </summary>
    public override void LoadContent()
    {
        JeuData.AtelierCV atelier = Game._AtelierCV;
        JeuData.Course course = Game._Course;

        // la création de l épreuve se fait seulement si le xml contient les données
        if (atelier != null && course != null)
        {
            //on reprend les vies restantes de la course
            _epreuve = new EpreuveAtelierCV(atelier, course, Game._Vies);
            //affiche le logo 
            _affichage.ChargerLogos(Game.Content, _epreuve.Comptoir);
        }
        _ancienneSouris = Mouse.GetState();
        _ancienClavier = Keyboard.GetState();
    }
    
    /// <summary>
    ///met a jour le etat de l'epreuve a fonction des appuis clavier
    /// </summary>
    public override void Update(GameTime gameTime)
    {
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

        //une fois l epreuve finie seule la touche Entree permet de revenir au menu
        if (_terminee)
        {
            if (entree)
            {
                Game.ChangeScene(new MenuScene(Game));
            }
            return;
        }

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _epreuve.MettreAJour(dt);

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

        if(clic)
        {
            Point pos = souris.Position; 
            //clic sur un ingrédient du comptoir et le selectionne
            for (int i = 0; i < _epreuve.Comptoir.Count; i++)
            {
                Rectangle carte = _affichage.RectangleCarte(i);
                if (carte.Contains(pos))
                {
                    _epreuve.ChoisirIngredient(_epreuve.Comptoir[i]);
                    return;
                }
            }
            
            //actions des boutons de latelier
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
    
    /// <summary>
    ///dessine l atelier CV et le message d'etat et l'ecran de fin si l'epreuve est terminee.
    /// </summary>
    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Game._Pixel, new Rectangle(0, 0, Game1.Largeur, Game1.Hauteur), new Color(22, 20, 28));

        _affichage.Draw(spriteBatch, Game._Pixel, Game._Font, _epreuve);

        if (!string.IsNullOrEmpty(_messageEtat))
        {
            spriteBatch.DrawString(Game._Font, _messageEtat, new Vector2(60, Game1.Hauteur - 40), Color.Yellow);
        }

        //ecran de fin d'epreuve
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