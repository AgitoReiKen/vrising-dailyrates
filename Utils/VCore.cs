using System;
using System.Collections.Generic;
using BepInEx.Logging;
using Il2CppInterop.Runtime;
using Unity.Entities;
using ProjectM;
using ProjectM.Network;
using ProjectM.Scripting;
using Unity.Collections;
using UnityEngine;

namespace DailyRates.Utils;

public class VCore
{ 
    public static EntityManager EntityManager => Server.EntityManager;
 
    private static World? _server;
    public static World Server => _server ??= GetWorld(nameof(Server));

    private static World GetWorld(string name)
    {
        foreach (World sAllWorld in World.s_AllWorlds)
        {
            if (sAllWorld.Name == name)
            {
                return sAllWorld;
            }
        }

        throw new Exception($"Couldn't find world with name \"{name}\"");
    }  
}