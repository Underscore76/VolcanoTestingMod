using GenerationMod.Extensions;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace GenerationMod.Patches
{
    public class Game1_ShouldDrawOnBuffer : IPatch
    {
        public override string Name => "Game1.ShouldDrawOnBuffer";

        public override void Patch(Harmony harmony)
        {
            harmony.Patch(
                original: AccessTools.Method(typeof(Game1), "ShouldDrawOnBuffer"),
                postfix: new HarmonyMethod(this.GetType(), nameof(this.Postfix))
            );
        }

        public static void Postfix(ref bool __result)
        {
            // ensure the game always attempts to draw on top of the buffer
            __result = true;
        }
    }

    public class Game1_renderScreenBuffer : IPatch
    {
        public override string Name => "Game1.renderScreenBuffer";

        public override void Patch(Harmony harmony)
        {
            harmony.Patch(
                original: AccessTools.Method(typeof(Game1), "renderScreenBuffer"),
                prefix: new HarmonyMethod(this.GetType(), nameof(this.Prefix)),
                postfix: new HarmonyMethod(this.GetType(), nameof(this.Postfix))
            );
        }

        public static bool Prefix()
        {
            return false;
        }

        public static void Postfix(Game1 __instance, RenderTarget2D target_screen)
        {
            if (Game1.game1.takingMapScreenshot)
            {
                Game1.game1.GraphicsDevice.SetRenderTarget(null);
            }
            else
            {
                Base(target_screen, __instance.uiScreen);
            }
        }

        private static Color color => Color.CornflowerBlue;

        public static void Base(RenderTarget2D screen, RenderTarget2D uiScreen)
        {
            bool inBeginEndPair = Game1.spriteBatch.inBeginEndPair();
            if (!inBeginEndPair)
            {
                Game1.spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    BlendState.Opaque,
                    SamplerState.LinearClamp,
                    DepthStencilState.Default,
                    RasterizerState.CullNone
                );
            }
            Game1.game1.GraphicsDevice.SetRenderTarget(null);
            Game1.game1.GraphicsDevice.Clear(color);
            if (screen != null)
            {
                Game1.spriteBatch.Draw(
                    screen,
                    new Vector2(0f, 0f),
                    screen.Bounds,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    Game1.options.zoomLevel,
                    SpriteEffects.None,
                    1f
                );
            }
            if (uiScreen != null)
            {
                Game1.spriteBatch.End();
                Game1.spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.LinearClamp,
                    DepthStencilState.Default,
                    RasterizerState.CullNone
                );
                Game1.spriteBatch.Draw(
                    uiScreen,
                    new Vector2(0f, 0f),
                    uiScreen.Bounds,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    Game1.options.uiScale,
                    SpriteEffects.None,
                    1f
                );
            }

            if (ModEntry.window != null)
            {
                Game1.spriteBatch.End();
                Game1.spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    SamplerState.LinearClamp,
                    DepthStencilState.Default,
                    RasterizerState.CullNone
                );
                ModEntry.window.Draw(Game1.spriteBatch);
            }
            if (!inBeginEndPair)
            {
                Game1.spriteBatch.End();
            }
        }
    }
}