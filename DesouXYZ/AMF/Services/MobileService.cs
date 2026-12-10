using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Windows.Forms;
using DesouXYZ.AMF.Checksum;

namespace DesouXYZ.AMF.Services
{
    public class MobileService
    {

        private Request request;
        private string server;

        public MobileService(string serv)
        {
            request = new Request();
            server = serv;
        }

        public async Task RequestAwardAsync(object actorId, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.AMFMobileService.RequestAward", new object[] { TicketGenerator.GenerateHeader(ticket), actorId, new valueObjects.AwardTypeData { Type = 1, Id = 22862 } }, true, true));

                    if (response != null)
                        MessageBox.Show($"{(string)response.Code} | {(string)response.Description}");
                    else
                        MessageBox.Show(JsonConvert.SerializeObject(response));
                }
                catch (Exception x) { MessageBox.Show(x.ToString()); }
            });

        public async Task LoginEventAsync(string actorName, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    await request.ExecuteAsync(server, "MovieStarPlanet.WebService.Moderation.AMFModeration.LoginEvent", new object[] { TicketGenerator.GenerateHeader(ticket), actorName }, true, true);
                }
                catch (Exception x) { MessageBox.Show(x.ToString()); }
            });

        public async Task AddUserGamePointsAsync(object actorId, int famePoints, int experiencePoints, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    MessageBox.Show(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.AMFMobileService.AddUserGamePoints", new object[] { TicketGenerator.GenerateHeader(ticket), actorId, new valueObjects.UserPointsData { ExperiencePoints = experiencePoints, FamePoints = famePoints } }, true, true));
                }
                catch (Exception x) { MessageBox.Show(x.ToString()); }
            });

        public async Task GetUserGameStatusDataAsync(object actorId, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    MessageBox.Show(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.AMFMobileService.GetUserGameStatusData", new object[] { TicketGenerator.GenerateHeader(ticket), actorId }, true, true));
                }
                catch (Exception x) { MessageBox.Show(x.ToString()); }
            });

    }
}
