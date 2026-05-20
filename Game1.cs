using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MementoMoriGame.Screens;

namespace MementoMoriGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private TitleScreen _titleScreen;
    private MainScreen _mainScreen;

    private enum GameState
    {
        TitleScreen,
        MainScreen
    }
    private GameState _currentState = GameState.TitleScreen;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = 855;
        _graphics.PreferredBackBufferHeight = 477;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Khởi tạo và load content cho TitleScreen
        _titleScreen = new TitleScreen(GraphicsDevice);
        _titleScreen.LoadContent(Content);
        _titleScreen.OnStartClicked += () => _currentState = GameState.MainScreen;

        // Khởi tạo và load content cho MainScreen
        _mainScreen = new MainScreen(GraphicsDevice);
        _mainScreen.LoadContent(Content);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (_currentState == GameState.TitleScreen)
        {
            _titleScreen.Update(gameTime);
        }
        else if (_currentState == GameState.MainScreen)
        {
            _mainScreen.Update(gameTime);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        if (_currentState == GameState.TitleScreen)
        {
            _titleScreen.Draw(_spriteBatch);
        }
        else if (_currentState == GameState.MainScreen)
        {
            _mainScreen.Draw(_spriteBatch);
        }

        base.Draw(gameTime);
    }
}
