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
    internal int version;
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
        this.isRemote = isRemote;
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
        var segment = await Host.Http.GetByteArrayAsync("http://{0}:{1}/api/compressed/servers".Format(address, port));
        using var reader = MemoryReader.Pop(segment);
        EventManager.Invoke(new LobbyUpdate(1, KcpRoom.Read(reader)));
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
    }

    internal void Stop(int serverId)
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

    private void Receive(int serverId, ArraySegment<byte> segment, int pass)
    {
        try
        {
            using var reader = MemoryReader.Pop(segment);
            switch ((Message)reader.ReadByte())
            {
                case Message.身份验证成功:
                    using (var writer = MemoryWriter.Pop())
                    {
                        writer.WriteByte((byte)Message.请求进入大厅);
                        writer.WriteInt32(version);
                        writer.WriteString(roomGuid);
                        Instance.SendToServer(writer);
                    }

                    break;
                case Message.进入大厅成功:
                    state = State.Success;
                    Update();
                    break;
                case Message.进入大厅失败:
                    client.Disconnect(serverId);
                    EventManager.Invoke(new LobbyUpdate(0, Array.Empty<KcpRoom>()));
                    break;
                case Message.创建房间成功:
                    var index = reader.ReadInt32();
                    Instance.address = reader.ReadString();
                    EventManager.Invoke(new LobbyCreate(index, Instance.address));
                    break;
                case Message.加入房间成功:
                    if (isServer)
                    {
                        objectId++;
                        var clientId = reader.ReadInt32();
                        clients.Add(clientId, objectId);
                        players.Add(objectId, clientId);
                        server.Connect(objectId);
                    }

                    if (isClient)
                    {
                        client.Connect(serverId);
                    }

                    break;
                case Message.离开房间成功:
                    if (isClient)
                    {
                        isClient = false;
                        client.Disconnect(serverId);
                    }

                    break;
                case Message.同步网络数据:
                    var message = reader.ReadArraySegment();
                    if (isServer)
                    {
                        var clientId = reader.ReadInt32();
                        if (clients.TryGetValue(clientId, out var playerId))
                        {
                            server.Receive(playerId, message, pass);
                        }
                    }

                    if (isClient)
                    {
                        client.Receive(serverId, message, pass);
                    }

                    break;
                case Message.断开玩家连接:
                    if (isServer)
                    {
                        var clientId = reader.ReadInt32();
                        if (clients.TryGetValue(clientId, out var playerId))
                        {
                            server.Disconnect(playerId);
                            clients.Remove(clientId);
                            players.Remove(playerId);
                        }
                    }

                    break;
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