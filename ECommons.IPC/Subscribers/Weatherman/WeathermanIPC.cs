using ECommons.EzIpcManager;
using Lumina.Excel.Sheets;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommons.IPC.Subscribers.Weatherman;

public class WeathermanIPC : IPCBase
{
    public override string InternalName { get; } = "Weatherman";

    [EzIPC("IsPluginEnabled")]
    public Func<bool> IsPluginEnabled;

    [EzIPC("IsTimeCustom")]
    public Func<bool> IsTimeCustom;

    [EzIPC("IsWeatherCustom")]
    public Func<bool> IsWeatherCustom;

    [EzIPC("SetTime")]
    public Func<uint, bool> SetTime;

    [EzIPC("SetWeather")]
    public Func<byte, bool> SetWeather;

    [EzIPC("DataGetZoneToWeatherIndexMap")]
    public Func<uint[][]> DataGetZoneToWeatherIndexMap;

    [EzIPC("DataGetZones")]
    public Func<Dictionary<ushort, TerritoryType>> DataGetZones;

    [EzIPC("DataGetWeatherList")]
    public Func<Dictionary<ushort, (List<byte> WeatherList, string EnvbFile)>> DataGetWeatherList;

    [EzIPC("DataGetWeatherAllowedZones")]
    public Func<HashSet<ushort>> DataGetWeatherAllowedZones;

    [EzIPC("DataGetTimeAllowedZones")]
    public Func<HashSet<ushort>> DataGetTimeAllowedZones;

    [EzIPC("DataGetWeathers")]
    public Func<Dictionary<byte, string>> DataGetWeathers;

    [EzIPC("DataGetZoneSettings")]
    public Func<Dictionary<ushort, ZoneSettings>> DataGetZoneSettings;
}
