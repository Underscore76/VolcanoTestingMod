using ImGuiNET;
using StardewValley;
using System;

namespace GenerationMod.Windowing.Widgets
{
    public class InputData
    {
        public string label;
        public string value;
        public string invalid;
        public Func<string, (bool valid, string error, object)> validator;
        public Func<object> current;
        public Action<object> onUpdate;
    }
    public static class Helpers
    {

        public static float GetButtonPadding(string label)
        {
            return ImGui.CalcTextSize(label).X + ImGui.GetStyle().FramePadding.X * 2f + ImGui.GetStyle().ItemSpacing.X;
        }

        public static void StateWidget(InputData inputData)
        {
            float buttonWidth = GetButtonPadding("Set") + GetButtonPadding("Load");
            float available = ImGui.GetContentRegionAvail().X;
            float inputWidth = MathF.Max(120f, available - buttonWidth);

            ImGui.Text($"{inputData.label}: {inputData.current()}");
            ImGui.SetNextItemWidth(inputWidth);
            ImGui.InputText($"##{inputData.label}", ref inputData.value, 16);
            ImGui.SameLine();
            if (ImGui.Button($"Set##{inputData.label}"))
            {
                if (inputData.validator != null)
                {
                    var (valid, error, parsedValue) = inputData.validator(inputData.value);
                    if (valid)
                    {
                        inputData?.onUpdate?.Invoke(parsedValue);
                        inputData.invalid = "";
                    }
                    else
                    {
                        inputData.invalid = error;
                    }
                }
            }
            ImGui.SameLine();
            if (ImGui.Button($"Load##{inputData.label}"))
            {
                {
                    inputData.value = inputData.current().ToString();
                }
            }
            if (!string.IsNullOrEmpty(inputData.invalid))
            {
                ImGui.Text(inputData.invalid);
            }
        }
    }
}