using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace MementoMoriGame.Screens;

public class MainScreen
{
    private GraphicsDevice _graphicsDevice;
    private Texture2D _toolsBar;
    private Texture2D _iconHome;
    private Texture2D _iconCharacters;
    private Texture2D _iconBox;
    private Texture2D _iconQuest;
    private Texture2D _iconTrials;
    private Texture2D _iconInvoke;
    private Texture2D _iconChat;
    private Texture2D _iconGuild;
    private SpriteFont _font;

    public MainScreen(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
    }

    public void LoadContent(ContentManager content)
    {
        _toolsBar = content.Load<Texture2D>("Assets/Icon/Screen/ToolsBar");
        _iconHome = content.Load<Texture2D>("Assets/Icon/Screen/Home");
        _iconCharacters = content.Load<Texture2D>("Assets/Icon/Screen/Characters");
        _iconBox = content.Load<Texture2D>("Assets/Icon/Screen/Box");
        _iconQuest = content.Load<Texture2D>("Assets/Icon/Screen/Quest");
        _iconTrials = content.Load<Texture2D>("Assets/Icon/Screen/Trials");
        _iconInvoke = content.Load<Texture2D>("Assets/Icon/Screen/Invoke");
        _iconChat = content.Load<Texture2D>("Assets/Icon/Screen/Chat");
        _iconGuild = content.Load<Texture2D>("Assets/Icon/Screen/Guild");
        _font = content.Load<SpriteFont>("Palatino28");
    }

    public void Update(GameTime gameTime)
    {
        // Cập nhật logic cho MainScreen ở đây
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _graphicsDevice.Clear(new Color(242, 239, 233)); // Mã màu #F2EFE9
        spriteBatch.Begin();
        
        // Vẽ ToolsBar ở dưới cùng, dài bằng chiều rộng màn hình
        if (_toolsBar != null)
        {
            int barWidth = _graphicsDevice.Viewport.Width;
            int barHeight = 100;
            int barX = 0;
            int barY = _graphicsDevice.Viewport.Height - barHeight;
            spriteBatch.Draw(_toolsBar, new Rectangle(barX, barY, barWidth, barHeight), Color.White);

            // Vẽ 8 icon cách đều nhau trên ToolsBar
            Texture2D[] icons = { _iconHome, _iconCharacters, _iconBox, _iconQuest, _iconTrials, _iconInvoke, _iconChat, _iconGuild };
            string[] labels = { "Home", "Characters", "Box", "Quest", "Trials", "Invoke", "Chat", "Guild" };
            int iconCount = icons.Length;
            
            // Chia chiều rộng ToolsBar thành các phần bằng nhau
            int segmentWidth = barWidth / iconCount;
            
            for (int i = 0; i < iconCount; i++)
            {
                if (icons[i] != null)
                {
                    // Tính tọa độ trung tâm cho mỗi phần
                    int centerX = segmentWidth * i + segmentWidth / 2;
                    int iconX = centerX - icons[i].Width / 2;
                    
                    // Tính kích thước chữ
                    Vector2 textSize = _font != null ? _font.MeasureString(labels[i]) * 0.5f : Vector2.Zero;
                    
                    // Các biến bù trừ (offset) để bạn dễ dàng tinh chỉnh vị trí lên/xuống độc lập
                    int iconOffsetFromBottom = 15; // Tăng số này để đẩy icon lên cao hơn
                    int textOffsetFromBottom = 2; // Tăng số này để đẩy chữ lên cao hơn (số âm nghĩa là lùi xuống dưới đáy)

                    // Tính tọa độ Y của ảnh và chữ hoàn toàn tách biệt
                    int iconY = _graphicsDevice.Viewport.Height - icons[i].Height - iconOffsetFromBottom;
                    int textY = _graphicsDevice.Viewport.Height - (int)textSize.Y - textOffsetFromBottom;
                    
                    spriteBatch.Draw(icons[i], new Vector2(iconX, iconY), Color.White);

                    // Vẽ chữ tương ứng dưới icon
                    if (_font != null)
                    {
                        int textX = centerX - (int)(textSize.X / 2);
                        spriteBatch.DrawString(_font, labels[i], new Vector2(textX, textY), Color.White, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
                    }
                }
            }
        }

        spriteBatch.End();
    }
}
