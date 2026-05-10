using System;
using System.Collections.Generic;
using System.Threading;
using ImGuiNET;
using StardewValley;
using Num = System.Numerics;

namespace GenerationMod.Windowing.Widgets
{
    public class GameState
    {
        public static InputData SeedData;
        public static InputData TimeData;
        public static InputData DaysPlayedData;
        public static InputData DailyLuckData;
        public static InputData LuckLevelData;


        public static void Draw()
        {
            Initialize();
            ImGui.SeparatorText("Game State");
            Helpers.StateWidget(SeedData);
            Helpers.StateWidget(TimeData);
            Helpers.StateWidget(DaysPlayedData);
            Helpers.StateWidget(DailyLuckData);
            ImGui.Text($"Luck Level: {Game1.player.LuckLevel}");
        }

        public static void Initialize()
        {
            if (SeedData == null)
            {
                SeedData = new InputData
                {
                    label = "Seed",
                    value = "",
                    invalid = "",
                    current = () => Game1.uniqueIDForThisGame,
                    validator = (string input) =>
                    {
                        if (ulong.TryParse(input, out ulong value))
                        {
                            return (true, "", value);
                        }
                        else
                        {
                            return (false, "invalid seed", null);
                        }
                    },
                    onUpdate = (object value) =>
                    {
                        Game1.uniqueIDForThisGame = (ulong)value;
                    }
                };
            }
            if (TimeData == null)
            {
                TimeData = new InputData
                {
                    label = "Time",
                    value = "",
                    invalid = "",
                    current = () => Game1.timeOfDay,
                    validator = (string input) =>
                    {
                        if (int.TryParse(input, out int time))
                            return (true, "", time);
                        else if (time < 600 && time > 2600)
                            return (false, "time must be between 600 and 2600", null);
                        else if (time % 10 >= 60)
                            return (false, "invalid time format", null);
                        else
                            return (false, "invalid time", null);
                    },
                    onUpdate = (object value) =>
                    {
                        Game1.timeOfDay = (int)value;
                    }
                };
            }
            if (DaysPlayedData == null)
            {
                DaysPlayedData = new InputData
                {
                    label = "Days Played",
                    value = "",
                    invalid = "",
                    current = () => Game1.stats.DaysPlayed,
                    validator = (string input) =>
                    {
                        if (uint.TryParse(input, out uint value) && value >= 1)
                        {
                            return (true, "", value);
                        }
                        else
                        {
                            return (false, "invalid number of days played", null);
                        }
                    },
                    onUpdate = (object value) =>
                    {

                        Game1.stats.DaysPlayed = (uint)value;
                        int days = (int)Game1.stats.DaysPlayed - 1;
                        int dayOfMonth = (days % 28) + 1;
                        Game1.dayOfMonth = dayOfMonth;
                        int seasonIndex = (days / 28) % 4;
                        switch (seasonIndex)
                        {
                            case 0:
                                Game1.season = Season.Spring;
                                break;
                            case 1:
                                Game1.season = Season.Summer;
                                break;
                            case 2:
                                Game1.season = Season.Fall;
                                break;
                            case 3:
                                Game1.season = Season.Winter;
                                break;
                        }
                        int year = days / 112;
                        Game1.year = year + 1;
                    }
                };
            }

            if (DailyLuckData == null)
            {
                DailyLuckData = new InputData
                {
                    label = "Daily Luck",
                    value = "",
                    invalid = "",
                    current = () => Game1.player.team.sharedDailyLuck.Value,
                    validator = (string input) =>
                    {
                        if (double.TryParse(input, out double value) && value >= -0.1f && value <= 0.1f)
                        {
                            return (true, "", value);
                        }
                        else
                        {
                            return (false, "invalid daily luck", null);
                        }
                    },
                    onUpdate = (object value) =>
                    {
                        Game1.player.team.sharedDailyLuck.Value = (double)value;
                    }
                };
            }
        }
    }
}