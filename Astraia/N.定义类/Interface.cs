// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-08-14 22:08:15
// # Recently: 2026-09-06 15:30:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

namespace Astraia;

public interface ITween;

public interface IMessage;

public interface IDontDestroy;

public interface ISavable
{
    void Savable();
}

public interface IDequeue
{
    void Dequeue();
}

public interface IEnqueue
{
    void Enqueue();
}

public interface IStartClient
{
    void OnStartClient();
}

public interface IStopClient
{
    void OnStopClient();
}

public interface IStartServer
{
    void OnStartServer();
}

public interface IStopServer
{
    void OnStopServer();
}

public interface IStartAuthority
{
    void OnStartAuthority();
}

public interface IStopAuthority
{
    void OnStopAuthority();
}