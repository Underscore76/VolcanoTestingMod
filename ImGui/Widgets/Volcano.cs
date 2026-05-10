using System.Linq;
using ImGuiNET;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Monsters;
namespace GenerationMod.Windowing.Widgets
{
    public class Volcano
    {
        public static string ErrorMessage = "";
        public static void Draw()
        {
            ImGui.SeparatorText("Volcano");
            if (ImGui.Button("Clear Volcano"))
            {
                if (Game1.currentLocation is VolcanoDungeon)
                {
                    ErrorMessage = "Not in volcano, cannot clear.";
                }
                else
                {
                    ErrorMessage = "";
                    VolcanoDungeon.ClearAllLevels();
                }
            }
            if (ImGui.Button("Warp Entrance"))
            {
                Game1.addMailForTomorrow("Island_VolcanoBridge", noLetter: true, sendToEveryone: true);
                Game1.warpFarmer("IslandNorth", 39, 21, 1);
                ErrorMessage = "";
            }
            if (ImGui.Button("Screenshot"))
            {
                ImGuiWindow.AddBeforeUpdateAction(() =>
                {
                    string screenshot = Game1.game1.takeMapScreenshot(null, null, null);
                    if (screenshot != null)
                    {
                        Game1.addHUDMessage(new HUDMessage(screenshot, 6));
                    }
                });
                ErrorMessage = "";
            }
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ImGui.Text(ErrorMessage);
            }
            ImGui.SeparatorText("State");
            if (Game1.currentLocation is VolcanoDungeon volcano)
            {
                ImGui.Text($"Current Level: {volcano.level.Value}");
                ImGui.Text($"Gen Seed: {volcano.generationSeed.Value}");
                ImGui.SameLine();
                if (ImGui.Button("Copy"))
                {
                    ImGui.SetClipboardText(volcano.generationSeed.Value.ToString());
                }
                ImGui.Text($"Total Monsters: {volcano.characters.OfType<Monster>().Count()}");
                ImGui.Text($"- Sprites: {volcano.characters.OfType<Bat>().Count()}");
            }
        }
    }
}