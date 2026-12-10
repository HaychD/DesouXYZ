using FluorineFx.AMF3;
using FluorineFx.IO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesouXYZ.AMF
{
    public class Response
    {

        private class FluorineFxConverter : JsonConverter
        {
            public override bool CanConvert(Type objectType)
            {
                return objectType == typeof(FluorineFx.AMF3.ByteArray) || objectType == typeof(DateTime);
            }

            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            {
                return null;
            }

            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
            {
                if (value is DateTime)
                {
                    DateTime date = (DateTime)value;
                    date.ToUniversalTime();

                    writer.WriteValue(date.Year.ToString() + "-" + date.Month.ToString("00") + "-" + date.Day.ToString("00") + "T" + date.Hour.ToString("00") + ":" + date.Minute.ToString("00") + ":" + date.Second.ToString("00") + "Z");
                }
                else if (value is ByteArray)
                {
                    ByteArrayConverter byteArrayConverter = new ByteArrayConverter();
                    if (byteArrayConverter.CanConvertTo(typeof(byte[])))
                    {
                        ByteArray bytes = (ByteArray)value;
                        writer.WriteValue(ByteArrayToString(bytes.ToArray()));
                    }
                }
            }

            private static string ByteArrayToString(byte[] bytes)
            {
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    var hex = b.ToString("x2");
                    sb.Append(hex);
                }

                return sb.ToString();
            }
        }

        public string GetResponse(byte[] amfData)
            => DecodeAMF(amfData);

        private string DecodeAMF(byte[] body, bool indent = false)
        {
            try
            {
                var jsonoutput = "";
                AMFMessage message = null;
                var stream = new MemoryStream(body);

                try
                {
                    var deserializer = new AMFDeserializer(stream);
                    message = deserializer.ReadAMFMessage();
                }
                catch(DecoderFallbackException)
                {
                    stream.Position = 0;

                    var reader = new AMFReader(stream);
                    reader.FaultTolerancy = true;

                    var data = reader.ReadAMF3Data();

                    message = new AMFMessage(3);
                    message.AddBody(new AMFBody(string.Empty, string.Empty, data));
                }

                foreach (var something in message.Bodies)
                {
                    if (indent)
                        jsonoutput = JsonConvert.SerializeObject(something.Content, Formatting.Indented, new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
                            Converters = { new FluorineFxConverter() }
                        });
                    else
                        jsonoutput = JsonConvert.SerializeObject(something.Content, new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
                            Converters = { new FluorineFxConverter() }
                        });
                }

                return jsonoutput;
            }
            catch (Exception) { return null; }
        }

    }
}
