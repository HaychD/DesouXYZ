using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Reflection;
using FluorineFx.AMF3;

namespace DesouXYZ.AMF.Checksum
{
    public class ChecksumCalculator
    {

        private Dictionary<object, object> mVariableDictionary;
        private Dictionary<object, object> checkedObjects;
        private static string saltCharactersString = "9UN8#ODsMCn07J^R";
        private static string saltCharactersAllowedString = "UC4#Ti#DuwkJCov)!27Po#6d-FPzIET6kAmDqMsSK3^BKzhg0p+/Zaa4Z$iI+Xl2oHåpu+XA";
        //private static byte[] hashBytes; (not needed)
        private static string[] saltCharactersOrigin = null;
        private static string[] saltCharactersAllowed = null;
        private static string[] saltCharactersAllowedCopy = null;
        private static int[] saltNumericsOrigin = null;
        private static int[] saltNumerics = null;
        private static byte[] saltNumericsBytes;
        //private static string CLASSNAME_KEY = "AMF_CLASSNAME"; (not needed i dont think)

        public ChecksumCalculator()
        {
            checkedObjects = new Dictionary<object, object>();
            mVariableDictionary = new Dictionary<object, object>();
        }

        public string createChecksum(object[] param1)
        {
            var loc1 = fromArray(param1);
            var loc2 = getEndData(param1);
            var loc3 = SHA1HashStringForUTF8String(loc1 + loc2 + logData());
            return loc3;
        }

        private string SHA1HashStringForUTF8String(string s)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(s);

            var sha1 = SHA1.Create();
            byte[] hashBytes = sha1.ComputeHash(bytes);

            return HexStringFromBytes(hashBytes);
        }

