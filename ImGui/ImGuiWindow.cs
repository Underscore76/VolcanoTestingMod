using ImGuiVector2 = System.Numerics.Vector2;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Objects;
using System.Linq;
using System;
using GenerationMod.Windowing.Widgets;
using StardewModdingAPI;
using System.Collections;
using System.Collections.Generic;

namespace GenerationMod.Windowing
{
    public class ImGuiWindow
    {
        public static ImGuiRenderer GuiRenderer;
        public static RenderTarget2D imguiTarget;

        public bool IsMouseOver => ImGui.IsWindowHovered(ImGuiHoveredFlags.AnyWindow) || ImGui.IsAnyItemHovered();
        public bool IsActive => ImGui.IsWindowFocused(ImGuiFocusedFlags.AnyWindow);
        public bool KeyboardCaptured => ImGui.GetIO().WantCaptureKeyboard;

        public static Queue<Action> BeforeUpdateActions = new Queue<Action>();
        public static void AddBeforeUpdateAction(Action action)
        {
            BeforeUpdateActions.Enqueue(action);
        }

        public ImGuiWindow() : base()
        {
            GuiRenderer = new ImGuiRenderer(GameRunner.instance);
            GuiRenderer.RebuildFontAtlas();
        }

        public static void BeforeUpdate()
        {
            while (BeforeUpdateActions.Count > 0)
            {
                var action = BeforeUpdateActions.Dequeue();
                action();
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (BeforeLayout())
            {
                Layout();
            }
            AfterLayout(spriteBatch);

            if (IsMouseOver)
            {
                ModEntry.mouseOverlay.Draw(spriteBatch);
            }
        }

        public void Deactivate()
        {
            ImGui.SetWindowFocus((string)null);
        }

        public void Layout()
        {
            GameState.Draw();
            Volcano.Draw();
        }

        public bool BeforeLayout()
        {
            GuiRenderer.BeforeLayout(Game1.currentGameTime);

            // ImGui.GetIO().FontGlobalScale = zoom;
            ImGui.SetNextWindowSizeConstraints(new ImGuiVector2(250, 200), new ImGuiVector2(float.MaxValue, float.MaxValue));
            ImGui.SetNextWindowBgAlpha(0.9f);
            ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 5.0f);
            ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 3.0f);
            return ImGui.Begin("Generation Mod");
        }

        public void AfterLayout(SpriteBatch spriteBatch)
        {
            ImGui.End();
            ImGui.PopStyleVar(2);

            if (imguiTarget == null || imguiTarget.Width != Game1.graphics.PreferredBackBufferWidth || imguiTarget.Height != Game1.graphics.PreferredBackBufferHeight)
            {
                imguiTarget?.Dispose();
                imguiTarget = new RenderTarget2D(Game1.graphics.GraphicsDevice, Game1.game1.screen.Width, Game1.game1.screen.Height);
            }
            var oldTargets = Game1.graphics.GraphicsDevice.GetRenderTargets();
            Game1.graphics.GraphicsDevice.SetRenderTarget(imguiTarget);
            Game1.graphics.GraphicsDevice.Clear(Color.Transparent);
            GuiRenderer.AfterLayout();
            Game1.graphics.GraphicsDevice.SetRenderTargets(oldTargets);
            spriteBatch.Draw(imguiTarget, Vector2.Zero, Color.White);
        }
    }
}