using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Azs.Shared;

namespace Azs.Client
{
    public class NetworkClient
    {
        private const string Host = "127.0.0.1";
        private const int Port = 8888;

        public NetworkPacket Send(string command, object payloadObject)
        {
            try
            {
                using var client = new TcpClient(Host, Port);
                using var stream = client.GetStream();
                using var writer = new BinaryWriter(stream, Encoding.UTF8);
                using var reader = new BinaryReader(stream, Encoding.UTF8);

                string payloadJson = payloadObject is string str ? str : JsonSerializer.Serialize(payloadObject);

                var packet = new NetworkPacket
                {
                    Command = command,
                    Payload = payloadJson
                };

                string requestJson = JsonSerializer.Serialize(packet);
                writer.Write(requestJson);

                string responseJson = reader.ReadString();
                return JsonSerializer.Deserialize<NetworkPacket>(responseJson);
            }
            catch (Exception ex)
            {
                return new NetworkPacket
                {
                    Command = "RESPONSE_ERROR",
                    Payload = $"Не удалось связаться с сервером: {ex.Message}"
                };
            }
        }
    }
}
