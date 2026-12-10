using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace DesouXYZ
{
    public static class ColorConverter
    {

        #region Vars
        [DllImport("user32.dll")]
        static extern IntPtr GetDC(IntPtr hwnd);

        [DllImport("user32.dll")]
        static extern Int32 ReleaseDC(IntPtr hwnd, IntPtr hdc);

        [DllImport("gdi32.dll")]
        static extern uint GetPixel(IntPtr hdc, int nXPos, int nYPos);
        #endregion

        #region ColorDetection
        public static Color GetPixelColor(int x, int y)
        {
            IntPtr hdc = GetDC(IntPtr.Zero);
            uint pixel = GetPixel(hdc, x, y);
            ReleaseDC(IntPtr.Zero, hdc);
            Color color = Color.FromArgb((int)(pixel & 0x000000FF),
                         (int)(pixel & 0x0000FF00) >> 8,
                         (int)(pixel & 0x00FF0000) >> 16);
            return color;
        }
        #endregion

        #region ColorBools
        public static bool IsDecimalColor(string color) => int.TryParse(color, out int result);

        public static bool IsHexColor(string color) => int.TryParse(color.Replace("#", string.Empty).Replace("0x", string.Empty), System.Globalization.NumberStyles.HexNumber, null, out int result);

        public static bool IsRgbColor(string color) => color.Contains("rgb(") && color.Contains(",") && color.Contains(")");
        #endregion

        #region Conversions
        public static string GetColorName(Color color)
        {
            var colorLookup = Enum.GetValues(typeof(KnownColor))
                .Cast<KnownColor>()
                .Select(Color.FromKnownColor)
                .ToLookup(c => c.ToArgb());

            foreach(var namedColor in colorLookup[color.ToArgb()])
                return namedColor.Name;

            return "Not found.";
        }

        public static string GetRgbFromColor(Color color) => color.R.ToString() + ", " + color.G.ToString() + ", " + color.B.ToString();

        public static string GetHexFromColor(Color color) => color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");

        public static string GetDecimalFromColor(Color color) => int.Parse(color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2"), System.Globalization.NumberStyles.HexNumber).ToString();

        public static string GetDecimalFromHex(string hex) => int.Parse(hex.Replace("#", string.Empty), System.Globalization.NumberStyles.HexNumber).ToString();

        public static string GetHexFromDecimal(int color) => Color.FromArgb(color).R.ToString("X2") + Color.FromArgb(color).G.ToString("X2") + Color.FromArgb(color).B.ToString("X2");

        public static Color GetColorFromHex(int color) => ColorTranslator.FromHtml("#" + Color.FromArgb(color).R.ToString("X2") + Color.FromArgb(color).G.ToString("X2") + Color.FromArgb(color).B.ToString("X2"));

        public static Color GetColorFromHex(string hex) => ColorTranslator.FromHtml(hex);

        public static string GetRgbFromDecimal(int color) => Color.FromArgb(color).R.ToString() + ", " + Color.FromArgb(color).G.ToString() + ", " + Color.FromArgb(color).B.ToString();

        public static string GetRgbFromHex(string hex) => ColorTranslator.FromHtml(hex).R.ToString() + ", " + ColorTranslator.FromHtml(hex).G.ToString() + ", " + ColorTranslator.FromHtml(hex).B.ToString();

        public static string GetHexFromRgb(string color)
            => Color.FromArgb(int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[0]), int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[1]),
                int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[2])).R.ToString("X2")
            + Color.FromArgb(int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[0]), int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[1]),
                int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[2])).G.ToString("X2")
            + Color.FromArgb(int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[0]), int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[1]),
                int.Parse(color.Replace("rgb(", string.Empty).Replace(")", string.Empty).Split(',')[2])).B.ToString("X2");
        #endregion

    }
}
