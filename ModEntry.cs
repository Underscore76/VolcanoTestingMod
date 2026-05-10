using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenerationMod.Overlays;
using GenerationMod.Windowing;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using System.Reflection;
using GenerationMod.Patches;

namespace GenerationMod
{
    class ModEntry : Mod
    {
        public static ModEntry Instance { get; private set; }
        IInputHelper InputHelper;
        public static ImGuiWindow window;
        public static OverlayMouse mouseOverlay;
        public static IMonitor Console => Instance.Monitor;

        bool WasActive = false;
        bool WasKeyboardCaptured = false;
        public override void Entry(IModHelper helper)
        {
            Instance = this;
            window = new ImGuiWindow();
            mouseOverlay = new OverlayMouse();
            InputHelper = helper.Input;
            helper.Events.Input.ButtonPressed += OnButtonPressed;
            helper.Events.GameLoop.UpdateTicking += OnUpdateTicking;

            var harmony = new Harmony(this.ModManifest.UniqueID);
            PatchAll(harmony);
        }

        private void OnUpdateTicking(object sender, UpdateTickingEventArgs e)
        {
            ImGuiWindow.BeforeUpdate();
        }

        // don't send input if working with imgui
        private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (window.IsActive || WasActive || WasKeyboardCaptured)
            {
                if (window.KeyboardCaptured)
                {
                    InputHelper.Suppress(e.Button);
                }
                else if (window.IsMouseOver && e.Button == SButton.MouseLeft)
                {
                    InputHelper.Suppress(e.Button);
                }
                // annoyingly can't seem to get 1 frame problems that cause tool swings on click off
                WasActive = window.IsActive;
                WasKeyboardCaptured = window.KeyboardCaptured;
            }
        }

        public void PatchAll(Harmony harmony)
        {
            AccessTools
                .GetTypesFromAssembly(Assembly.GetExecutingAssembly())
                .Where(t => t.IsClass && t.Namespace == "GenerationMod.Patches")
                .ToList()
                .ForEach(type =>
                {
                    if (type.IsAbstract || type.BaseType != typeof(IPatch))
                        return;
                    IPatch patch = (IPatch)Activator.CreateInstance(type);
                    patch.Patch(harmony);
                    Monitor.Log(string.Format("Patch \"{0}\" applied", patch.Name), LogLevel.Info);
                });
        }
    }
}