using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluorineFx.AMF3;

namespace DesouXYZ.AMF.Extensions
{
    public static class String
    {

        public static string[] Splitter(this string text)
        {
            List<string> charList = new List<string>();

            foreach (var str in text.ToCharArray())
                charList.Add(str.ToString());

            return charList.ToArray();
        }

        public static bool IsNumber(this string text)
            => int.TryParse(text, out int result);

        public static byte[] ToByteArray(this string text)
        {
            byte[] a = new byte[text.Length / 2];

            for (int i = 0, h = 0; h < text.Length; i++, h += 2)
                a[i] = (byte)Int32.Parse(text.Substring(h, 2), System.Globalization.NumberStyles.HexNumber);

            return a;
        }

        public static ByteArray ToAsByteArray(this string text)
        {
            byte[] a = new byte[text.Length / 2];

            for (int i = 0, h = 0; h < text.Length; i++, h += 2)
                a[i] = (byte)Int32.Parse(text.Substring(h, 2), System.Globalization.NumberStyles.HexNumber);

            var stream = new MemoryStream(a);
            var byteArray = new ByteArray(stream);
            byteArray.Position = 0;

            return byteArray;
        }

        public static string Slice(this string text, int start, int end)
        {
            try
            {
                if (end < 0)
                    end = text.Length + end;

                int len = end - start;
                return text.Substring(start, len);
            }
            catch (Exception) { return ""; }
        }

        public static int IntFromHex(this string text)
        {
            try { return Convert.ToInt32(text, 16); }
            catch (Exception) { return 0; }
        }

    }
}
