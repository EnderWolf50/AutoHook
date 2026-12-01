using System.Globalization;
using AutoHook.IPC;
using AutoHook.Spearfishing;
using Dalamud.Game.Command;
using Dalamud.Plugin;
using PunishLib;

namespace AutoHook;

public class AutoHook : IDalamudPlugin
{
    public string Name => UIStrings.AutoHook;

    internal static AutoHook Plugin = null!;

    //todo: - Spearfishing rework
    private const string CmdAhCfg = "/ahcfg";
    private const string CmdAh = "/autohook";
    private const string CmdAhOn = "/ahon";
    private const string CmdAhOff = "/ahoff";
    private const string CmdAhtg = "/ahtg";
    private const string CmdAhPreset = "/ahpreset";
    private const string CmdAhStart = "/ahstart";
    private const string CmdAhBait = "/ahbait";
    private const string CmdBait = "/bait";
    private const string CmdAgPreset = "/agpreset";

    private static Dictionary<string, string> CommandHelp => new()
    {
        { CmdAhOff, UIStrings.Disables_AutoHook },
        { CmdAhOn, UIStrings.Enables_AutoHook },
        { CmdAhCfg, UIStrings.Opens_Config_Window },
        { CmdAh, UIStrings.Opens_Config_Window },
        { CmdAhtg, UIStrings.Toggles_AutoHook_On_Off },
        { CmdAhPreset, UIStrings.Set_preset_command },
        { CmdAhStart, UIStrings.Starts_AutoHook },
        { CmdAhBait, UIStrings.SwitchFishBait },
        { CmdBait, UIStrings.SwitchFishBait },
        { CmdAgPreset, UIStrings.Set_agpreset_command }
    };

    private static PluginUi _pluginUi = null!;

    private static AutoGig _autoGig = null!;

    public readonly FishingManager HookManager;

    public AutoHookIPC AutoHookIpc;

    public AutoHook(IDalamudPluginInterface pluginInterface)
    {
        ECommonsMain.Init(pluginInterface, this, Module.DalamudReflector, Module.ObjectFunctions);
        Service.Initialize(pluginInterface);
        Loc.Init(pluginInterface);
        PunishLibMain.Init(pluginInterface, "AutoHook",
            new AboutPlugin() { Developer = "InitialDet", Sponsor = "https://ko-fi.com/initialdet" });
        Plugin = this;
        Service.BaitManager = new BaitManager();
        Service.TugType = new SeTugType(Svc.SigScanner);
        Svc.PluginInterface.UiBuilder.Draw += Service.WindowSystem.Draw;
        Svc.PluginInterface.UiBuilder.OpenConfigUi += OnOpenConfigUi;
        Svc.PluginInterface.UiBuilder.OpenMainUi += OnOpenConfigUi;

        Service.Language = Svc.ClientState.ClientLanguage;

        GameRes.Initialize();

        Service.Configuration = Configuration.Load();
        ApplyLanguage();
        Svc.PluginInterface.LanguageChanged += OnDalamudLanguageChanged;
        _pluginUi = new PluginUi();
        _autoGig = new AutoGig();
        RegisterCommands();

        HookManager = new FishingManager();
        AutoHookIpc = new AutoHookIPC();

#if (DEBUG)
        OnOpenConfigUi();
#endif
    }

    // The language AutoHook shows: the one picked in its Language setting; until one is picked, tw when Dalamud's
    // language is tw, else the stored language as upstream.
    internal static string EffectiveLanguage => Service.Configuration.LanguageChosen != true && Svc.PluginInterface.UiLanguage == "tw"
        ? "tw"
        : Service.Configuration.CurrentLanguage;

    // Sets the resx culture and the catalog, then re-registers the commands (once the constructor has) so their help follows.
    internal static void ApplyLanguage()
    {
        var language = EffectiveLanguage;
        CultureInfo culture;
        try
        {
            culture = new CultureInfo(language == "tw" ? "zh-TW" : language);
        }
        catch (CultureNotFoundException)
        {
            culture = CultureInfo.InvariantCulture;
        }

        UIStrings.Culture = culture;
        Loc.SetLanguage(language);
        if (Plugin?._commandsRegistered == true)
            Plugin.RegisterCommands();
    }

