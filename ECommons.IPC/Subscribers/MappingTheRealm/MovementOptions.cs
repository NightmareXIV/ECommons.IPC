using System.Reflection;

namespace ECommons.IPC.Subscribers.MappingTheRealm;

public class MovementOptions
{
    [Obfuscation] public bool? ReplaceOwnRoute;
    [Obfuscation] public bool? QueueIfBusy;
    [Obfuscation] public bool? EnterHouse;
    [Obfuscation] public bool? StayInZone;
    [Obfuscation] public string? Profile;
    [Obfuscation] public bool? PreferCheapest;
    [Obfuscation] public bool? PreferFastest;
    [Obfuscation] public int? MinimumPaidTravelSavingsSeconds;
    [Obfuscation] public bool? UseMount;
    [Obfuscation] public bool? UseMountRoulette;
    [Obfuscation] public uint? MountId;
    [Obfuscation] public bool? LandAndDismount;
    [Obfuscation] public bool? UseFlight;
    [Obfuscation] public bool? UseSprint;
    [Obfuscation] public uint? MinMountDistance;
    [Obfuscation] public uint? MinRunDistance;
    [Obfuscation] public bool? UseAetherytes;
    [Obfuscation] public bool? UseAethernet;
    [Obfuscation] public bool? UseWarps;
    [Obfuscation] public bool? UseChocoboPorter;
    [Obfuscation] public bool? UseConnectionCheck;
    [Obfuscation] public int? MinimumGilReserve;
    [Obfuscation] public uint[]? ExcludedAetheryteIds;
}
