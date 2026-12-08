using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using L3_Survival.Core;

namespace L3_Survival.Scenes
{
    /// <summary>
    /// Ecran affiche quand l'epreuve 1 (la course) est reussie.
    /// Il felicite le joueur, affiche le nombre d'offres collectees
    /// avec leurs icones, puis annonce l'epreuve 2 (preparer son CV).
    /// </summary>
    public class VictoryScene : Scene
    {
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private Texture2D _fond;
        private Texture2D _offreTexture;
        private SpriteFont _font;

        // Resultat de la course, recu depuis World1Trial1Scene
        private int _offresCollectees;
        private int _offresTotal;

        // Bouton pour passer a l'epreuve 2
        private Rectangle _boutonContinuer;

        // Etats precedents pour detecter un nouvel appui
        private KeyboardState _ancienClavier;
        private MouseState _ancienneSouris;

        public VictoryScene(Game1 game, int offresCollectees, int offresTotal) : base(game)
        {
            _offresCollectees = offresCollectees;
            _offresTotal = offresTotal;
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);

            _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _fond = Game.Content.Load<Texture2D>("Assets/Backgrounds/Menu");
            _offreTexture = Game.Content.Load<Texture2D>("Assets/Objects/offre");
            _font = Game.Content.Load<SpriteFont>("Fonts/GameFont");

            _boutonContinuer = new Rectangle(440, 590, 400, 65);

            // On initialise les etats avec l'etat actuel pour ne pas
            // valider tout de suite si une touche est deja enfoncee.
            _ancienClavier = Keyboard.GetState();
            _ancienneSouris = Mouse.GetState();
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState clavier = Keyboard.GetState();
            MouseState souris = Mouse.GetState();

            bool entreeAppuyee = clavier.IsKeyDown(Keys.Enter) && _ancienClavier.IsKeyUp(Keys.Enter);

            bool clicSurBouton = souris.LeftButton == ButtonState.Pressed
                                 && _ancienneSouris.LeftButton == ButtonState.Released
                                 && _boutonContinuer.Contains(souris.X, souris.Y);

            _ancienClavier = clavier;
            _ancienneSouris = souris;

            if (entreeAppuyee || clicSurBouton)
            {
                // L'epreuve 2 n'existe pas encore : pour l'instant on revient au menu.
                // A l'etape 4, on remplacera par : new World1Trial2Scene(Game)
                Game.ChangeScene(new MenuScene(Game));
            }
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            // Fond du menu assombri
            _spriteBatch.Draw(_fond, new Rectangle(0, 0, 1280, 720), Color.White);
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.6f);

            // Cadre central
            Rectangle cadre = new Rectangle(190, 70, 900, 610);
            _spriteBatch.Draw(_pixel, cadre, new Color(20, 80, 40) * 0.9f);

            // Textes
            EcrireCentre("FÉLICITATIONS !", 110, 2f, Color.Gold);
            EcrireCentre("Épreuve 1 réussie", 200, 1.2f, Color.White);
            EcrireCentre("Bravo, tu as collecté " + _offresCollectees + " offres sur " + _offresTotal,
                280, 1f, Color.White);

            DessinerIconesOffres(350);

            EcrireCentre("Maintenant, on prépare ton CV !", 500, 1.1f, Color.Gold);

            // Bouton Continuer
            _spriteBatch.Draw(_pixel, _boutonContinuer, Color.DarkOrange);
            Vector2 tailleTexte = _font.MeasureString("CONTINUER");
            _spriteBatch.DrawString(_font, "CONTINUER",
                new Vector2(_boutonContinuer.X + (_boutonContinuer.Width - tailleTexte.X) / 2,
                            _boutonContinuer.Y + (_boutonContinuer.Height - tailleTexte.Y) / 2),
                Color.White);

            _spriteBatch.End();
        }

        /// <summary>
        /// Dessine une icone d'enveloppe par offre de la course :
        /// en couleur si elle a ete collectee, grisee sinon.
        /// </summary>
        private void DessinerIconesOffres(int y)
        {
            int largeurIcone = 70;
            int hauteurIcone = 45;
            int espace = 15;

            int largeurTotale = _offresTotal * largeurIcone + (_offresTotal - 1) * espace;
            int x = (1280 - largeurTotale) / 2;

            for (int i = 0; i < _offresTotal; i++)
            {
                Color couleur = Color.White;
                if (i >= _offresCollectees)
                    couleur = Color.Gray * 0.35f;

                _spriteBatch.Draw(_offreTexture, new Rectangle(x, y, largeurIcone, hauteurIcone), couleur);
                x += largeurIcone + espace;
            }
        }

        /// <summary>
        /// Ecrit un texte centre horizontalement dans la fenetre.
        /// </summary>
        private void EcrireCentre(string texte, int y, float echelle, Color couleur)
        {
            Vector2 taille = _font.MeasureString(texte) * echelle;
            Vector2 position = new Vector2((1280 - taille.X) / 2, y);

            _spriteBatch.DrawString(_font, texte, position, couleur, 0f, Vector2.Zero, echelle,
                SpriteEffects.None, 0f);
        }

        public override void Dispose()
        {
            _spriteBatch?.Dispose();
            _pixel?.Dispose();
        }
    }
}
