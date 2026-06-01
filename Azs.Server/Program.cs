using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using Azs.Server.Data;
using Azs.Shared;

namespace Azs.Server
{
    class Program
    {
        //private static readonly IAzsRepository _repository = new EfRepository();
     private static readonly IAzsRepository _repository = new SqlRepository(); // PERECKLUCHALKA

        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "Бэкенд-сервер АЗС (TCP Listener)";
            Console.WriteLine("=== Запуск сервера АЗС ===");

            TcpListener listener = new TcpListener(IPAddress.Any, 8888);
            listener.Start();
            Console.WriteLine("Сервер успешно запущен и ожидает подключений на порту 8888...");

            while (true)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();

                    System.Threading.ThreadPool.QueueUserWorkItem(HandleClient, client);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при приеме подключения: {ex.Message}");
                }
            }
        }

        private static void HandleClient(object state)
        {
            using TcpClient client = (TcpClient)state;
            using NetworkStream stream = client.GetStream();
            using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8);
            using BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8);

            try
            {
                string jsonRequest = reader.ReadString();
                var packet = JsonSerializer.Deserialize<NetworkPacket>(jsonRequest);

                if (packet == null) return;

                Console.WriteLine($"[Запрос] Получена команда: {packet.Command}");

                var responsePacket = ProcessCommand(packet);

                string jsonResponse = JsonSerializer.Serialize(responsePacket);
                writer.Write(jsonResponse);
            }
            catch (Exception ex)
            {
                // КРИТИЧЕСКИ ВАЖНО: Выводим ошибку в черное окно сервера
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[КРИТИЧЕСКАЯ ОШИБКА БЭКЕНДА]: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"[Детали]: {ex.InnerException.Message}");
                Console.ResetColor();
            }
        }

        private static NetworkPacket ProcessCommand(NetworkPacket packet)
        {
            var response = new NetworkPacket { Command = "RESPONSE_SUCCESS" };

            try
            {
                switch (packet.Command)
                {
                    case "AUTH":
                        var loginData = JsonSerializer.Deserialize<WorkShift>(packet.Payload);

                        var activeShift = _repository.Authenticate(loginData.Login, loginData.PasswordHash);

                        if (activeShift != null)
                        {
                            response.Payload = JsonSerializer.Serialize(activeShift);
                        }
                        else
                        {
                            response.Command = "RESPONSE_ERROR";
                            response.Payload = "Неверный логин или пароль, либо смена не открыта.";
                        }
                        break;

                    case "ADD_SALE":
                        var newSale = JsonSerializer.Deserialize<Sale>(packet.Payload);
                        _repository.AddSale(newSale);
                        response.Payload = "Продажа успешно добавлена.";
                        break;

                    case "UPDATE_SALE":
                        var existingSale = JsonSerializer.Deserialize<Sale>(packet.Payload);
                        _repository.UpdateSale(existingSale);
                        response.Payload = "Данные продажи успешно обновлены.";
                        break;

                    case "DELETE_SALE":
                        int saleIdToDelete = JsonSerializer.Deserialize<int>(packet.Payload);
                        _repository.DeleteSale(saleIdToDelete);
                        response.Payload = "Продажа успешно удалена.";
                        break;

                    case "GET_SALES_FILTER":
                        var filterData = JsonSerializer.Deserialize<Dictionary<string, int?>>(packet.Payload);
                        int? pumpId = filterData.ContainsKey("PumpId") ? filterData["PumpId"] : null;
                        int? cardId = filterData.ContainsKey("CardId") ? filterData["CardId"] : null;

                        var filteredSales = _repository.GetSalesWithFilter(pumpId, cardId);
                        response.Payload = JsonSerializer.Serialize(filteredSales);
                        break;

                    default:
                        response.Command = "RESPONSE_ERROR";
                        response.Payload = "Неизвестная сетевая команда.";
                        break;
                }
            }
            catch (Exception ex)
            {
                response.Command = "RESPONSE_ERROR";
                response.Payload = $"Ошибка бэкенда: {ex.Message}";
            }

            return response;
        }
    }
}
