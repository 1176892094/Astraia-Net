// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-08-14 20:08:13
// # Recently: 2026-09-06 15:30:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

namespace Astraia;

[Serializable]
public abstract class Async : IAwaiter, INotifyCompletion
{
    public static readonly Task<State> Success = Task.FromResult(State.Success);
    public static readonly Task<State> Failure = Task.FromResult(State.Failure);

    protected State state;
    protected object owner;
    protected Fixation waitTime;
    protected Fixation duration;

    private Action onWaitable;
    private Action onComplete;

    public bool IsCompleted => state != State.Running;
    protected abstract void Update(Fixation elapseTime);
    protected abstract void Release();

    public void Interrupt(State value = State.Failure)
    {
        state = value;
        var complete = onComplete;
        var waitable = onWaitable;
        onComplete = null;
        onWaitable = null;
        try
        {
            complete?.Invoke();
        }
        catch (Exception e)
        {
            Log.Info("打断异步方法：\n".Concat(e));
        }
        finally
        {
            Release();

            if (value == State.Success)
            {
                waitable?.Invoke();
            }
        }
    }

    public void OnComplete(Action complete)
    {
        onComplete += complete;
    }

    public Async GetAwaiter()
    {
        return this;
    }

    public State GetResult()
    {
        return state;
    }

    int IAwaiter.Id { get; set; }
    int IAwaiter.Index { get; set; }

    void IAwaiter.Update(Fixation elapseTime)
    {
        if (owner.GetHashCode() == 0)
        {
            Interrupt();
            return;
        }

        Update(elapseTime);
    }

    void IAwaiter.Reload(Fixation elapseTime)
    {
        waitTime = elapseTime + duration;
    }

    void INotifyCompletion.OnCompleted(Action waitable)
    {
        if (owner.GetHashCode() == 0)
        {
            Interrupt();
            return;
        }

        onWaitable = waitable;
    }

    public enum State
    {
        Running,
        Success,
        Failure
    }
}