        private string HexStringFromBytes(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                var hex = b.ToString("x2");
                sb.Append(hex);
            }
            return sb.ToString();
        }

        private string ByteArrayToString(byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:x2}", b);
            return hex.ToString();
        }

        private string logData()
        {
            var loc3 = 0;
            var loc4 = 0;
            var loc5 = 0;
            var loc6 = "";
            List<string> list = new List<string>();
            List<int> list1 = new List<int>();
            List<byte[]> list2 = new List<byte[]>();
            if (saltNumericsOrigin == null)
            {
                for (int i = 0; i < saltCharactersAllowedString.Length; i++)
                    list.Add(saltCharactersAllowedString[i].ToString());
                saltCharactersAllowed = list.ToArray();
                saltCharactersAllowedCopy = list.ToArray(); // same thing
                list.Clear(); // refresh for new info
                for (int i = 0; i < saltCharactersString.Length; i++)
                    list.Add(saltCharactersString[i].ToString());
                saltCharactersOrigin = list.ToArray();
                saltNumericsOrigin = new int[] { };
                saltNumerics = new int[] { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 };
                loc3 = 0;
                while(loc3 < saltCharactersOrigin.Length)
                {
                    list1.Add(saltCharactersOrigin[loc3][0]);
                    loc3++;
                }
                saltNumericsOrigin = list1.ToArray();
            }
            var loc1 = 0;
            while(loc1 < saltCharactersAllowedString.Length)
            {
                saltCharactersAllowedCopy[loc1] = saltCharactersAllowed[loc1];
                loc1++;
            }
            var loc2 = 0;
            while(loc2 < saltCharactersOrigin.Length)
            {
                loc4 = saltNumericsOrigin[loc2];
                if (loc2 % 2 == 0)
                    loc4 = loc4 + loc2;
                else
                    loc4 = loc4 - loc2;
                loc5 = loc4 % saltCharactersAllowedString.Length;
                loc6 = saltCharactersAllowedCopy[loc5];
                list2.Add(Encoding.UTF8.GetBytes(loc6));
                swapSaltIndexes(loc5, saltCharactersAllowedCopy);
                loc2++;
            }
            saltNumericsBytes = Combine(list2.ToArray());
            return Encoding.UTF8.GetString(saltNumericsBytes);
        }

        private byte[] Combine(params byte[][] arrays)
        {
            byte[] rv = new byte[arrays.Sum(a => a.Length)];
            int offset = 0;
            foreach (byte[] array in arrays)
            {
                System.Buffer.BlockCopy(array, 0, rv, offset, array.Length);
                offset += array.Length;
            }
            return rv;
        }

        private void swapSaltIndexes(int param1, object[] param2)
        {
            var loc3 = param2.Length;
            var loc4 = (param1 + 14) % loc3;
            var loc5 = loc4 - 1 < 0 ? (int)loc3 - 1 : (int)loc4 - 1;
            var loc6 = loc4 + 1 > loc3 - 1 ? 0 : (int)loc4 + 1;
            var loc7 = param2[loc5];
            param2[loc5] = param2[loc6];
            param2[loc6] = loc7;
        }

        private PropertyInfo[] GetProperties(object obj)
        {
            return obj.GetType().GetProperties();
        }

        private string fromArray(object[] param1)
        {
            if (param1 == null)
                return "";
            var loc2 = "";
            foreach(var loc3 in param1)
                loc2 += fromObjectInner(loc3);
            return loc2;
        }

        private string fromObjectInner(object param1)
        {
            if (param1 == null || param1 is TicketHeader)
                return "";
            if (param1 is string || param1 is int)
                return param1.ToString();
            if (param1 is float || param1 is int)
                return fromNumber(Convert.ToInt32(param1));
            if (param1 is Boolean || param1 is bool)
                return !!(Boolean)param1 ? "True" : "False";
            if (param1 is DateTime)
                return DateTime.UtcNow.Year.ToString() + DateTime.UtcNow.Month.ToString() + DateTime.UtcNow.Day.ToString();
            if (param1 is byte[] || param1 is Byte[])
                return fromByteArray(param1 as byte[]);
            if (param1 is object[])
                return fromArray(param1 as object[]);
            if (param1 is object)
                return fromObject(param1);
            return "";
        }

        private string fromObject(object param1)
        {
            if (param1 == null || param1.ToString().Contains("Ticket"))
                return "";

            var loc2 = "";
            List<string> objectNames = new List<string>();
            string[] objectNamesArray = new string[] { };
            foreach (var som in GetProperties(param1))
                objectNames.Add(som.Name);

            objectNamesArray = objectNames.ToArray();
            Array.Sort(objectNamesArray);

            foreach (var ran in objectNamesArray)
                loc2 += fromObjectInner(param1.GetType().GetProperty(ran).GetValue(param1, null));

            return loc2;
            // msp can smd - Desource
        }

        private string fromNumber(int param1)
        {
            var loc2 = param1.ToString();
            var loc3 = loc2.IndexOf('.');
            if (loc3 >= 0 && loc2.Length > loc3 + 5)
                return loc2.Substring(0, loc3 + 5);
            return loc2;
        }

        private string fromByteArray(byte[] param1)
        {
            var ms = new MemoryStream(param1);
            List<byte> list2 = new List<byte>();
            if (param1.Length <= 20)
                return HexStringFromBytes(param1);
            var loc3 = new byte[] { };
            var loc4 = param1.Length / 20;
            var loc5 = 0;
            while(loc5 < 20)
            {
                ms.Position = loc4 * loc5;
                list2.Add(new BinaryReader(ms).ReadByte());
                loc5++;
            }
            loc3 = list2.ToArray();
            return HexStringFromBytes(loc3);
        }

        public string getEndData(object[] param1)
        {
            var loc3 = "";
            try
            {
                foreach(var loc2 in param1)
                {
                    if(loc2 is TicketHeader)
                    {
                        loc3 = (loc2 as TicketHeader).Ticket;
                        var loc4 = new Stack<string>(loc3.Split(','));
                        return loc4.Pop().Substring(0, 5);
                    }
                }
            }
            catch(Exception)
            {
            }
            return "v1n3g4r";
        }

    }
}
