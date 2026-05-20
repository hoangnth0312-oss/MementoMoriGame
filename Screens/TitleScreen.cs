using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace MementoMoriGame.Screens;

public class TitleScreen
{
    private Texture2D _background;
    private Texture2D _accountLink;
    private Texture2D _menuLink;
    private Texture2D _serverIcon;
    private GraphicsDevice _graphicsDevice;
    private Song _backgroundMusic;
    private SpriteFont _palatinoFont;
    private RenderTarget2D _textRenderTarget;
    private BlendState _eraseBlend;
    private MouseState _previousMouseState;

    public event Action OnStartClicked;

    public TitleScreen(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
    }

    public void LoadContent(ContentManager content)
    {
        _background = content.Load<Texture2D>("Assets/Background/Bg1");
        _accountLink = content.Load<Texture2D>("Assets/Icon/TSAccountLink");
        _menuLink = content.Load<Texture2D>("Assets/Icon/TSMenu");
        _serverIcon = content.Load<Texture2D>("Assets/Icon/TitleScreen/Server");

        _backgroundMusic = content.Load<Song>("Audio/Anemone - English version");
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Play(_backgroundMusic);

        _palatinoFont = content.Load<SpriteFont>("Palatino28");
        _textRenderTarget = new RenderTarget2D(_graphicsDevice, _graphicsDevice.Viewport.Width, _graphicsDevice.Viewport.Height);
        _eraseBlend = new BlendState
        {
            ColorBlendFunction = BlendFunction.Add,
            ColorSourceBlend = Blend.Zero,
            ColorDestinationBlend = Blend.InverseSourceAlpha,
            AlphaBlendFunction = BlendFunction.Add,
            AlphaSourceBlend = Blend.Zero,
            AlphaDestinationBlend = Blend.InverseSourceAlpha
        };
    }

    public void Update(GameTime gameTime)
    {
        var mouseState = Mouse.GetState();
        if (mouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released)
        {
            string text = "-TAP TO START-";
            Vector2 textSize = _palatinoFont.MeasureString(text);
            Vector2 position = new Vector2(
                (_graphicsDevice.Viewport.Width - textSize.X) / 2f,
                _graphicsDevice.Viewport.Height - 60
            );
            Rectangle textBounds = new Rectangle((int)position.X, (int)position.Y, (int)textSize.X, (int)textSize.Y);

            if (textBounds.Contains(mouseState.Position))
            {
                MediaPlayer.Stop();
                OnStartClicked?.Invoke();
            }
        }
        _previousMouseState = mouseState;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        // 1. Render custom text to RenderTarget
        _graphicsDevice.SetRenderTarget(_textRenderTarget);
        _graphicsDevice.Clear(Color.Transparent);

        spriteBatch.Begin();
        string text = "-TAP TO START-";
        Vector2 textSize = _palatinoFont.MeasureString(text);
        Vector2 position = new Vector2(
            (_graphicsDevice.Viewport.Width - textSize.X) / 2f,
            _graphicsDevice.Viewport.Height - 60
        );

        // Draw shadow (Drop Shadow downwards)
        spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(0, 3), Color.Black * 0.5f);

        // Draw stroke (White)
        // spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(-1, 0), Color.White);
        // spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(1, 0), Color.White);
        // spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(0, -1), Color.White);
        // spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(0, 1), Color.White);
        // spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(-1, -1), Color.White);
        // spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(1, -1), Color.White);
        // spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(-1, 1), Color.White);
        // spriteBatch.DrawString(_palatinoFont, text, position + new Vector2(1, 1), Color.White);
        spriteBatch.End();

        // Erase center text (Transparent fill)
        spriteBatch.Begin();
        spriteBatch.DrawString(_palatinoFont, text, position, Color.White);
        spriteBatch.End();

        // 2. Draw everything to the main screen
        _graphicsDevice.SetRenderTarget(null);

        spriteBatch.Begin();

        // Vẽ ảnh Bg1.png full màn hình
        spriteBatch.Draw(
            _background,
            new Rectangle(0, 0, _graphicsDevice.Viewport.Width, _graphicsDevice.Viewport.Height),
            Color.White
        );

        // Vẽ TSMenu.png ở sát góc trên bên phải
        int margin = 0;
        int spacing = 10;
        int menuWidth = 53;
        int menuHeight = 53;
        int menuX = _graphicsDevice.Viewport.Width - menuWidth - margin;
        int menuY = margin;
        spriteBatch.Draw(
            _menuLink,
            new Rectangle(menuX, menuY, menuWidth, menuHeight),
            Color.White
        );

        // Vẽ TSAccountLink.png ở bên trái của TSMenu.png (kích thước 26x29)
        int linkWidth = 53;
        int linkHeight = 53;
        int linkX = menuX - linkWidth - spacing;
        int linkY = margin;
        spriteBatch.Draw(
            _accountLink,
            new Rectangle(linkX, linkY, linkWidth, linkHeight),
            Color.White
        );

        // Vẽ Server icon phía trên text "-TAP TO START-" (cách 22px, kích thước 243x27)
        int serverWidth = 243;
        int serverHeight = 27;
        float textY = _graphicsDevice.Viewport.Height - 60;
        float serverY = textY - serverHeight - 22;
        float serverX = (_graphicsDevice.Viewport.Width - serverWidth) / 2f;
        spriteBatch.Draw(_serverIcon, new Rectangle((int)serverX, (int)serverY, serverWidth, serverHeight), Color.White);

        // Vẽ text RenderTarget đè lên
        spriteBatch.Draw(_textRenderTarget, Vector2.Zero, Color.White);

        spriteBatch.End();
    }
}
