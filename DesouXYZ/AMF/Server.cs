using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using Newtonsoft.Json.Linq;
using DesouXYZ.AMF.Extensions;
using DesouXYZ.AMF.Services;
using System.Collections.Specialized;
using System.Drawing;
using System.Windows.Forms;

namespace DesouXYZ.AMF
{
    public static class Server
    {
        public static string sessionId = "";

        public static NameValueCollection EndpointServers = new NameValueCollection()
        {
            { "us", "us" },
            { "gb", "gb" },
            { "ca", "ca" },
            { "au", "au" },
            { "nz", "nz" },
            { "fr", "fr" },
            { "pl", "pl" },
            { "de", "de" },
            { "nl", "nl" },
            { "dk", "dk" },
            { "se", "se" },
            { "no", "no" },
            { "fi", "fi" },
            { "tr", "tr" },
            { "ie", "ie" },
            { "es", "es" }
        };

        public static NameValueCollection Endpoints = new NameValueCollection()
        {
            { "us", "" },
            { "gb", "" },
            { "ca", "" },
            { "au", "" },
            { "nz", "" },
            { "fr", "" },
            { "pl", "" },
            { "de", "" },
            { "nl", "" },
            { "dk", "" },
            { "se", "" },
            { "no", "" },
            { "fi", "" },
            { "tr", "" },
            { "ie", "" },
            { "es", "" }
        };

        public static AmfWebClient SetupClient(string server, string method, bool isMobile = false)
        {
            server = server.ToLower();

            if (string.IsNullOrEmpty(Endpoints[0]))
                GetAPIService();

            using(AmfWebClient c = new AmfWebClient(method))
            {
                if(server == "tr")
                    c.Headers.Add("Origin", "https://www.moviestarplanet.com.tr");

                if(isMobile)
                {
                    c.Headers[HttpRequestHeader.Host] = $"ws-{server.ToLower()}.mspapis.com";
                    c.Headers[HttpRequestHeader.UserAgent] = @"Mozilla/5.0 (Android; U; en) AppleWebKit/533.19.4 (KHTML, like Gecko) AdobeAIR/33.1";
                    c.Headers[HttpRequestHeader.Referer] = "app:/MSPPreloader.swf/[[DYNAMIC]]/1";
                    c.Headers[HttpRequestHeader.ContentType] = "application/x-amf";
                    c.Headers[HttpRequestHeader.Cookie] = "ASP.NET_SessionId=fbvjaxeci5prwzrwx00mmapf";
                    c.Headers.Add("x-flash-version", "33,1,1,686");
                }
                else
                {
                    c.Headers[HttpRequestHeader.Host] = $"ws-{server.ToLower()}.mspapis.com";
                    c.Headers[HttpRequestHeader.UserAgent] = "Mozilla/5.0 (Windows; U; en) AppleWebKit/533.19.4 (KHTML, like Gecko) AdobeAIR/32.0";
                    c.Headers[HttpRequestHeader.Referer] = "app:/cache/t1.bin/[[DYNAMIC]]/2";
                    c.Headers[HttpRequestHeader.ContentType] = "application/x-amf";
                    c.Headers[HttpRequestHeader.Cookie] = "ASP.NET_SessionId=zivwfoe0hivpfrb14vpg2k4x";
                    c.Headers.Add("x-flash-version", "32,0,0,100");
                }

                return c;
            }
        }

        private static void GetAPIService()
        {
            try
            {
                Parallel.For(0, EndpointServers.Count, i =>
                {
                    using(WebClient c = new WebClient())
                    {
                        JObject o = JObject.Parse(c.DownloadString("https://disco.mspapis.com/disco/v1/services/msp/" + EndpointServers[i] + "?services=mspwebservice"));
                        Endpoints[EndpointServers[i]] = (string)o["Services"][0]["Endpoint"] + "/Gateway.aspx?method=";
                    }
                });
            }
            catch(Exception) { }
        }

        public static bool DoesServerExist(string server)
        {
            switch(server.ToLower())
            {
                case "us":
                    return true;
                case "gb":
                    return true;
                case "uk":
                    return true;
                case "ca":
                    return true;
                case "au":
                    return true;
                case "nz":
                    return true;
                case "fr":
                    return true;
                case "pl":
                    return true;
                case "de":
                    return true;
                case "nl":
                    return true;
                case "dk":
                    return true;
                case "se":
                    return true;
                case "no":
                    return true;
                case "fi":
                    return true;
                case "tr":
                    return true;
                case "ie":
                    return true;
                case "es":
                    return true;
                default:
                    return false;
            }
        }

        public static object NumberTypeConversion(long n)
        {
            try
            {
                if ((long)n >= Int32.MinValue && (long)n <= Int32.MaxValue)
                    return Convert.ToInt32(n);
                else if ((long)n >= Int64.MinValue && (long)n <= Int64.MaxValue)
                    return Convert.ToInt64(n);

                return Convert.ToInt32(n);
            }
            catch (Exception) { return Convert.ToInt32(n); }
        }

        public static async Task<Image> GetPlayerProfileAsync(string server, string actorid)
            => await Task.Run(async () =>
            {
                try
                {
                    using (WebClient c = new WebClient())
                    {
                        byte[] imageData = await c.DownloadDataTaskAsync("https://snapshots.mspcdns.com/v1/MSP/" + server.ToLower() + "/snapshot/moviestar/" + actorid + ".jpg?modifiedOn=" + DateTimeOffset.Now.ToUnixTimeSeconds().ToString());

                        var stream = new MemoryStream(imageData);
                        return Image.FromStream(stream);
                    }
                }
                catch (Exception) { return null; }
            });

        public static int GetColorSlotsAmount(string scheme)
        {
            try
            {
                if(string.IsNullOrEmpty(scheme))
                    return 0;
                else
                    return scheme.Split(',').Select(s => s).Where(s => s.ToLower().Contains("0x")).Count();
            }
            catch(Exception) { return 0; }
        }

        public static string[] GetDefaultColors(string scheme)
        {
            try
            {
                if(string.IsNullOrEmpty(scheme))
                    return new string[] { };
                else
                    return scheme.Split(',').Select(s => s).Where(s => s.ToLower().Contains("0x")).ToArray();
            }
            catch(Exception) { return new string[] { }; }
        }

        public static bool ItemExists(string itemname, string relid, dynamic items)
        {
            try
            {
                foreach(var item in items)
                    if((string)item.Cloth.Name == itemname && (string)item.ActorClothesRelId != relid)
                        return true;

                return false;
            }
            catch(Exception x) { MessageBox.Show(x.ToString()); return false; }
        }

    }
}
