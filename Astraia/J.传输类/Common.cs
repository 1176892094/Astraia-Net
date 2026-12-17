// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-08-21 13:08:03
// # Recently: 2026-09-06 15:30:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

namespace Astraia;

internal unsafe delegate void SendDelegate(byte* bytes, int count);

internal sealed class KcpServerEvent
{
    public Action<int> onConnect;
    public Action<int> onDisconnect;
    public Action<int, Error, string> onError;
    public Action<int, ArraySegment<byte>> onSend;
    public Action<int, ArraySegment<byte>, int> onReceive;
}

internal sealed class KcpClientEvent
{
    public Action<int> onConnect;
    public Action<int> onDisconnect;
    public Action<Error, string> onError;
    public Action<ArraySegment<byte>> onSend;
    public Action<ArraySegment<byte>, int> onReceive;
}

public static class Pass
{
    public const byte KCP = 1 << 0;
    public const byte UDP = 1 << 1;
    public const byte ANY = 1 << 2;
}

internal static class Const
{
    public const int MTU_DEF = 1200;
    public const int SED_WIN = 1024 * 4;
    public const int REV_WIN = 1024 * 4;

    public const int FAST_SEND = 2;
    public const int DEAD_LINK = 40;
    public const int STEP_TIME = 10;
    public const int PING_TIME = 1000;
    public const int WAIT_TIME = 10000;
    public const int HEAD_SIZE = sizeof(byte) + sizeof(int);

    public const int MAX_FRG = byte.MaxValue - 1;
    public const int UDP_LEN = MTU_DEF - HEAD_SIZE;
    public const int MAX_LEN = MTU_DEF - HEAD_SIZE - (int)Kcp.IKCP_OVERHEAD;
    public const int KCP_LEN = MAX_LEN * MAX_FRG - sizeof(byte);
}

internal static class Common
{
    public static void Encode(byte[] p, int offset, int value)
    {
        p[0 + offset] = (byte)(value >> 00);
        p[1 + offset] = (byte)(value >> 08);
        p[2 + offset] = (byte)(value >> 16);
        p[3 + offset] = (byte)(value >> 24);
    }

    public static int Decode(byte[] p, int offset)
    {
        var result = 0;
        result |= p[0 + offset];
        result |= p[1 + offset] << 08;
        result |= p[2 + offset] << 16;
        result |= p[3 + offset] << 24;
        return result;
    }

    public static void Blocked(this Socket socket, int buffer = 1024 * 1024 * 7)
    {
        socket.Blocking = false;
        var sendBuffer = socket.SendBufferSize;
        var dataBuffer = socket.ReceiveBufferSize;
        try
        {
            socket.SendBufferSize = buffer;
            socket.ReceiveBufferSize = buffer;
        }
        catch (SocketException)
        {
            Log.Info($"发送缓冲: {buffer} => {sendBuffer} : {sendBuffer / buffer:F}");
            Log.Info($"接收缓冲: {buffer} => {dataBuffer} : {dataBuffer / buffer:F}");
        }
    }
}

internal enum Error : byte
{
    解析失败 = 1,
    连接超时 = 2,
    网络拥塞 = 3,
    无效接收 = 4,
    无效发送 = 5,
    连接关闭 = 6,
    未知异常 = 7
}

internal enum Opcode : byte
{
    握手 = 1,
    心跳 = 2,
    数据 = 3,
    断连 = 4
}

internal enum Message : byte
{
    身份验证成功 = 1,
    请求进入大厅 = 2,
    进入大厅成功 = 3,
    请求创建房间 = 4,
    创建房间成功 = 5,
    请求加入房间 = 6,
    加入房间成功 = 7,
    请求离开房间 = 8,
    离开房间成功 = 9,
    请求移除玩家 = 10,
    断开玩家连接 = 11,
    更新房间数据 = 12,
    同步网络数据 = 13
}

public record struct KcpRoom
{
    public int Host;
    public int Count;
    public int Index;
    public Room Type;
    public string Id;
    public string Name;
    public string Data;
    public List<int> Members;

    internal static void Write(MemoryWriter writer, List<KcpRoom> value)
    {
        writer.WriteInt32(value.Count);
        foreach (var i in value)
        {
            writer.WriteInt32(i.Host);
            writer.WriteInt32(i.Count);
            writer.WriteInt32(i.Index);
            writer.WriteByte((byte)i.Type);
            writer.WriteString(i.Id);
            writer.WriteString(i.Name);
            writer.WriteString(i.Data);
            writer.WriteInt32(i.Members.Count);
            foreach (var m in i.Members)
            {
                writer.WriteInt32(m);
            }
        }
    }

    internal static List<KcpRoom> Read(MemoryReader reader)
    {
        var count = reader.ReadInt32();
        var result = new List<KcpRoom>(count);
        for (var i = 0; i < count; i++)
        {
            var item = new KcpRoom();
            item.Host = reader.ReadInt32();
            item.Count = reader.ReadInt32();
            item.Index = reader.ReadInt32();
            item.Type = (Room)reader.ReadByte();
            item.Id = reader.ReadString();
            item.Name = reader.ReadString();
            item.Data = reader.ReadString();

            var members = reader.ReadInt32();
            item.Members = new List<int>(members);
            for (var j = 0; j < members; j++)
            {
                item.Members.Add(reader.ReadInt32());
            }

            result.Add(item);
        }

        return result;
    }

    public override string ToString()
    {
        var builder = new StringBuilder(256);

        builder.AppendLine("<KcpRoom>");
        builder.Append("  <Host>").Append(Host).AppendLine("</Host>");
        builder.Append("  <Count>").Append(Count).AppendLine("</Count>");
        builder.Append("  <Index>").Append(Index).AppendLine("</Index>");
        builder.Append("  <Type>").Append(Type).AppendLine("</Type>");
        builder.Append("  <Id>").Append(Id).AppendLine("</Id>");
        builder.Append("  <Name>").Append(Name).AppendLine("</Name>");
        builder.Append("  <Data>").Append(Data).AppendLine("</Data>");
        builder.AppendLine("  <Members>");
        foreach (var member in Members)
        {
            builder.Append("    <Member>").Append(member).AppendLine("</Member>");
        }

        builder.AppendLine("  </Members>");
        builder.AppendLine("</KcpRoom>");
        return builder.ToString();
    }

    public enum Room : byte
    {
        公开,
        私有,
        锁定
    }
}