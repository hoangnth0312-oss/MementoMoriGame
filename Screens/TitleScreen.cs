using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace MementoMoriGame.Screens;

public class TitleScreen
{
    private Texture2D _background;
    private Texture2D _accountLink;
    private Texture2D _menuLink;
    private GraphicsDevice _graphicsDevice;

    public TitleScreen(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
    }

    public void LoadContent(ContentManager content)
    {
        _background = content.Load<Texture2D>("Assets/Background/Bg1");
        _accountLink = content.Load<Texture2D>("Assets/Icon/TSAccountLink");
        _menuLink = content.Load<Texture2D>("Assets/Icon/TSMenu");
    }

    public void Update(GameTime gameTime)
    {
        // TODO: Add title screen update logic (animations, input, etc.)
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin();

        // Vẽ ảnh Bg1.png full màn hình
        spriteBatch.Draw(
            _background,
            new Rectangle(0, 0, _graphicsDevice.Viewport.Width, _graphicsDevice.Viewport.Height),
            Color.White
        );

        // Vẽ TSMenu.png ở góc trên bên phải
        int margin = 20;
        int spacing = 10;
        int menuX = _graphicsDevice.Viewport.Width - _menuLink.Width - margin;
        int menuY = margin;
        spriteBatch.Draw(
            _menuLink,
            new Vector2(menuX, menuY),
            Color.White
        );

        // Vẽ TSAccountLink.png ở bên trái của TSMenu.png
        int linkX = menuX - _accountLink.Width - spacing;
        int linkY = margin;
        spriteBatch.Draw(
            _accountLink,
            new Vector2(linkX, linkY),
            Color.White
        );

        spriteBatch.End();
    }
}
