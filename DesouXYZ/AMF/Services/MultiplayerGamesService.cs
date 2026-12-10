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
    public class MultiplayerGamesService
    {

        private Request request;
        private string server;

        public MultiplayerGamesService(string serv)
        {
            request = new Request();
            server = serv;
        }

        public async Task GiveMultiplayerEarningsAsync(object actorId, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    MessageBox.Show(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.MultiplayerGames.MultiplayerGamesService.GiveMultiplayerEarnings", new object[] { TicketGenerator.GenerateHeader(ticket), actorId, 2, 2, 4 }, true));
                }
                catch (Exception x) { MessageBox.Show(x.ToString()); }
            });

        public async Task GiveMultiplayerEarningsMobileAsync(object actorId, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    MessageBox.Show(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.MultiplayerGames.MultiplayerGamesService.GiveMultiplayerEarnings", new object[] { TicketGenerator.GenerateHeader(ticket), actorId, 2, 2, 4 }, true, true));
                }
                catch (Exception x) { MessageBox.Show(x.ToString()); }
            });

    }
}
