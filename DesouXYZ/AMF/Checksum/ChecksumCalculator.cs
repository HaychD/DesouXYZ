using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using FluorineFx;
using FluorineFx.AMF3;
using DesouXYZ.AMF.Extensions;
using System.IO;

namespace DesouXYZ.AMF.Checksum
{
    public class ChecksumCalculator
    {

        private static ByteArray hashBytes = null;
        private static string saltCharactersString = A.e();
        private static string saltCharactersAllowedString = A.i();
        private static string[] saltCharactersOrigin = null;
        private static string[] saltCharactersAllowed = null;
        private static string[] saltCharactersAllowedCopy = null;
        private static PushPopIntArray saltNumericsOrigin = null;
        private static int[] saltNumerics = null;
        private static ByteArray saltNumericBytes = new ByteArray();

        private Dictionary<string, object> mVariableDictionary;
        private Dictionary<object, object> checkedObjects;

        public ChecksumCalculator()
        {
            this.mVariableDictionary = new Dictionary<string, object>();
            this.checkedObjects = new Dictionary<object, object>();
        }

        public string createChecksum(object[] param1)
        {
            hashBytes = new ByteArray();
            hashBytes.Position = 0;
            hashBytes.WriteUTFBytes(this.fromArray(param1) + this.getEndData(param1) + this.getLogData());
            return Hex.FromArray(SHA1.Create().ComputeHash(hashBytes.ToArray()));
        }

        private string getLogData()
        {
            var loc1 = 0;
            var loc2 = 0;
            var loc3 = 0;
            var loc4 = 0;
            var loc5 = 0;
            var loc6 = "";
            saltNumericBytes.Position = 0;

            if (saltNumericsOrigin == null)
            {
                saltCharactersAllowed = saltCharactersAllowedString.Splitter();
                saltCharactersAllowedCopy = saltCharactersAllowedString.Splitter();
                saltCharactersOrigin = saltCharactersString.Splitter();
                saltNumericsOrigin = new PushPopIntArray(16);
                saltNumerics = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

                while (loc3 < saltCharactersOrigin.Length)
                {
                    saltNumericsOrigin.Push(saltCharactersOrigin[loc3][0]);
                    loc3++;
                }
            }

            while (loc1 < saltCharactersAllowedString.Length)
            {
                saltCharactersAllowedCopy[loc1] = saltCharactersAllowed[loc1];
                loc1++;
            }

            while (loc2 < saltCharactersOrigin.Length)
            {
                loc4 = saltNumericsOrigin.ToArray()[loc2];

                if (loc2 % 2 == 0)
                    loc4 += loc2;
                else
                    loc4 -= loc2;

                loc5 = loc4 % saltCharactersAllowedString.Length;
                loc6 = saltCharactersAllowedCopy[loc5];
                saltNumericBytes.WriteUTFBytes(loc6);

                this.swapSaltIndexes(loc5, saltCharactersAllowedCopy);
                loc2++;
            }

            saltNumericBytes.Position = 0;
            return saltNumericBytes.ReadUTFBytes(saltNumericBytes.Length);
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

        private string fromArray(object[] param1)
        {
            if (param1 == null)
                return "";
            var loc2 = "";
            foreach (var loc3 in param1)
                loc2 += this.fromObjectInner(loc3);
            return loc2;
        }

        private PropertyInfo[] GetProperties(object obj)
            => obj.GetType().GetProperties();

        private string fromObject(object param1)
        {
            if (param1 == null)
                return "";

            var loc2 = "";
            List<string> objectNames = new List<string>();
            string[] objectNamesArray = new string[] { };

            foreach (var som in GetProperties(param1))
                if (som.Name != "AMF_CLASSNAME")
                    objectNames.Add(som.Name);

            objectNamesArray = objectNames.ToArray();
            Array.Sort(objectNamesArray);

            foreach (var ran in objectNamesArray)
                loc2 += this.fromObjectInner(param1.GetType().GetProperty(ran).GetValue(param1, null));

            return loc2;
            // msp can smd - Desource
        }

        private string fromObjectInner(object param1)
        {
            //dynamic dyn = (dynamic)param1;

            if (param1 == null || param1 is TicketHeader)
                return "";

            if (param1 is int || param1 is string)
                return param1.ToString();

            if (param1 is float || param1 is decimal || param1 is double || param1 is long)
                return this.fromNumber(param1);

            if (param1 is bool || param1 is Boolean)
                return !!(Boolean)param1 ? "True" : "False";

            if (param1 is DateTime)
            {
                DateTime date = (DateTime)param1;
                date = date.ToUniversalTime();
                return date.Year.ToString() + (date.Month - 1).ToString() + date.Day.ToString();
            }

            if (param1 is ByteArray)
                return this.fromByteArray(param1 as ByteArray);

            if (param1 is byte[] || param1 is Byte[])
                return this.fromByteArray(param1 as byte[]);

            if (param1 is ArrayCollection)
                return this.fromArray((param1 as ArrayCollection).ToArray());

            if (param1 is object[])
                return this.fromArray(param1 as object[]);

            if (param1 is object)
                return this.fromObject(param1);

            return "";
        }

        private bool isAsyncResponse(object param1)
        {
            try
            {
                dynamic loc1 = (dynamic)param1;

                if (loc1.AMF_CLASSNAME != null)
                {
                    string loc2 = (string)loc1.AMF_CLASSNAME;
                    return loc2 != null && loc2.IndexOf("System.Threading.Tasks.Task") >= 0;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string fromNumber(object param1)
        {
            var loc2 = param1.ToString();
            var loc3 = loc2.IndexOf('.');
            if (loc3 >= 0 && loc2.Length > loc3 + 5)
                return loc2.Substring(0, loc3 + 5);
            return loc2;
        }

        private string fromByteArray(ByteArray param1)
        {
            if (param1.Length <= 20)
                return Hex.FromArray(param1.ToArray());

            var loc3 = new ByteArray();
            var loc4 = param1.Length / 20;
            var loc5 = 0;

            while (loc5 < 20)
            {
                param1.Position = (uint)(loc4 * loc5);
                loc3.WriteByte(param1.ReadByte());
                loc5++;
            }

            return Hex.FromArray(loc3.ToArray());
        }

        private string fromByteArray(byte[] param1)
        {
            var ms = new MemoryStream(param1);
            List<byte> list2 = new List<byte>();
            if (param1.Length <= 20)
                return Hex.FromArray(param1);
            var loc3 = new byte[] { };
            var loc4 = param1.Length / 20;
            var loc5 = 0;
            while (loc5 < 20)
            {
                ms.Position = loc4 * loc5;
                list2.Add(new BinaryReader(ms).ReadByte());
                loc5++;
            }
            loc3 = list2.ToArray();
            return Hex.FromArray(loc3);
        }

        private string getEndData(object[] param1)
        {
            try
            {
                foreach (var loc2 in param1)
                {
                    if (loc2 is TicketHeader)
                    {
                        var loc3 = (loc2 as TicketHeader).Ticket;
                        var loc4 = new Stack<string>(loc3.Split(','));
                        return loc4.Pop().Substring(0, 5);
                    }
                }
            }
            catch (Exception)
            {
            }
            return "v1n3g4r";
        }

    }
}
