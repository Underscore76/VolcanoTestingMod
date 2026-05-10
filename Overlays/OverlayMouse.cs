using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using XMouse = Microsoft.Xna.Framework.Input.Mouse;

namespace GenerationMod.Overlays
{
    public class OverlayMouse
    {
        public Texture2D Cursor;
        public Color MouseColor;
        public OverlayMouse() : this(Color.White)
        {
        }
        public OverlayMouse(Color color) : base()
        {
            MouseColor = color;
        }

        public void BuildCursor()
        {
            if (Cursor == null && Game1.content != null)
            {
                var tex = Game1.content.Load<Texture2D>("LooseSprites\\Cursors");
                Color[] data = new Color[15 * 15];
                Rectangle sourceRect = Game1.getSourceRectForStandardTileSheet(Game1.mouseCursors, Game1.cursor_default, 15, 15);
                tex.GetData(0, sourceRect, data, 0, data.Length);
                for (int i = 0; i < data.Length; i++)
                {
                    if (data[i].A > 0)
                    {
                        data[i] = Color.White;
                    }
                }

                Cursor = new Texture2D(
                    Game1.graphics.GraphicsDevice,
                    15,
                    15,
                    false,
                    SurfaceFormat.Color
                );
                Cursor.SetData(data);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            BuildCursor();

            MouseState mouseState = XMouse.GetState();
            Vector2 coords = new Vector2(mouseState.X, mouseState.Y);
            spriteBatch.Draw(Cursor, coords, null, MouseColor,
                0f,
                Vector2.Zero,
                4f + Game1.dialogueButtonScale / 150f,
                SpriteEffects.None,
                1f
            );
        }
    }
}
