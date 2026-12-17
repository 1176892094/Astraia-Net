// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-06 15:09:24
// # Recently: 2026-09-06 15:30:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

namespace Astraia;

[Serializable]
internal sealed class NetworkAuthority : Transport
{
    public static Transport Instance;

    private readonly Dictionary<int, int> clients = new Dictionary<int, int>();
    private readonly Dictionary<int, int> players = new Dictionary<int, int>();

    internal State state = State.Failure;
    internal int serverId;
    internal int objectId;
    internal int maxPlayer;
    internal bool isClient;
    internal bool isServer;
    internal bool isRemote;
    internal string roomName;
    internal string roomData;
    internal string roomGuid;
    internal KcpRoom.Room roomMode;

    public bool isRunner => isServer || isClient;
    public bool isActive => state == State.Success;
    public bool isSaloon => state != State.Failure;

    public override void Start(bool isRemote)
    {
        this.isRemote = true;
        Instance.client.onConnect -= Connect;
        Instance.client.onDisconnect -= Stop;
        Instance.client.onReceive -= Receive;
        Instance.client.onConnect += Connect;
        Instance.client.onDisconnect += Stop;
        Instance.client.onReceive += Receive;
        Instance.port = port;
        Instance.address = address;
        Instance.StartClient();
    }

    internal async void Update()
    {
        var readData = await Host.Http.GetByteArrayAsync("http://{0}:{1}/api/compressed/servers".Format(address, port));
        using var reader = MemoryReader.Pop(readData);
        var readList = KcpRoom.Read(reader);
        EventManager.Invoke(new LobbyUpdate(readList));
        Log.Info(string.Join('\n', readList));
    }

    internal void Submit()
    {
        using var writer = MemoryWriter.Pop();
        writer.WriteByte((byte)Message.更新房间数据);
        writer.WriteString(roomName);
        writer.WriteString(roomData);
        writer.WriteInt32(maxPlayer);
        writer.WriteInt32((byte)roomMode);
        Instance.SendToServer(writer);
    }

    private void Connect(int serverId)
    {
        state = State.Running;
        this.serverId = serverId;
    }

    internal void Stop(int serverId = 0)
    {
        if (isSaloon)
        {
            objectId = 0;
            clients.Clear();
            players.Clear();
            isServer = false;
            isClient = false;
            state = State.Failure;
            Instance.Disconnect();
            EventManager.Invoke(new LobbyDisconnect());
        }

        isRemote = false;
    }

    private void Receive(ArraySegment<byte> segment, int pass)
    {
        try
        {
            using var reader = MemoryReader.Pop(segment);
            var opcode = (Message)reader.ReadByte();
            if (opcode == Message.身份验证成功)
            {
                using var writer = MemoryWriter.Pop();
                writer.WriteByte((byte)Message.请求进入大厅);
                writer.WriteString(roomGuid);
                Instance.SendToServer(writer);
            }
            else if (opcode == Message.进入大厅成功)
            {
                state = State.Success;
                Update();
            }
            else if (opcode == Message.创建房间成功)
            {
                var index = reader.ReadInt32();
                Instance.address = reader.ReadString();
                EventManager.Invoke(new LobbyCreate(index, Instance.address));
            }
            else if (opcode == Message.加入房间成功)
            {
                if (isServer)
                {
                    objectId++;
                    var clientId = reader.ReadInt32();
                    clients.Add(clientId, objectId);
                    players.Add(objectId, clientId);
                    server.onConnect(objectId);
                }

                if (isClient)
                {
                    client.onConnect(serverId);
                }
            }
            else if (opcode == Message.离开房间成功)
            {
                if (isClient)
                {
                    isClient = false;
                    client.onDisconnect(serverId);
                }
            }
            else if (opcode == Message.同步网络数据)
            {
                var message = reader.ReadArraySegment();
                if (isServer)
                {
                    var clientId = reader.ReadInt32();
                    if (clients.TryGetValue(clientId, out var playerId))
                    {
                        server.onReceive(playerId, message, pass);
                    }
                }

                if (isClient)
                {
                    client.onReceive(message, pass);
                }
            }
            else if (opcode == Message.断开玩家连接)
            {
                if (isServer)
                {
                    var clientId = reader.ReadInt32();
                    if (clients.TryGetValue(clientId, out var playerId))
                    {
                        server.onDisconnect(playerId);
                        clients.Remove(clientId);
                        players.Remove(playerId);
                    }
                }
            }
        }
        catch (Exception e)
        {
            Log.Warn(e.Message);
        }
    }

    public override void SendToClient(int clientId, ArraySegment<byte> segment, int pass = Pass.KCP)
    {
        if (players.TryGetValue(clientId, out var playerId))
        {
            using var writer = MemoryWriter.Pop();
            writer.WriteByte((byte)Message.同步网络数据);
            writer.WriteInt32(playerId);
            writer.WriteArraySegment(segment);
            Instance.SendToServer(writer);
        }
    }

    public override void SendToServer(ArraySegment<byte> segment, int pass = Pass.KCP)
    {
        using var writer = MemoryWriter.Pop();
        writer.WriteByte((byte)Message.同步网络数据);
        writer.WriteInt32(0);
        writer.WriteArraySegment(segment);
        Instance.SendToServer(writer);
    }

    public override void StartServer()
    {
        isServer = true;
        using var writer = MemoryWriter.Pop();
        writer.WriteByte((byte)Message.请求创建房间);
        writer.WriteString(roomName);
        writer.WriteString(roomData);
        writer.WriteInt32(maxPlayer);
        writer.WriteInt32((byte)roomMode);
        Instance.SendToServer(writer);
    }

    public override void StopServer()
    {
        if (isServer)
        {
            isServer = false;
            using var writer = MemoryWriter.Pop();
            writer.WriteByte((byte)Message.请求离开房间);
            Instance.SendToServer(writer);
        }
    }

    public override void Disconnect(int clientId)
    {
        if (players.TryGetValue(clientId, out var playerId))
        {
            using var writer = MemoryWriter.Pop();
            writer.WriteByte((byte)Message.请求移除玩家);
            writer.WriteInt32(playerId);
            Instance.SendToServer(writer);
        }
    }

    public override void StartClient()
    {
        isClient = true;
        using var writer = MemoryWriter.Pop();
        writer.WriteByte((byte)Message.请求加入房间);
        writer.WriteString(Instance.address);
        Instance.SendToServer(writer);
    }

    public override void Disconnect()
    {
        if (isSaloon)
        {
            isClient = false;
            using var writer = MemoryWriter.Pop();
            writer.WriteByte((byte)Message.请求离开房间);
            Instance.SendToServer(writer);
        }
    }

    public override void ClientEarlyUpdate()
    {
        Instance.ClientEarlyUpdate();
    }

    public override void ClientAfterUpdate()
    {
        Instance.ClientAfterUpdate();
    }

    public override void ServerEarlyUpdate() { }

    public override void ServerAfterUpdate() { }
}