using System.Linq;
using ImGuiNET;
using Netcode;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Monsters;
namespace GenerationMod.Windowing.Widgets
{
    public class Volcano
    {
        public static string[] IgnoreMonsters = new string[]
        {
            "Lava Lurk",
            "Hot Head",
            "Tiger Slime"
        };
        public static string ErrorMessage = "";
        public static bool ToggleShortcut = false;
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
            if (ImGui.Button("Apply Buffs"))
            {
                string[] buffsToApply = new string[]
                {
                    "20",
                    "21",
                    "22",
                    "24",
                    "28",
                    "statue_of_blessings_0",
                    "statue_of_blessings_1",
                    "statue_of_blessings_2",
                    "statue_of_blessings_5",
                };
                foreach (string buffId in buffsToApply)
                {
                    Buff buff = new Buff(buffId, null, null, -2);
                    Game1.player.applyBuff(buff);
                }
                // mrc
                var item = ItemRegistry.Create("279", 1);
                Game1.player.itemToEat = item;
                Game1.player.isEating = true;
                Game1.player.mostRecentlyGrabbedItem = item;
                Game1.player.doneEating();
                //coffee
                item = ItemRegistry.Create("253", 1);
                Game1.player.itemToEat = item;
                Game1.player.isEating = true;
                Game1.player.mostRecentlyGrabbedItem = item;
                Game1.player.doneEating();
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
            if (ImGui.Button("Generate floors"))
            {
                if (Game1.currentLocation is VolcanoDungeon)
                {
                    ErrorMessage = "Not in volcano, cannot generate floors.";
                }
                else
                {
                    ErrorMessage = "";
                    for (int i = 9; i > 0; i--)
                    {
                        VolcanoDungeon.GetLevel($"VolcanoDungeon{i}");
                    }
                }
            }
            if (ImGui.Checkbox("Toggle Shortcut", ref ToggleShortcut))
            {
                if (ToggleShortcut)
                {
                    Game1.MasterPlayer.mailReceived.Add("volcanoShortcutUnlocked");
                }
                else
                {
                    Game1.MasterPlayer.RemoveMail("volcanoShortcutUnlocked");
                }
            }
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ImGui.Text(ErrorMessage);
            }
            if (ImGui.CollapsingHeader("Generation Seeds"))
            {
                ImGui.BeginTable("Seeds", 2, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg);
                ImGui.TableSetupColumn("Level", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("Seed", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableHeadersRow();
                for (int level = 1; level <= 9; level++)
                {
                    int seed = Utility.CreateRandomSeed(Game1.stats.DaysPlayed * (level + 1), level * 5152, Game1.uniqueIDForThisGame / 2);
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    ImGui.Text($"Level {level}");
                    ImGui.TableSetColumnIndex(1);
                    ImGui.Text($"{seed}");
                }
                ImGui.EndTable();
            }
            ImGui.SeparatorText("State");
            if (Game1.currentLocation is VolcanoDungeon volcano)
            {
                ImGui.Text($"Level: {volcano.level.Value}");
                ImGui.Text($"Layout: {volcano.layoutIndex.Value}");
                ImGui.Text($"Gen Seed: {volcano.generationSeed.Value}");
                ImGui.SameLine();
                if (ImGui.Button("Copy"))
                {
                    ImGui.SetClipboardText(volcano.generationSeed.Value.ToString());
                }
                ImGui.SeparatorText($"Total Monsters: {volcano.characters.OfType<Monster>().Count((m) => !IgnoreMonsters.Contains(m.Name))}");
                ImGui.Text($"- Sprites: {volcano.characters.OfType<Bat>().Count()}");
                ImGui.BeginTable("Enemies", 3, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg);
                ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("X", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("Y", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableHeadersRow();
                for (int i = 0; i < volcano.characters.Count; i++)
                {
                    var character = volcano.characters[i];
                    if (character is Monster monster && !IgnoreMonsters.Contains(monster.Name))
                    {
                        ImGui.TableNextRow();
                        ImGui.TableSetColumnIndex(0);
                        ImGui.Text(monster.Name);
                        ImGui.TableSetColumnIndex(1);
                        ImGui.Text($"{monster.Tile.X}");
                        ImGui.TableSetColumnIndex(2);
                        ImGui.Text($"{monster.Tile.Y}");
                    }
                }
                ImGui.EndTable();

                ImGui.SeparatorText("Barrels");
                ImGui.BeginTable("Barrels", 3, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg);
                ImGui.TableSetupColumn("X", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("Y", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("Type", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableHeadersRow();
                foreach (var kvp in volcano.Objects.Pairs)
                {
                    if (kvp.Value.Name.ToLower().Contains("barrel"))
                    {
                        ImGui.TableNextRow();
                        ImGui.TableSetColumnIndex(0);
                        ImGui.Text($"{kvp.Key.X}");
                        ImGui.TableSetColumnIndex(1);
                        ImGui.Text($"{kvp.Key.Y}");
                        ImGui.TableSetColumnIndex(2);
                        ImGui.Text(kvp.Value.Name);
                    }
                }
                ImGui.EndTable();
            }
        }
    }
}