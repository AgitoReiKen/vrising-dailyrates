using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using Commands.API;
using DailyRates.Resources;
using DailyRates.Utils;
using ProjectM;
using RateManager.API;
using UnityEngine.IO;

namespace DailyRates.Core;

public class DailyRatesManager
{
    public static DailyRatesManager Instance = new DailyRatesManager();
    public List<string> EventSequence = new();

    public Config Config;
    public DailyRatesManager()
    {
    }

    public void InitConfig()
    {
        Config = Config.Load();
    }
    
    public void RefreshEventSequence()
    {
         EventSequence.Clear();
         foreach (var eventInfo in Config.EventInfos)
         {
             EventSequence.Add(eventInfo.Key);
         }
         EventSequence.Shuffle();
        Log.Debug($"RefreshEventSequence {String.Join(' ', EventSequence)}");
    }

    public void OnStartup()
    {
        InitConfig();
        RefreshEventSequence();
        RegisterCommands();
    }

    public void RegisterCommands()
    {
        if (Config.ActiveEventCommand != null)
        {
            Commands.Plugin.Instance.API.RegisterCommand(MyPluginInfo.PLUGIN_GUID,
                new CommandData("ActiveEvent", ActiveEventCommand, Config.ActiveEventCommand));
        } 
        
    }

    public static string ActiveEventCommand(CommandContext ctx)
    {
        var info = Instance.Config.EventInfos[Instance.CurrentEvent];

        var platformId = ctx.GetPlatformId() ?? 0;

        var message = Localized.Active(platformId)
            .Replace("{day}", (info.DayRate * 100.0f).ToString("F1"))
            .Replace("{night}", (info.NightRate * 100.0f).ToString("F1"))
            .Replace("{name}", Localized.EventName(platformId, Instance.CurrentEvent))
            .Replace("{description}", Localized.EventDescription(platformId, Instance.CurrentEvent));
        
        return message;
    }
    public enum EventExecutionHistory
    {
        Midnight = 0,
        Morning = 1,
        Evening = 2,
    }

    private byte ExecutionHistory = 0;
    private int LastProcessedDay = -1;
    private string CurrentEvent;
    private int LastProcessedMinute = -1;
    public void SetNewEvent()
    {
        if (EventSequence.Count == 0) RefreshEventSequence();
        var eventInfo = EventSequence.First();
        EventSequence.RemoveAt(0);
        if (EventSequence.Count == 0) RefreshEventSequence();
        
        CurrentEvent = eventInfo; 
        Log.Debug($"SetNewEvent {CurrentEvent}, Remains {String.Join(' ', EventSequence)}");

    } 
    public void OnTimeUpdate(DayNightCycle dayNightCycle)
    {
        var gd = dayNightCycle.GameDateTimeNow;
        if (LastProcessedMinute == gd.Minute)
        {
            return;
        }

        LastProcessedMinute = gd.Minute;
        string gdTime =
                $"Year {gd.Year}, Month {gd.Month}, Day {gd.Day} ({gd.WeekDay.ToString()}), Time {gd.Hour}:{gd.Minute}";
            var d = dayNightCycle.DayTimeSpan;


        Log.Debug($"OnTimeUpdate {gdTime}");
        // Notify about new event coming. If we set event yesterday, then its time to set a new one
        if (gd is { Hour: 23, Minute: 0 } && LastProcessedDay != dayNightCycle.GameDateTimeNow.Day)
        {
            SetNewEvent();
            LastProcessedDay = dayNightCycle.GameDateTimeNow.Day;
            ExecutionHistory = 0;
            Log.Warning($"Event {CurrentEvent} incoming");
            Chat.Plugin.Instance.API.SendMessageToAll((x) => DailyRates.Resources.Localized.EventNotification(x.PlatformId, CurrentEvent));
        }
        
        // Set the event with night rate
        if (gd is {Hour: 0, Minute: 0} && ((ExecutionHistory >> (byte)EventExecutionHistory.Midnight) & 1) != 1)
        {
            ExecutionHistory |= 1 << (byte)EventExecutionHistory.Midnight;
            var info = Config.EventInfos[CurrentEvent];
            Log.Warning($"Event {CurrentEvent}: Night rate applied at 0:00");
            RateManager.Plugin.Instance.API.AddModifier("DailyRate", new RateModifier{Rate = info.NightRate, ApplyToItems = info.Items});
        }

        // Set day rate
        if (gd is { Hour: 9, Minute: 0 } && ((ExecutionHistory >> (byte)EventExecutionHistory.Morning) & 1) != 1)
        {
            ExecutionHistory |= 1 << (byte)EventExecutionHistory.Morning;
            var info = Config.EventInfos[CurrentEvent];
            Log.Warning($"Event {CurrentEvent}: Day rate applied at 9:00");
            RateManager.Plugin.Instance.API.AddModifier("DailyRate", new RateModifier{Rate = info.DayRate, ApplyToItems = info.Items});
        }
        
        // Set night rate
        if (gd is {Hour: 17, Minute: 0} && ((ExecutionHistory >> (byte)EventExecutionHistory.Evening) & 1) != 1)
        {
            ExecutionHistory |= 1 << (byte)EventExecutionHistory.Evening;
            var info = Config.EventInfos[CurrentEvent];
            Log.Warning($"Event {CurrentEvent}: Night rate applied at 17:00");
            RateManager.Plugin.Instance.API.AddModifier("DailyRate", new RateModifier{Rate = info.DayRate, ApplyToItems = info.Items});

        }
        // var dayTime = $"{d.StartMonth}, {d.StartHour}, {d.StartMinute} | {d.EndMonth}, {d.EndHour}, {d.EndMinute}";
        // Log.Debug($"Morning {dayNightCycle.MorningMoodTransitionStart}, {dayNightCycle.MorningMoodTransitionEnd} ({dayNightCycle.MorningMoodTransitionDuration}), " +
        //           $"Evening {dayNightCycle.EveningMoodTransitionStart}, {dayNightCycle.EveningMoodTransitionEnd} ({dayNightCycle.EveningMoodTransitionDuration}), " +
        //           $"EveningShadow {dayNightCycle.EveningShadowTransitionStart}, {dayNightCycle.EveningShadowTransitionEnd} ({dayNightCycle.EveningShadowTransitionDuration}), " +
        //           $"EveningShadow Duration BeforeSunset {dayNightCycle.EveningShadowTransitionDurationBeforeSunset}, AfterSunset {dayNightCycle.EveningShadowTransitionDurationAfterSunset}" +
        //           $"");
        // Log.Debug($"Time {dayNightCycle.Time}, ServerTime {dayNightCycle.ServerTime}, " +
        //           $"DayTimeSpan {dayTime}, GameDateTimeNow ({gdTime}), " +
        //           $"DayTimeStart {dayNightCycle.DayTimeStartInSeconds}, DayTimeDuration {dayNightCycle.DayTimeDurationInSeconds}, " +
        //           $"DayDuration {dayNightCycle.DayDurationInSeconds}, DayNightCycleStartTime {dayNightCycle.DayNightCycleStartTime}, " +
        //           $"NightTimeDuration {dayNightCycle.NightTimeDurationInSeconds}, DayNightCycleStartTime {dayNightCycle.DayNightCycleStartTime}, " +
        //           $"NextBloodMoonDay {dayNightCycle.NextBloodMoonDay}, IsBloodMoon {dayNightCycle.IsBloodMoonDay()}");            
    }
}