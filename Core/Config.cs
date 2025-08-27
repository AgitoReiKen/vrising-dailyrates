using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using DailyRates.Utils;
using Il2CppSystem.Linq;
using Newtonsoft.Json.Linq;
using ProjectM;
using Stunlock.Core;
using Unity.Entities;

namespace DailyRates.Core;

public class DailyRateEventInfo
{
    public float DayRate = 1.0f;
    public float NightRate = 1.0f;
    public HashSet<int> Items = new();
}
public class Config
{
    public Dictionary<string, DailyRateEventInfo> EventInfos;
    public JObject? ActiveEventCommand;
    public Config(JObject json, PrefabCollectionSystem pcs)
    {
        var events = json["Events"].Cast<JObject>().Properties().ToArray();
        EventInfos = new();
        for (int i = 0; i < events.Count; ++i)
        {
            var e = events[i];
            DailyRateEventInfo eventInfo = new();
            string id = e.Name;

            if (!e.Value.Cast<JObject>().TryGetValue("Rate", out var rate))
            {
                Log.Error($"Event {id} doesn't have \"Rate\" in its configuration");
                continue;
            }

            if (rate.Type == JTokenType.Object)
            {
                if (!rate.Cast<JObject>().TryGetValue("Day", out var dayRate))
                {
                    Log.Error($"Event {id} doesn't have Day rate configured in \"Rate\" section");
                    continue;
                }

                if (!rate.Cast<JObject>().TryGetValue("Night", out var nightRate))
                {
                    Log.Error($"Event {id} doesn't have Night rate configured in \"Night\" section");
                    continue;
                }

               eventInfo.DayRate = rate.Cast<JObject>().Value<float>("Day");
               eventInfo.NightRate = rate.Cast<JObject>().Value<float>("Night");

            }
            else
            {
                Log.Error($"Event {id} \"Rate\" section type should be object, not {rate.Type.ToString()}");
                continue;
            }
            
            if (!e.Value.Cast<JObject>().TryGetValue("Items", out var items))
            {
                Log.Error($"Event {id} doesn't have \"Items\" in its configuration");
                continue;
            }


            if (items.Type == JTokenType.Array)
            {
                var itemsArray  =items.Cast<JArray>().Values<string>().ToArray();
                for (int x = 0; x < itemsArray.Count; ++x)
                {
                    var item = itemsArray[x];

                    if (!pcs.SpawnableNameToPrefabGuidDictionary.ContainsKey(item))
                    {
                        Log.Error($"SpawnableNameToPrefabGuidDictionary doesn't contain item with id {item}");
                        continue;
                    }

                    eventInfo.Items.Add(pcs.SpawnableNameToPrefabGuidDictionary[item]._Value);
                }
            }
            else
            {
                Log.Error($"Event {id} \"Items\" section type should be array of strings, not {rate.Type.ToString()}");
                continue;
            }
            
            EventInfos.Add(id, eventInfo);
        }

        var commands = json["Commands"].Cast<JObject>();
        if (commands.TryGetValue("ActiveEvent", out var activeEventCommand))
        {
            ActiveEventCommand = activeEventCommand.Cast<JObject>();
        }
    }
    
    public static Config Load()
    {
        var configPath = $"{Paths.ConfigPath}/{MyPluginInfo.PLUGIN_GUID}/config.json";
        string configText;
        try
        {
            configText = File.ReadAllText(configPath);
        }
        catch (Exception)
        {
            Log.Error($"Couldn't read config at {configPath}");
            throw;
        }

        JObject json;
        try
        {
            json = JObject.Parse(configText);
        }
        catch (Exception)
        {
            Log.Error("Couldn't parse config");
            throw;
        }
        var pcs = VCore.Server.GetExistingSystemManaged<PrefabCollectionSystem>();
        return new Config(json, pcs);
    }
}