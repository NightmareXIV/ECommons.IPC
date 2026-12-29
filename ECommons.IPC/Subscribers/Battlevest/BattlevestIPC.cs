using ECommons.EzIpcManager;
using System;

namespace ECommons.IPC.Subscribers.Battlevest;

public class BattlevestIPC : IPCBase
{
    public BattlevestIPC()
    {
    }

    public BattlevestIPC(SafeWrapper wrapper) : base(wrapper)
    {
    }

    public override string InternalName { get; } = "Battlevest";

    [EzIPC("IsEnabled")] public Func<bool> IsEnabled { get; private set; }
    [EzIPC("BeginPlanFromString")] public Action<string> BeginPlanFromString { get; private set; }
    [EzIPC("FinishBatch")] public Action FinishBatch { get; private set; }
    [EzIPC("Stop")] public Action Stop { get; private set; }
}
