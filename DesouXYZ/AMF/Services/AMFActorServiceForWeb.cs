using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesouXYZ.AMF.Checksum;
using Newtonsoft.Json;

namespace DesouXYZ.AMF.Services
{
    public class AMFActorServiceForWeb
    {

        private Request request;
        private string server;

        public AMFActorServiceForWeb(string serv)
        {
            request = new Request();
            server = serv;
        }

        public bool SetColorOnActorItem(object actorid, string swf, int clothesid, int clothescategoryid, string colors, string ticket)
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.ActorService.AMFActorServiceForWeb.SetColorOnActorItemNew", new object[] { TicketGenerator.GenerateHeader(ticket), actorid, new object[] { clothesid }, new object[] { clothescategoryid }, new object[] { true }, new object[] { colors.ToLower().Replace("0xskincolor", "skincolor").Replace(" ", "") } }, true));
                if ((string)response == "null" || response == null)
                    return true;
                else
                    return false;
            }
            catch(Exception) { return false; }
        }

        public async Task<bool> SetColorOnActorItemAsync(object actorid, string swf, int clothesid, int clothescategoryid, string colors, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.ActorService.AMFActorServiceForWeb.SetColorOnActorItem", new object[] { TicketGenerator.GenerateHeader(ticket), actorid, new object[] { clothesid }, new object[] { swf }, new object[] { clothescategoryid }/*, new object[] { false }*/, new object[] { colors.ToLower().Replace("0xskincolor", "skincolor").Replace(" ", "") } }, true, true));
                    if ((string)response == "null" || response == null)
                        return true;
                    else
                        return false;
                }
                catch (Exception) { return false; }
            });

    }
}
