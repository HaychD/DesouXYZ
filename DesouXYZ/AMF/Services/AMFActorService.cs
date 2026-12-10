using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace DesouXYZ.AMF.Services
{
    public class AMFActorService
    {

        private Request request;
        private string server;

        public dynamic ActorIdCache;

        public AMFActorService(string serv)
        {
            request = new Request();
            server = serv;
        }

        public int GetActorIdByName(string user)
        {
            try
            {
                if(string.IsNullOrEmpty(user))
                    return 0;
                else
                {
                    dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.AMFActorService.GetActorIdByName", new object[] { user }, true));
                    ActorIdCache = response;
                    if(response != null)
                        return (int)response;
                    else
                        return 0;
                }
            }
            catch(Exception) { return 0; }
        }

        public async Task<int> GetActorIdByNameAsync(string user)
            => await Task.Run(async () =>
            {
                try
                {
                    if (string.IsNullOrEmpty(user))
                        return 0;
                    else
                    {
                        dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.AMFActorService.GetActorIdByName", new object[] { user }, true));
                        ActorIdCache = response;
                        if (response != null)
                            return (int)response;
                        else
                            return 0;
                    }
                }
                catch (Exception) { return 0; }
            });

    }
}
