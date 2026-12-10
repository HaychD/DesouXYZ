using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesouXYZ.AMF.Services
{
    public class AMFOs
    {

        private Request request;
        private string server;

        public AMFOs(string serv)
        {
            request = new Request();
            server = serv;
        }

        public void CreateOsRef()
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.Os.AMFOs.CreateOsRef", new object[] { }, true));
                if (response != null)
                    return;
                else
                    Server.sessionId = "";
            }
            catch(Exception) { Server.sessionId = ""; }
        }

        public async Task CreateOsRefAsync()
        {
            await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.Os.AMFOs.CreateOsRef", new object[] { }, true));
                    if (response != null)
                        await RunOsCheckAsync((string)response.RefId, "468:11:10:740:2942:1244:608:1761:6333:2270:4091:2600:4213:3148:618:34469:1156:2898:1063:83:559:125:122:195:637:6844:1862:4116:3202:8234:6009:28425:470:16:34:26:58:125:811:1664:3129:8146:2908:8213:3929:1703:952:33343");
                    else
                        Server.sessionId = "";
                }
                catch (Exception) { Server.sessionId = ""; }
            });
        }

        private void RunOsCheck(string RefId)
        {
            try
            {
                //if (Server.sessionId != "")
                //    return;

                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.Os.AMFOs.RunOsCheck", new object[] { RefId, "1707:228:302:655:545:922:598:2447:6718:5588:8047:10208:2682:802:4770:19310:760:108:489:4347:3751:7322:6391:10075:4119:2643:964:7453:1004:1705:336:14062:727:280:1137:678:4753:1831:4706:9758:6018:6241:10470:3993:1090:258:106:13482" }, true));
                if (response != null)
                    Server.sessionId = (string)response;
                else
                    Server.sessionId = "";
            }
            catch(Exception) { Server.sessionId = ""; }
        }

        private async Task RunOsCheckAsync(string RefId, string Histogram)
        {
            await Task.Run(async () =>
            {
                try
                {
                    //if (Server.sessionId != "")
                    //    return;

                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.Os.AMFOs.RunOsCheck", new object[] { RefId, Histogram }, true));
                    if (response != null)
                        Server.sessionId = (string)response;
                    else
                        Server.sessionId = "";
                }
                catch (Exception) { Server.sessionId = ""; }
            });
        }

    }
}
