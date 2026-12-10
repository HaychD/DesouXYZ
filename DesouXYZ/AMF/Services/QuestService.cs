using DesouXYZ.AMF.Checksum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesouXYZ.AMF.Services
{
    public class QuestService
    {

        private Request request;
        private string server;

        public QuestService(string serv)
        {
            request = new Request();
            server = serv;
        }



        public async Task ClaimRewardForClientAsync(object actorId, object questId, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    MessageBox.Show(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.Quest.AMFQuestService.ClaimRewardForDownloadableClient", new object[] { TicketGenerator.GenerateHeader(ticket), actorId, 0, questId }, true));
                }
                catch (Exception x) { MessageBox.Show(x.ToString()); }
            });

    }
}
