using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace L3_Survival.scene;

/// <summary>
/// gere la scene active et le changement decran
/// </summary>
public class SceneManager
{
    private static SceneManager _instance;
    public static SceneManager _Instance
    {
        get
        {
            if (_instance == null)
                _instance = new SceneManager();
            return _instance;
        }
    }
    public ContentManager _Content;
    public GraphicsDevice _graphicsDevice;
    public Game1 _Game;
    private Scene _currentScene;
    private SpriteBatch _spriteBatch;
    private Stack<Scene> _sceneStack = new();
    public Scene CurrentScene => _currentScene;
    //transition decrant
    private bool _IsTransitioning { get; set; }
    private float _transitionTimer;
    private float _transitionDuration;
    private Scene _oldScene;
    
    //indique si une transition decrant est en cours
    public bool _IsTransitioningPublic => _IsTransitioning;
    
    public SceneManager()
    {
        _IsTransitioning = false;
        _transitionTimer = 0f;
        _transitionDuration = 0.5f;
        _currentScene = null;
    }
    
    /// <summary>
    /// charge le contenu de la scene courante
    /// </summary>
    public void LoadContent(ContentManager content, GraphicsDevice graphicsDevice)
    {
        _instance = this;
        _Content = content;
        _graphicsDevice = graphicsDevice;
        _currentScene.LoadContent();
    }

    /// <summary>
    /// Decharge le contenu de la scene courante
    /// </summary>
    public void UnloadContent()
    { 
        _currentScene?.UnloadContent();
    }
    /// <summary>
    /// met a jour la scene courante
    /// </summary>
    public void Update(GameTime gameTime)
    {
        if (_IsTransitioning)
        {
            _transitionTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_transitionTimer >= _transitionDuration)
            {
                _oldScene?.UnloadContent();
                _oldScene = null;
                _IsTransitioning = false;
                _transitionTimer = 0f;
            }
            else
            {
                _oldScene?.Update(gameTime);
                return;
            }
        }

        _currentScene?.Update(gameTime);
    }
    /// <summary>
    /// dessine la scene courante
    /// </summary>
    public void Draw(SpriteBatch spritebatch)
    {
        _currentScene?.Draw(spritebatch);

        if (_IsTransitioning && _oldScene != null)
        {
            _oldScene.Draw(spritebatch);

            float alpha = 1f - (_transitionTimer / _transitionDuration);
            DrawFadeOverlay(spritebatch, alpha);
        }
    }

    /// <summary>
    ///change la scene courante en dechargeant lancienne et en chargeant la nouvelle
    /// </summary>
    public void ChangeScene(Scene newScene)
    {
        _currentScene?.UnloadContent();
        _currentScene = newScene;
        _currentScene?.LoadContent();
    }
    /// <summary>
    /// pousse une nouvelle scene sur la pile cest un empilement et La scene precedente est sauvegardee pour un retour futur
    /// </summary>
    public void TransitionTo(Scene newScene, float duration = 0.5f)
    {
        _oldScene = _currentScene;
        _currentScene = newScene;
        _currentScene.LoadContent();
        _IsTransitioning = true;
        _transitionTimer = 0f;
        _transitionDuration = duration;
    }
    /// <summary>
    /// demare la transitio n de la scene animee
    /// </summary>
    public void PushScene(Scene scene)
    { 
        _sceneStack.Push(_currentScene); 
        _currentScene?.UnloadContent();
        _currentScene = scene;
        _currentScene.LoadContent();
    }
    
    /// <summary>
    /// remplace la scene courante par une nouvelle sans empilement 
    /// </summary>
    public void ReplaceScene(Scene scene)
    {
        _currentScene?.UnloadContent();
        _currentScene = scene;
        _currentScene.LoadContent();
    }
    /// <summary>
    /// Retourne a la scene precedente (pop de la pile).
    /// Si la pile est vide on quitte les scenes : retour a la course.
    /// </summary>
    public void PopScene()
    { 
        _currentScene?.UnloadContent();
        if (_sceneStack.Count > 0)
        {
            _currentScene = _sceneStack.Pop();
            if (_currentScene != null)
            {
                _currentScene.LoadContent();
            }
        }
        else
        {
            // Pas de scene vers laquelle revenir donc retour a la course 
            _currentScene = null;
        }
    }
    /// <summary>
    ///quitte lapplication
    /// </summary>
    public void ExitGame()
    {
        _Game?.Exit();
    }
    /// <summary>
    /// dessine un overlay noir avec une opacite donnee comme le DrawFadeOverlay 
    /// </summary>
    private void DrawFadeOverlay(SpriteBatch spriteBatch, float alpha)
    {
        // nous navons pas de resourceService doc on utilise le pixel blanc 1x1 que Game1 a deja cree _Pixel
        // et Color.Black*alpha donne le meme resultat que le ToVector4 
        Color overlayColor = Color.Black * alpha;
        Texture2D white = _Game?._Pixel;
        if (white != null)
            // [PAS COMME LE PROF] le prof utilise _Dimensions ; nous utilisons la taille de la fenetre de Game1
            spriteBatch.Draw(white, new Rectangle(0, 0, Game1.Largeur, Game1.Hauteur), overlayColor);
    }
}