using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using FluorineFx.AMF3;
using FluorineFx.IO;
using Newtonsoft.Json;

namespace DesouXYZ.AMF.Extensions
{
    public class AmfWebClient : WebClient
    {
        AMFMessage message;
        string amfMethod = "";

        public AmfWebClient(string method)
        {
            message = new AMFMessage(3);
            amfMethod = method;
        }

        public void addAmfHeader(string headerName, bool mustUnderstand, object content)
            => message.AddHeader(new AMFHeader(headerName, mustUnderstand, content));

        public byte[] sendRequest(string server, object content)
        {
            message.AddBody(new AMFBody(amfMethod, "/1", content));
            var stream = new MemoryStream();
            AMFSerializer serial = new AMFSerializer(stream);
            serial.WriteMessage(message);
            serial.Flush();

            return this.UploadData(Server.Endpoints[server] + amfMethod, "POST", stream.ToArray());
        }

        public async Task<byte[]> sendRequestAsync(string server, object content)
            => await Task.Run(async () =>
            {
                message.AddBody(new AMFBody(amfMethod, "/1", content));
                var stream = new MemoryStream();
                AMFSerializer serial = new AMFSerializer(stream);
                serial.WriteMessage(message);
                serial.Flush();

                return await this.UploadDataTaskAsync(Server.Endpoints[server] + amfMethod, "POST", stream.ToArray());
            });

    }
}
