using System;
using System.Collections.Generic;
using ECommons.EzIpcManager;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;

namespace ECommons.IPC.Subscribers.GlamourLog;

public sealed class GlamourLogIPC : IPCBase
{
    public GlamourLogIPC()
    {
    }

    public GlamourLogIPC(SafeWrapper wrapper) : base(wrapper)
    {
    }

    public override string InternalName { get; } = "GlamourLog";

    [EzIPC("GetArmoireItemIds")] public Func<List<uint>> GetArmoireItemIds { get; private set; }
    [EzIPC("GetDresserItemIds")] public Func<List<uint>> GetDresserItemIds { get; private set; }
    [EzIPC("GetItemsFromContent")] public Func<uint, List<uint>> GetItemsFromContent { get; private set; }
    [EzIPC("IsItemInArmoire")] public Func<uint, bool> IsItemInArmoire { get; private set; }
    [EzIPC("IsItemInDresser")] public Func<uint, bool> IsItemInDresser { get; private set; }
    [EzIPC("IsItemOwned")] public Func<uint, bool> IsItemOwned { get; private set; }
    [EzIPC("IsSetComplete")] public Func<uint, bool> IsSetComplete { get; private set; }
    [EzIPC("IsContentComplete")] public Func<uint, bool> IsContentComplete { get; private set; }
    [EzIPC("EntrustAll")] public Func<bool> EntrustAll { get; private set; }
    [EzIPC("IsBusy")] public Func<bool> IsBusy { get; private set; }
    [EzIPC("ReadyToStore")] public Func<bool> ReadyToStore { get; private set; }
    [EzIPC("IsItemStorable")] public Func<uint, bool> IsItemStorable { get; private set; }
    [EzIPC("HasAnythingToStore")] public Func<StoreTargets> HasAnythingToStore { get; private set; }
}
