using System;
using AsmResolver.PE.DotNet.ReadyToRun;
using DailyRates.Core;
using DailyRates.Utils;
using HarmonyLib;
using Il2CppInterop.Runtime;
using ProjectM;
using ProjectM.Network;
using Unity.Entities;
using Il2CppInterop.Runtime;
using Unity.Collections;

namespace DailyRates.Patches;

// [HarmonyPatch(typeof(Unity.Entities.SystemBase), "Update")]
// public static class SystemBaseUpdate_Patch
// {
//
//     private static bool Initialized = false;
//     private static SingletonAccessor<DayNightCycle> DayNightAccessor;
//     private static Entity CachedDayNightEntity = Entity.Null;
//     [HarmonyPostfix]
//     public static unsafe void Update(Unity.Entities.SystemBase __instance)
//     {
//         
//         if (!Initialized)
//         {
//             DayNightAccessor = SingletonAccessor<DayNightCycle>.Create(__instance.World.EntityManager);
//             Initialized = true;
//         }
//
//         if (__instance.World != VCore.Server) return;
//         Log.Debug(__instance.World.Name);
//         /*
//          *  ProjectM.NoStructuralChangesGroup
//             [0] ProjectM.DisableWhenNoPlayersInRangeOfChunkSystem
//             [1] ProjectM.Gameplay.Systems.CreateGameplayEventOnLeaveCliffSystem
//             [2] ProjectM.DestroyWhenNoCharacterNearbyAfterDurationSystem
//             [3] ProjectM.CrowdednessSystem 
//             [4] ProjectM.UI.RemoveServerSCTs
//             [5] ProjectM.Gameplay.Systems.HitCastColliderSystem_OnUpdate
//             [6] ProjectM.DayNightCycleSystem
//             [7] ProjectM.Gameplay.Systems.DestroyAfterDurationSystem_Update
//             [8] ProjectM.SunSystem
//             [9] ProjectM.PavementBonusSystem
//             [10] ProjectM.Gameplay.Scripting.UpdateBloodBuffSystem
//             [11] Gameplay.Scripting.Systems.UpdateDisabledCarriageColliderSystem
//             [12] ProjectM.AgeSystem
//             [13] ProjectM.FlyLastValidPositionSystem
//             [14] ProjectM.VerifyRespawnPointConnectionsSystem
//             [15] ProjectM.Gameplay.InventoryRoute_RecalculateCastleHeartRouteCount
//             [16] ProjectM.Terrain.UpdateUserWorldRegionSystem
//             [17] ProjectM.Shared.Systems.FollowerSystem
//             [18] ProjectM.Gameplay.Systems.BlockDraculaWarpRiftSystem
//             [19] ProjectM.CrowdednessCleanupOnDisconnectSystem
//          */
//          
//         var group = __instance.TryCast<ProjectM.NoStructuralChangesGroup>();
//         if (group != null)
//         {
//             try
//             {
//                 if (CachedDayNightEntity == Entity.Null)
//                 {
//                     // It will throw exception if entity is not found
//                     CachedDayNightEntity = DayNightAccessor.GetSingletonEntity();
//                 }
//                 
//                  
//             
//                 DayNightCycle dayNightCycle = __instance.EntityManager.GetComponentData<DayNightCycle>(CachedDayNightEntity);
//                 DailyRatesManager.Instance.OnTimeUpdate(dayNightCycle);
//             }
//             catch (Exception e)
//             {
//                 Log.Error(e.Message);
//                 // ignored
//             }
//         }
//
//     }
// }

[HarmonyPatch(typeof(LoadPersistenceSystemV2), "OnUpdate")]
[HarmonyPriority(Priority.Low)]
public class LoadPersistenceSystem_OnUpdate
{
    public static void Postfix(LoadPersistenceSystemV2 __instance)
    {
        if (__instance.Initialized)
        {
            DailyRatesManager.Instance.OnStartup();
            //DailyRates.Plugin._harmony.PatchAll(typeof(SystemBaseUpdate_Patch).Assembly);
        }
    }
}

[HarmonyPatch(typeof(SunSystem), "OnUpdate")]
public class SunSystem_OnUpdate
{
    private static SingletonAccessor<DayNightCycle> DayNightAccessor;
    private static Entity CachedDayNightEntity = Entity.Null;
    public static bool Initialized = false;
    public static unsafe void Postfix()
    {
        if (!Initialized)
        {
            DayNightAccessor = SingletonAccessor<DayNightCycle>.Create(VCore.EntityManager);
            Initialized = true;
        }
        
        if (CachedDayNightEntity == Entity.Null)
        {
            // It will throw exception if entity is not found
            CachedDayNightEntity = DayNightAccessor.GetSingletonEntity();
        }
                
        DayNightCycle dayNightCycle = VCore.EntityManager.GetComponentData<DayNightCycle>(CachedDayNightEntity);
        DailyRatesManager.Instance.OnTimeUpdate(dayNightCycle);
    }
}