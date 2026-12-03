using UnityEngine;

namespace ArrowPlus.UI
{
    /// <summary>Calm colour mode. Board code reads colours only from here, so Bright/Clarity can be added later.</summary>
    public static class Theme
    {
        static Color H(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }
        public static readonly Color Bg = H("#F4F7FB"), Board = H("#FFFFFF"), Ink = H("#1F2A44"),
            Teal = H("#2A9D8F"), Coral = H("#E76F51"), Purple = H("#6C5CE7"), Amber = H("#E9A23B"),
            Drop = H("#2F80ED"), LostDrop = H("#C9D1DB"), Hint = H("#F5B301"), Success = H("#34C38F");
        public const float LineWidth = 0.15f, HeadSize = 0.60f;
    }
}
