using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesouXYZ.AMF.Checksum;
using DesouXYZ.AMF.Extensions;

namespace DesouXYZ.AMF
{
    public class Request
    {

        private static ChecksumCalculator checksumCalculator;
        private static Response response;

        public Request()
        {
            checksumCalculator = new ChecksumCalculator();
            response = new Response();
        }

        public string Execute(string server, string method, object[] args, bool checksumRequired, bool isMobile = false)
        {
            if(Server.DoesServerExist(server))
            {
                var client = Server.SetupClient(server, method, isMobile);
                client.addAmfHeader("sessionID", false, (string.IsNullOrEmpty(Server.sessionId) ? Base64.Encode(new Random().Next().ToString()) : Server.sessionId));

                if(checksumRequired)
                    client.addAmfHeader("id", false, checksumCalculator.createChecksum(args));

                client.addAmfHeader("needClassName", false, true);

                return response.GetResponse(client.sendRequest(server, args));
            }
            else
                return null;
        }

        public async Task<string> ExecuteAsync(string server, string method, object[] args, bool checksumRequired, bool isMobile = false)
            => await Task.Run(async () =>
            {
                if(Server.DoesServerExist(server))
                {
                    var client = Server.SetupClient(server, method, isMobile);
                    client.addAmfHeader("sessionID", false, (string.IsNullOrEmpty(Server.sessionId) ? Base64.Encode(new Random().Next().ToString()) : Server.sessionId));

                    if(checksumRequired)
                        client.addAmfHeader("id", false, checksumCalculator.createChecksum(args));

                    client.addAmfHeader("needClassName", false, true);

                    return response.GetResponse(await client.sendRequestAsync(server, args));
                }
                else
                    return null;
            });

    }
}
