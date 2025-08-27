using System.Runtime.CompilerServices;
using DailyRates;
using Localization.API;

namespace DailyRates.Resources;

public static class Localized
{
    public static string Active(ulong p) => Get(p);

    public static string EventNotification(ulong platformId, string eventId)
    {
        return Localization.Plugin.Instance.API.GetLocalizedString(platformId, MyPluginInfo.PLUGIN_GUID, $"{eventId}_Notification");
    }
 
    public static string EventName(ulong platformId, string eventId)
    {
        return Localization.Plugin.Instance.API.GetLocalizedString(platformId, MyPluginInfo.PLUGIN_GUID, $"{eventId}_Name");
    }
    public static string EventDescription(ulong platformId, string eventId)
    {
        return Localization.Plugin.Instance.API.GetLocalizedString(platformId, MyPluginInfo.PLUGIN_GUID, $"{eventId}_Description");
    }
    public static string Get(ulong platformId, [CallerMemberName] string key = "")
    {
        return Localization.Plugin.Instance.API.GetLocalizedString(platformId, MyPluginInfo.PLUGIN_GUID, key);
    }
}