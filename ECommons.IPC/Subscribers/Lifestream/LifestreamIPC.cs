using ECommons.EzIpcManager;
using System;
using System.Collections.Generic;
using System.Numerics;
using static ECommons.IPC.Subscribers.Lifestream.LifestreamIPC.Delegates;
using AddressBookEntryTuple = (string Name, int World, int City, int Ward, int PropertyType, int Plot, int Apartment, bool ApartmentSubdivision, bool AliasEnabled, string Alias);

namespace ECommons.IPC.Subscribers.Lifestream;

public sealed partial class LifestreamIPC : IPCBase
{
    public LifestreamIPC()
    {
    }

    public LifestreamIPC(SafeWrapper wrapper) : base(wrapper)
    {
    }

    public override string InternalName { get; } = "Lifestream";

    public static class Delegates
    {
        public delegate bool Teleport(uint aetheryteId, byte subAetheryteId);
        public delegate void EnqueuePropertyShortcut(PropertyType propertyType, HouseEnterMode? houseEnterMode);
        public delegate void MoveToWorkshop();
        public delegate void TPAndChangeWorld(string world, bool isDcTransfer, string secondaryTeleport, bool noSecondaryTeleport, WorldChangeAetheryte? worldChangeGateway, bool? doNotifyAfterTravel, bool? returnToGatewayAfterTravel);
        public delegate void MoveEx(List<Vector3> path, bool? ignoreDeltaY, float? destTolerance, float? tolerance);
        public delegate void EnqueueCustomAliasFromString(string aliasString, bool force, int? inclusiveStart, int? inclusiveEnd);
    }

    [EzIPC("EnqueueCustomAliasFromString")]
    private EnqueueCustomAliasFromString EnqueueCustomAliasFromStringInternal { get; set; }
    public void EnqueueCustomAliasFromString(string aliasString, bool force = false, int? inclusiveStart = null, int? inclusiveEnd = null)
    {
        EnqueueCustomAliasFromStringInternal(aliasString, force, inclusiveStart, inclusiveEnd);
    }

    [EzIPC("GoToHousingAddress")]
    public Action<AddressBookEntryTuple> GoToHousingAddress { get; private set; }

    [EzIPC("CanChangeInstance")]
    public Func<bool> CanChangeInstance { get; private set; }

    [EzIPC("GetNumberOfInstances")]
    public Func<int> GetNumberOfInstances { get; private set; }

    [EzIPC("ChangeInstance")]
    public Action<int> ChangeInstance { get; private set; }

    [EzIPC("GetCurrentInstance")]
    public Func<int> GetCurrentInstance { get; private set; }

    [EzIPC("Teleport")]
    public Teleport Teleport { get; private set; }

    [EzIPC("TeleportToHome")]
    public Func<bool> TeleportToHome { get; private set; }

    [EzIPC("TeleportToFC")]
    public Func<bool> TeleportToFC { get; private set; }

    [EzIPC("TeleportToApartment")]
    public Func<bool> TeleportToApartment { get; private set; }

    [EzIPC("IsBusy")]
    public Func<bool> IsBusy { get; private set; }

    [EzIPC("GetCharacters")]
    public Func<List<(int Account, ulong ContentId, string Name, uint HomeWorld)>> GetCharacters { get; private set; }

    [EzIPC("ScanCharacters")]
    public Func<int, bool, bool> ScanCharacters { get; private set; }

    [EzIPC("CanAutoLogin")]
    public Func<bool> CanAutoLogin { get; private set; }

    /// <summary>
    /// city aetheryte id
    /// </summary>
    [EzIPC("GetResidentialTerritory")]
    public Func<int, uint> GetResidentialTerritory { get; private set; }

    /// <summary>
    /// territory, plot
    /// </summary>
    [EzIPC("GetPlotEntrance")]
    public Func<uint, int, Vector3?> GetPlotEntrance { get; private set; }

    /// <summary>
    /// type(home=1, fc=2, apartment=3), mode(enter house=2)
    /// </summary>
    [EzIPC("EnqueuePropertyShortcut")]
    public EnqueuePropertyShortcut EnqueuePropertyShortcut { get; private set; }

