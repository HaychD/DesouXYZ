using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesouXYZ.AMF.Services
{
    public class AMFUserSessionService
    {

        private Request request;
        private string server;

        public dynamic ActorNameCache;

        public AMFUserSessionService(string serv)
        {
            request = new Request();
            server = serv;
        }

        public string GetActorNameFromId(object actorid)
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.UserSession.AMFUserSessionService.GetActorNameFromId", new object[] { actorid }, true));
                ActorNameCache = response;
                if (response != null)
                    return (string)response;
                else
                    return null;
            }
            catch (Exception) { return null; }
        }

        public async Task<string> GetActorNameFromIdAsync(object actorid)
            => await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.UserSession.AMFUserSessionService.GetActorNameFromId", new object[] { actorid }, true));
                    ActorNameCache = response;
                    if (response != null)
                        return (string)response;
                    else
                        return null;
                }
                catch (Exception) { return null; }
            });

    }
}
