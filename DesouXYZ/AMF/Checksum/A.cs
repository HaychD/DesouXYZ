using FluorineFx.AMF3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesouXYZ.AMF.Extensions;

namespace DesouXYZ.AMF.Checksum
{
    public static class A
    {

        public static string e()
            => uc();

        private static string uc()
        {
            ByteArray loc1 = Base64.DecodeToByteArray("VpZNhEvnYuZF1YDdFFcy10infFhbEPZt");
            var loc2 = 0;
            var loc3 = loc1.ToArray();

            while (loc2 < loc3.Length)
            {
                loc3[loc2] = (byte)(loc3[loc2] - (loc2 + 1) * 222);
                loc2++;
            }

            loc1 = new ByteArray(loc3);
            loc1.Uncompress();
            loc1.Position = 0;

            return loc1.ReadUTFBytes(loc1.Length);
        }

        public static string i()
            => "UC4#Ti#DuwkJCov)!27Po#6d-FPzIET6kAmDqMsSK3^BKzhg0p+/Zaa4Z$iI+Xl2oHåpu+XA";

    }
}