    [EzIPC("GetCurrentPlotInfo")]
    public Func<(int Kind, int Ward, int Plot)?> GetCurrentPlotInfo { get; private set; }

    [EzIPC("EnqueueInnShortcut")]
    public Action<int?> EnqueueInnShortcut { get; private set; }

    [EzIPC("HasApartment")]
    public Func<bool?> HasApartment { get; private set; }

    [EzIPC("EnterApartment")]
    public Action<bool> EnterApartment { get; private set; }

    [EzIPC("HasPrivateHouse")]
    public Func<bool?> HasPrivateHouse { get; private set; }

    [EzIPC("HasFreeCompanyHouse")]
    public Func<bool?> HasFreeCompanyHouse { get; private set; }

    [EzIPC("AethernetTeleport")]
    public Func<string, bool> AethernetTeleport { get; private set; }

    [EzIPC("Move")]
    public Action<List<Vector3>> Move { get; private set; }

    [EzIPC("MoveEx")]
    public MoveEx MoveEx { get; private set; }

    [EzIPC("CanVisitSameDC")]
    public Func<string, bool> CanVisitSameDC { get; private set; }

    [EzIPC("CanVisitCrossDC")]
    public Func<string, bool> CanVisitCrossDC { get; private set; }

    /// <summary>
    /// (string w, bool isDcTransfer, string secondaryTeleport, bool noSecondaryTeleport, int? gateway, bool? doNotify, bool? returnToGateway)
    /// </summary>
    [EzIPC("TPAndChangeWorld")]
    public Action<string, bool, string, bool, WorldChangeAetheryte?, bool?, bool?> TPAndChangeWorld { get; private set; }


    [EzIPC("EnqueueLocalInnShortcut")]
    public Action<int?> EnqueueLocalInnShortcut { get; private set; }

    [EzIPC("GetHousePathData")]
    public Func<ulong, (HousePathData Private, HousePathData FC)> GetHousePathData { get; private set; }

    [EzIPC("GetSharedHousePathData")]
    public Func<HousePathData> GetSharedHousePathData { get; private set; }

    [EzIPC("HasSharedEstate")]
    public Func<bool?> HasSharedEstate { get; private set; }

    [EzIPC("CanMoveToWorkshop")]
    public Func<bool> CanMoveToWorkshop { get; private set; }

    [EzIPC("MoveToWorkshop")]
    public MoveToWorkshop MoveToWorkshop { get; private set; }

    [EzIPC("ExecuteCommand")]
    public Action<string> ExecuteCommand { get; private set; }

    [EzIPC("GetAddressBookEntries")]
    public Func<List<AddressBookEntryTuple>> GetAddressBookEntries { get; private set; }

    [EzIPC("GetAddressBookEntriesWithFolders")]
    public Func<Dictionary<string, List<AddressBookEntryTuple>>> GetAddressBookEntriesWithFolders { get; private set; }

    public bool ChangeWorld(string world, WorldChangeAetheryte? gateway = WorldChangeAetheryte.Uldah)
    {
        if(IsBusy()) return false;
        if(CanVisitCrossDC(world))
        {
            TPAndChangeWorld(world, true, null, true, gateway, false, false);
            return true;
        }
        else if(CanVisitSameDC(world))
        {
            TPAndChangeWorld(world, false, null, true, gateway, false, false);
            return true;
        }
        return false;
    }

    [EzIPC("ChangeCharacter")]
    public Func<string, string, ErrorCode> ChangeCharacter { get; private set; }

    [EzIPC("ChangeCharacterAndTravel")]
    public Func<string, string, string, ErrorCode> ChangeCharacterAndTravel { get; private set; }

    [EzIPC("Logout")]
    public Func<ErrorCode> Logout { get; private set; }

    [EzIPC("Abort")]
    public Action Abort { get; private set; }

    [EzIPC("FindCustomAliasByCommand")]
    public Func<string, CustomAlias> FindCustomAliasByCommand;
}
