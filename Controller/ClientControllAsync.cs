using DZ_UDP_chat_Client.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Message = DZ_UDP_chat_Client.Models.Message;

namespace DZ_UDP_chat_Client.Controller
{
    public class ClientControllAsync
    {
        public static event Action<Message> NewPrivateMessage;

        static Socket client;
        static Socket client_private;

        static readonly string ip_s = "127.0.0.1";
        static readonly string ip_m = "239.0.0.1";
        static readonly string local_ip = Dns.GetHostAddresses(Dns.GetHostName())
                        .First(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                        .ToString();

        static object lockObj = new object();
        static string path_log_error = Path.Combine(Directory.GetCurrentDirectory(), "ErrorLog.txt");

        static Dictionary<string, string> dictionary_clients = new Dictionary<string, string>();
        //Подключение к серверу
        public static void Start()
        {
            try
            {

                client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

                client.Bind(new IPEndPoint(IPAddress.Any, 42001));

                // Подписываемся на мультикаст-группу
                client.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership, new MulticastOption(IPAddress.Parse(ip_m), IPAddress.Any));

                client.ReceiveTimeout = 300;



                if (!File.Exists(path_log_error))
                {
                    File.Create(path_log_error).Dispose();
                }
   
            }
            catch(Exception e)
            {
                    File.AppendAllText(path_log_error, $"{e.Message} | {e.Source} | {DateTime.Now}\n");
            }
        }
        public static void StartPrivate()
        {
            try
            {

                client_private = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

                client_private.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                client_private.Bind(new IPEndPoint(IPAddress.Any, 42002));


                if (!File.Exists(path_log_error))
                {
                    File.Create(path_log_error).Dispose();
                }

            }
            catch (Exception e)
            {

                    File.AppendAllText(path_log_error, $"Private chat | {e.Message} | {e.TargetSite} | {DateTime.Now}\n");
            }
        }
        public static async void SendAsync(SynchronizationContext ctx, CancellationTokenSource cts, string txt, string name, string type)
        {
            await Task.Run(() =>
            {
                try
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        client.Close();
                        return;
                    }

                    //получение и перевод в байты сообщение
                    var ms = new Message { msg = txt, user_name = name, end_ip = local_ip };

                    if (type != null)
                        ms.type = type;

                    string JS = JsonSerializer.Serialize(ms);

                    byte[] data = Encoding.UTF8.GetBytes(JS);

                    byte[] bytes = new byte[data.Length + 4]; // Первые четыре байта на тип данных

                    BitConverter.GetBytes(1).CopyTo(bytes,0); // 1: Тип данных "Сообщения", 1: Тип данных "Пользователи"

                    Array.Copy(data, 0, bytes, 4, data.Length);

                    //Отправка сообщения серверу
                    IPAddress iPAddress = IPAddress.Parse(ip_s);

                    IPEndPoint iPEndPoint = new IPEndPoint(iPAddress, 42000);

                    client.SendTo(bytes, iPEndPoint);

                    lock (lockObj)
                    {
                        string keyIP = local_ip;

                        if (dictionary_clients.Keys.Any(k => k == keyIP))
                            dictionary_clients[keyIP] = name;
                        else
                            dictionary_clients.Add(keyIP, name);
                    }

                    if (dictionary_clients.Count > 0)
                    {
                        string JS_us = JsonSerializer.Serialize(dictionary_clients);

                        byte[] data_us = Encoding.UTF8.GetBytes(JS_us);

                        byte[] bytes_us = new byte[data_us.Length + 4];

                        BitConverter.GetBytes(2).CopyTo(bytes_us, 0);

                        Array.Copy(data_us, 0, bytes_us, 4, data_us.Length);

                        client.SendTo(bytes_us, iPEndPoint);
                    }




                }
                catch (Exception e)
                {
                    File.AppendAllText(path_log_error, $"{e.Message} | {e.Source} | {DateTime.Now}\n");
                }
            });
        }
        public static async void SendPrivateAsync(SynchronizationContext ctx, CancellationTokenSource cts, string textSend, string recipient)
        {
            await Task.Run(() =>
            {
                try
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        client.Close();
                        return;
                    }
                    Message ms = null;
                    lock (lockObj)
                    {
                        string end_point = local_ip;
                        string name = dictionary_clients[end_point.ToString()];
                        string send_point = dictionary_clients.FirstOrDefault(k => k.Value == recipient).Key;

                        ms = new Message { type = "private", msg = textSend, end_ip = end_point, send_ip = send_point, user_name = name };
                    }
                    string ms_js = JsonSerializer.Serialize(ms);
                    byte[] ms_bytes = Encoding.UTF8.GetBytes(ms_js);
                    byte[] data_type = new byte[ms_bytes.Length + 4];
                    BitConverter.GetBytes(1).CopyTo(data_type, 0);
                    Array.Copy(ms_bytes, 0, data_type, 4, ms_bytes.Length);

                    client_private.SendTo(data_type, new IPEndPoint(IPAddress.Parse(ip_s),42003));
                }
                catch(Exception e)
                {
                    File.AppendAllText(path_log_error, $"Private chat | {e.Message} | {e.TargetSite} | {DateTime.Now}\n");
                }
            }, cts.Token);
        }
        public static async void ReceiveAsync(SynchronizationContext ctx, CancellationTokenSource cts, ListBox listBoxChat, ListBox listBoxUsers)
        {
            await Task.Run(() =>
            {
                try
                {

                    //Запись сообщений от сервера
                    while (true)
                    {
                        if (cts.Token.IsCancellationRequested)
                        {
                            client.Close();
                            return;
                        }

                        var buf = new byte[60000];

                        EndPoint endPoint = new IPEndPoint(IPAddress.Any, 0);
                        int receivedBytes;

                        try
                        {
                            receivedBytes = client.ReceiveFrom(buf, ref endPoint); // Receive вызывает исключение по таймауту

                        }
                        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
                        {
                            // Игнорируем таймаут, продолжаем цикл
                            continue;
                        }
                        catch (ObjectDisposedException)
                        {
                            // Сокет закрыт, выходим
                            break;
                        }
                        
                        int data_type = BitConverter.ToInt32(buf,0);

                        if (data_type == 1)
                        {
                            // Десериализация сообщений
                            var ms_recev = Encoding.UTF8.GetString(buf, 4, receivedBytes - 4);
                            var ms = JsonSerializer.Deserialize<List<Message>>(ms_recev);

                            if (ms != null)
                            {
                                lock (lockObj)
                                {
                                    // Обновление формы
                                    foreach (var ns in ms)
                                    {
                                        ctx.Send(s => listBoxChat.Items.Add($"{ns.user_name}: {ns.msg}    [{ns.timestamp}]"), null);

                                    }
                                }
                            }
                        }

                        else if (data_type == 2)
                        {
                            // Десериализация пользователей
                            var users_recev = Encoding.UTF8.GetString(buf, 4, receivedBytes - 4);
                            var users = JsonSerializer.Deserialize<Dictionary<string, string>>(users_recev);

                            if (users != null)
                            {

                                foreach (var user in users)
                                {
                                    if (!dictionary_clients.Keys.Any(c => c == user.Key))
                                    {
                                        dictionary_clients.Add(user.Key, user.Value);
                                    }
                                    else if (dictionary_clients[user.Key] != user.Value)
                                    {
                                        dictionary_clients[user.Key] = user.Value;
                                    }
                                }

                                ctx.Send(s => listBoxUsers.Items.Clear(), null);

                                foreach (var client in dictionary_clients)
                                    ctx.Send(s => listBoxUsers.Items.Add(client.Value), null);
                            }
                        }
    
                    }
                        
                    
                }
                catch (Exception e)
                {

                     File.AppendAllText(path_log_error, $"{e.Message} | {e.Source} | {DateTime.Now}\n");
                }
            },cts.Token);

        }
        public static async void ReceivePrivateAsync(SynchronizationContext ctx, CancellationTokenSource cts, TextBox textBoxChat)
        {
            await Task.Run(() =>
            {
                try
                {
                    while (true)
                    {
                        if (cts.Token.IsCancellationRequested)
                        {
                            client_private.Close();
                            return;
                        }
                        EndPoint endPoint = new IPEndPoint(IPAddress.Any, 0);
                        byte[] buf = new byte[60000];
                        int recievedBytes;
                        try
                        {
                            recievedBytes = client_private.ReceiveFrom(buf, ref endPoint);
                        }
                        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
                        {
                            // Игнорируем таймаут, продолжаем цикл
                            continue;
                        }
                        string js_ms = Encoding.UTF8.GetString(buf, 0, recievedBytes);
                        Message ms = JsonSerializer.Deserialize<Message>(js_ms);

                        if(ms != null && ms.type == "private")
                        {
                            NewPrivateMessage?.Invoke(ms);

                            lock (lockObj)
                            {
                                ctx.Send(c => textBoxChat.Text += $"{ms.user_name}: {ms.msg}    [{ms.timestamp}]{Environment.NewLine}",null);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    File.AppendAllText(path_log_error, $"Private chat | {e.Message} | {e.TargetSite} | {DateTime.Now}\n");
                }
            }, cts.Token);
        }

        static public void Stop(CancellationTokenSource cts)
        {
            if (cts != null)
            {

                cts.Cancel();
                client?.Close();
            }

        }
        static public void StopPrivate(CancellationTokenSource cts)
        {
            if (cts != null)
            {
                cts.Cancel();
                client_private?.Close();
            }

        }
    }
}
