// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-08-14 20:08:53
// # Recently: 2026-09-06 15:30:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System.Net;
using System.Reflection;
using System.Text.Json;

namespace Astraia;

internal static class Program
{
    private static readonly Dictionary<string, KcpRoom> rooms = new Dictionary<string, KcpRoom>();
    private static readonly Dictionary<int, KcpRoom> clients = new Dictionary<int, KcpRoom>();
    private static readonly HashSet<int> connections = new HashSet<int>();
    private static readonly Queue<int> indices = new Queue<int>();

    private static Transport connection;
    private static Setting setting;
    private static int counter;

    public static void Main(string[] args)
    {
        StartAsync(args).GetAwaiter().GetResult();
    }

    private static async Task StartAsync(string[] args)
    {
        Log.Setup(Info, Warn, Error);
        try
        {
            connection = new NetworkTransport();
            connection.Start(true);
            Log.Info("运行服务器...");

            if (!File.Exists("setting.json"))
            {
                var saveText = JsonSerializer.Serialize(new Setting());
                await File.WriteAllTextAsync("setting.json", saveText);
            }

            var readText = await File.ReadAllTextAsync("setting.json");
            setting = JsonSerializer.Deserialize<Setting>(readText);

            Log.Info("服务器密钥：" + setting.ServerId);

            Assembly.LoadFile(Path.GetFullPath("Astraia.dll"));
            Log.Info("加载程序集...");

            var port = setting.ServerPort;
            if (args.Length > 0 && ushort.TryParse(args[0], out var result))
            {
                port = result;
            }

            connection.port = port;
            connection.server.onConnect += Connect;
            connection.server.onReceive += Receive;
            connection.server.onDisconnect += Disconnect;
            connection.StartServer();
            Log.Info("传输初始化...");

            Host.Start($"http://*:{port}/", HttpThread);
            Log.Info("开始进行传输...");
        }
        catch (Exception e)
        {
            Log.Error(e.ToString());
            Console.ReadKey();
            Environment.Exit(0);
            return;
        }

        while (true)
        {
            try
            {
                connection.ServerEarlyUpdate();
                connection.ServerAfterUpdate();
                await Task.Delay(10);
            }
            catch (Exception e)
            {
                Log.Warn(e.ToString());
            }
        }
    }

