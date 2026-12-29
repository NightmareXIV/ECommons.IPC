using ECommons.EzIpcManager;
using System;
using System.Collections.Generic;
using static ECommons.IPC.Subscribers.AutoRetainer.AutoRetainerIPC.Delegates;

namespace ECommons.IPC.Subscribers.AutoRetainer;

public sealed class AutoRetainerIPC : IPCBase
{
    public AutoRetainerIPC()
    {
    }

    public AutoRetainerIPC(SafeWrapper wrapper) : base(wrapper)
    {
    }

    public static class Delegates
    {
        public delegate bool? AreAnyEnabledVesselsNotDeployed(ulong contentId);
        public delegate bool? AreAnyEnabledVesselsReady(ulong contentId);
        public delegate bool WithdrawItems((uint ItemId, int Amount)[] items, EntrustMode mode = EntrustMode.Absolute);
    }

    public override string InternalName { get; } = "AutoRetainer";

    [EzIPC("GC.StartVentureDelivery")] public Func<bool, string> StartVentureDelivery { get; private set; }
    [EzIPC("GC.GetVentureDeliveryStatus")] public Func<string> GetVentureDeliveryStatus { get; private set; }
    [EzIPC("GC.CancelVentureDelivery")] public Action CancelVentureDelivery { get; private set; }
    [EzIPC("GC.IsFinalVenturePurchase")] public Func<ulong, bool> IsFinalVenturePurchase { get; private set; }
    [EzIPC("GC.StartVenturePurchase")] public Func<string> StartVenturePurchase { get; private set; }
    [EzIPC("PluginState.StartWatersideExplorations")] public Func<ulong, ulong[], string> StartWatersideExplorations { get; private set; }
    [EzIPC("PluginState.GetWatersideExplorationStatus")] public Func<ulong, string> GetWatersideExplorationStatus { get; private set; }
    [EzIPC("PluginState.CancelWatersideExplorations")] public Action<ulong> CancelWatersideExplorations { get; private set; }
    [EzIPC("AutoRetainer.GC.EnqueueInitiation", false)] public Action EnqueueInitiation { get; private set; }
    [EzIPC("PluginState.AbortAllTasks")] public Action AbortAllTasks { get; private set; }
    [EzIPC("PluginState.DisableAllFunctions")] public Action DisableAllFunctions { get; private set; }
    [EzIPC("PluginState.EnableMultiMode")] public Action EnableMultiMode { get; private set; }
    [EzIPC("PluginState.IsBusy")] public Func<bool> IsBusy { get; private set; }
    [EzIPC("PluginState.GetInventoryFreeSlotCount")] public Func<int> GetInventoryFreeSlotCount { get; private set; }
    [EzIPC("PluginState.WithdrawItems")] public WithdrawItems WithdrawItems { get; private set; }
    [EzIPC("PluginState.EnqueueHET")] public Action<bool, bool> EnqueueHET { get; private set; }
    [EzIPC("PluginState.IsItemProtected")] public Func<uint, bool> IsItemProtected { get; private set; }
    [EzIPC("PluginState.GetMultiModeStatus")] public Func<bool> GetMultiModeStatus { get; private set; }
    [EzIPC("PluginState.GetClosestRetainerVentureSecondsRemaining")] public Func<ulong, long?> GetClosestRetainerVentureSecondsRemaining { get; private set; }
    [EzIPC("PluginState.AreAnyRetainersAvailableForCurrentChara")] public Func<bool> AreAnyRetainersAvailableForCurrentChara { get; private set; }
    [EzIPC("PluginState.AreAnyEnabledVesselsNotDeployed")] public AreAnyEnabledVesselsNotDeployed AreAnyEnabledVesselsNotDeployed { get; private set; }
    [EzIPC("PluginState.AreAnyEnabledVesselsReady")] public AreAnyEnabledVesselsReady AreAnyEnabledVesselsReady { get; private set; }
    /// <summary>
    /// When argument is set to null, user's choice from AR is used
    /// </summary>
    [EzIPC("PluginState.EnableSingleMultiMode")] public Action<MultiModeType?> EnableSingleMultiMode { get; private set; }
}
