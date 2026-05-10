using Microsoft.Xna.Framework.Graphics;

namespace GenerationMod.Extensions
{
    internal static class SpriteBatchExtensions
    {
        public static bool inBeginEndPair(this SpriteBatch spriteBatch)
        {
            var field = ModEntry.Instance.Helper.Reflection.GetField<bool>(spriteBatch, "_beginCalled");
            return field.GetValue();
        }
    }
}