    private static void Info(string message)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"[{DateTime.Now:MM-dd HH:mm:ss}] {message}");
    }

    private static void Warn(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[{DateTime.Now:MM-dd HH:mm:ss}] {message}");
    }

    private static void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[{DateTime.Now:MM-dd HH:mm:ss}] {message}");
    }

    private static async Task HttpThread(HttpListenerRequest request, HttpListenerResponse response)
    {
        if (request.HttpMethod == "GET" && request.Url!.AbsolutePath == "/api/compressed/servers")
        {
            var writer = MemoryWriter.Pop();
            KcpRoom.Write(writer, Rooms);
            try
            {
                response.StatusCode = (int)HttpStatusCode.OK;
                response.ContentType = "application/octet-stream";
                response.ContentLength64 = writer.position;
                await response.OutputStream.WriteAsync(writer.buffer, 0, writer.position);
            }
            finally
            {
                MemoryWriter.Push(writer);
            }
        }
    }

    [Serializable]
    private class Setting
    {
        public int Version { get; set; } = 100;
        public string ServerId { get; set; } = Guid.NewGuid().ToString();
        public ushort ServerPort { get; set; } = 8080;
    }

    public static List<KcpRoom> Rooms => rooms.Values.ToList();

    public static void Connect(int clientId)
    {
        using var writer = MemoryWriter.Pop();
        if (connections.Add(clientId))
        {
            writer.WriteByte((byte)Message.身份验证成功);
        }
        else
        {
            writer.WriteByte((byte)Message.进入大厅失败);
        }

        connection.SendToClient(clientId, writer);
    }

    public static void Receive(int clientId, ArraySegment<byte> segment, int channel)
    {
        try
        {
            using var reader = MemoryReader.Pop(segment);
            using var writer = MemoryWriter.Pop();
            switch ((Message)reader.ReadByte())
            {
                case Message.请求进入大厅:
                    if (connections.Remove(clientId))
                    {
                        var version = reader.ReadInt32();
                        var serverId = reader.ReadString();
                        if (serverId == setting.ServerId && version == setting.Version)
                        {
                            writer.WriteByte((byte)Message.进入大厅成功);
                        }
                        else
                        {
                            writer.WriteByte((byte)Message.进入大厅失败);
                        }

                        connection.SendToClient(clientId, writer);
                    }

                    break;
                case Message.请求创建房间:
                    Disconnect(clientId);
                    string id;
                    do
                    {
                        id = Seed.Next(0xAAAAAA, 0xFFFFFF).ToString("X6");
                    } while (rooms.ContainsKey(id));

                    var room = new KcpRoom
                    {
                        Id = id,
                        Host = clientId,
                        Name = reader.ReadString(),
                        Data = reader.ReadString(),
                        Count = reader.ReadInt32(),
                        Type = (KcpRoom.Room)reader.ReadInt32(),
                        Index = indices.Count > 0 ? indices.Dequeue() : ++counter,
                        Members = new List<int>(),
                    };

                    rooms.Add(id, room);
                    clients.Add(clientId, room);
                    Log.Info($"客户端 {clientId} 创建房间。 房间名称: {room.Name} 房间数: {rooms.Count} 连接数: {clients.Count}");

                    writer.WriteByte((byte)Message.创建房间成功);
                    writer.WriteInt32(room.Index);
                    writer.WriteString(room.Id);
                    connection.SendToClient(clientId, writer);
                    break;
                case Message.请求加入房间:
                    Disconnect(clientId);
                    var roomId = reader.ReadString();
                    if (rooms.TryGetValue(roomId, out room) && room.Members.Count + 1 < room.Count)
                    {
                        room.Members.Add(clientId);
                        clients.Add(clientId, room);
                        Log.Info($"客户端 {clientId} 加入房间。 房间名称: {room.Name} 房间数: {rooms.Count} 连接数: {clients.Count}");

                        writer.WriteByte((byte)Message.加入房间成功);
                        writer.WriteInt32(clientId);
                        connection.SendToClient(clientId, writer);
                        connection.SendToClient(room.Host, writer);
                    }
                    else
                    {
                        writer.WriteByte((byte)Message.离开房间成功);
                        connection.SendToClient(clientId, writer);
                    }

                    break;
                case Message.更新房间数据:
                    if (clients.TryGetValue(clientId, out room))
                    {
                        room.Name = reader.ReadString();
                        room.Data = reader.ReadString();
                        room.Count = reader.ReadInt32();
                        room.Type = (KcpRoom.Room)reader.ReadInt32();
                        clients[clientId] = room;
                    }

                    break;
                case Message.请求离开房间:
                    Disconnect(clientId);
                    break;
                case Message.同步网络数据:
                    var otherId = reader.ReadInt32();
                    var message = reader.ReadArraySegment();
                    if (clients.TryGetValue(clientId, out room))
                    {
                        if (message.Count > Connection.GetLength(channel))
                        {
                            Log.Warn(message.Count);
                            Disconnect(clientId);
                            return;
                        }

                        if (room.Host == clientId)
                        {
                            if (room.Members.Contains(otherId))
                            {
                                writer.WriteByte((byte)Message.同步网络数据);
                                writer.WriteArraySegment(message);
                                connection.SendToClient(otherId, writer, channel);
                            }
                        }
                        else
                        {
                            writer.WriteByte((byte)Message.同步网络数据);
                            writer.WriteArraySegment(message);
                            writer.WriteInt32(clientId);
                            connection.SendToClient(room.Host, writer, channel);
                        }
                    }

                    break;
                case Message.请求移除玩家:
                    Disconnect(reader.ReadInt32());
                    break;
            }
        }
        catch (Exception e)
        {
            Log.Error(e.ToString());
            connection.Disconnect(clientId);
        }
    }

    public static void Disconnect(int clientId)
    {
        if (clients.TryGetValue(clientId, out var room))
        {
            if (room.Host == clientId) // 主机断开
            {
                using var writer = MemoryWriter.Pop();
                writer.WriteByte((byte)Message.离开房间成功);
                foreach (var member in room.Members)
                {
                    connection.SendToClient(member, writer);
                    clients.Remove(member);
                }

                room.Members.Clear();
                rooms.Remove(room.Id);
                clients.Remove(clientId);
                indices.Enqueue(room.Index);
                return;
            }

            if (room.Members.Remove(clientId))
            {
                using var writer = MemoryWriter.Pop();
                writer.WriteByte((byte)Message.断开玩家连接);
                writer.WriteInt32(clientId);
                connection.SendToClient(room.Host, writer);
                clients.Remove(clientId);
            }
        }
    }
}