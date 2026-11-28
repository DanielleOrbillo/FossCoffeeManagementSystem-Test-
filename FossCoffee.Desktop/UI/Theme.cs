using System.Drawing;

namespace FossCoffee.UI
{
    public static class Theme
    {
        public static readonly Color Green = Color.FromArgb(7, 138, 120);
        public static readonly Color Deep = Color.FromArgb(7, 92, 82);
        public static readonly Color Coral = Color.FromArgb(233, 109, 112);
        public static readonly Color Pink = Color.FromArgb(245, 180, 177);
        public static readonly Color Cream = Color.FromArgb(255, 241, 237);
        public static readonly Color Ink = Color.FromArgb(25, 61, 53);
        public static readonly Color Muted = Color.FromArgb(105, 128, 122);
        public static readonly Color Background = Color.FromArgb(247, 248, 245);
        public static readonly Color Line = Color.FromArgb(226, 233, 229);
        public static readonly Color Selection = Color.FromArgb(217, 240, 234);

        public static Font Font(float size = 10, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }
    }
}