    private static void OnDalamudLanguageChanged(string language)
    {
        if (Service.Configuration.LanguageChosen != true)
            ApplyLanguage();
    }

    private bool _commandsRegistered;

    private void RegisterCommands()
    {
        foreach (var (command, help) in CommandHelp)
        {
            if (_commandsRegistered)
                Svc.Commands.RemoveHandler(command);
            Svc.Commands.AddHandler(command, new CommandInfo(OnCommand)
            {
                HelpMessage = help
            });
        }

        _commandsRegistered = true;
    }

    private void OnCommand(string command, string args)
    {
        switch (command.Trim())
        {
            case CmdAhCfg:
            case CmdAh:
                OnOpenConfigUi();
                break;
            case CmdAhOn:
                Svc.Chat.Print(UIStrings.AutoHook_Enabled);
                Service.Configuration.PluginEnabled = true;
                break;
            case CmdAhOff:
                Svc.Chat.Print(UIStrings.AutoHook_Disabled);
                Service.Configuration.PluginEnabled = false;
                break;
            case CmdAhtg when Service.Configuration.PluginEnabled:
                Svc.Chat.Print(UIStrings.AutoHook_Disabled);
                Service.Configuration.PluginEnabled = false;
                break;
            case CmdAhtg:
                Svc.Chat.Print(UIStrings.AutoHook_Enabled);
                Service.Configuration.PluginEnabled = true;
                break;
            case CmdAhPreset:
                SetPreset(args);
                break;
            case CmdAhStart:
                HookManager.StartFishing();
                break;
            case CmdBait:
            case CmdAhBait:
                SwapBait(args);
                break;
            case CmdAgPreset:
                SetGigPreset(args);
                break;
        }
    }

    private static void SwapBait(string args)
    {
        var bait = GameRes.Baits.FirstOrDefault(f => f.Name.ToLower() == args.ToLower() || f.Id.ToString() == args);
        Service.BaitManager.ChangeBait((uint)bait?.Id!);
    }

    private static void SetPreset(string presetName)
    {
        var preset = Service.Configuration.HookPresets.CustomPresets.FirstOrDefault(x => x.PresetName == presetName);
        if (preset == null)
        {
            Svc.Chat.Print(UIStrings.Preset_not_found);
            return;
        }

        Service.Save();
        Service.Configuration.HookPresets.SelectedPreset = preset;
        Svc.Chat.Print(@$"{UIStrings.Preset_set_to_} {TwText.PresetName(preset.PresetName)}");
        Service.Save();
    }

    private static void SetGigPreset(string presetName)
    {
        try
        {
            var preset = Service.Configuration.AutoGigConfig.Presets.FirstOrDefault(x => x.PresetName == presetName);
            if (preset == null)
            {
                Svc.Chat.Print(@$"{UIStrings.Preset_not_found} - {presetName}");
                return;
            }

            Service.Save();
            Service.Configuration.AutoGigConfig.SelectedPreset = preset;
            Svc.Chat.Print(@$"{UIStrings.Gig_preset_set_to_} {TwText.PresetName(preset.PresetName)}");
            Service.Save();
        }
        catch (Exception e)
        {
            Svc.Log.Error(e.Message);
        }
    }

    public void Dispose()
    {
        _pluginUi.Dispose();
        _autoGig.Dispose();
        HookManager.Dispose();
        Service.Save();
        Svc.PluginInterface.UiBuilder.Draw -= Service.WindowSystem.Draw;
        Svc.PluginInterface.UiBuilder.OpenConfigUi -= OnOpenConfigUi;
        Svc.PluginInterface.UiBuilder.OpenMainUi -= OnOpenConfigUi;
        Svc.PluginInterface.LanguageChanged -= OnDalamudLanguageChanged;

        foreach (var (command, _) in CommandHelp)
        {
            Svc.Commands.RemoveHandler(command);
        }

        ECommonsMain.Dispose();
        Loc.Dispose();
    }

    private static void OnOpenConfigUi() => _pluginUi.Toggle();
}