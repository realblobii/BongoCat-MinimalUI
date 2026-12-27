using BongoCat.DiscordHelper;
using HarmonyLib;
using MelonLoader;

public partial class MinimalUI
{
    // Install before scene initialization. The native Discord toggle and Steam
    // lobby settings remain untouched. Restart to change the integration.
    void ConfigureDiscordPrivacy()
    {
        var options = MelonPreferences.GetCategory<Options>("MinimalUI");
        if (!options.Enabled || !options.HideDiscordActivity) return;
        var block = new HarmonyMethod(typeof(MinimalUI), nameof(SkipDiscordActivity));
        // Block the settings callback and Discord-only lobby subscriptions.
        // Leave the game's Steam multiplayer handlers active.
        HarmonyInstance.Patch(AccessTools.Method(typeof(DiscordManager), "SetIntegrationActive"), prefix: block);
        HarmonyInstance.Patch(AccessTools.Method(typeof(DiscordMultiplayerActivity), "Awake"), prefix: block);
        LoggerInstance.Msg("Bongo Cat Discord Rich Presence disabled");
    }

    static bool SkipDiscordActivity() => false;
}
