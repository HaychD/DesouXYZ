using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesouXYZ.AMF.Extensions;

namespace DesouXYZ.AMF.Services
{
    public class AMFUserServiceWeb
    {

        private Request request;
        private string server;

        public dynamic LoginCache;

        public AMFUserServiceWeb(string serv)
        {
            request = new Request();
            server = serv;
        }

        public dynamic Login(string user, string pass)
        {
            try
            {
                if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                    return null;
                else
                {
                    dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.User.AMFUserServiceWeb.Login", new object[] { user, pass, new object[] { null }, null, null, Base64.Encode(new Random().Next().ToString()) }, true));
                    LoginCache = response;
                    if (response != null)
                        return response;
                    else
                        return null;
                }
            }
            catch(Exception) { return null; }
        }

        public async Task<dynamic> LoginAsync(string user, string pass)
            => await Task.Run(async () =>
            {
                try
                {
                    if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                        return null;
                    else
                    {
                        dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.User.AMFUserServiceWeb.Login", new object[] { user, pass, new object[] { 0, 0, 0 }, null, null, "MSP1-Standalone:XXXXXX" }, true));
                        LoginCache = response;
                        if (response != null)
                            return response;
                        else
                            return null;
                    }
                }
                catch (Exception) { return null; }
            });

    }
}
