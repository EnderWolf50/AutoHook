using System.Globalization;

namespace AutoHook.Utils;

// The zh-TW resources are ours and only for display. Under any other culture these return exactly what
// upstream's UIStrings did; under zh-TW, saved text and ImGui IDs use the neutral (English) resource instead.
internal static class TwText
{
    public static bool Tw => UIStrings.Culture?.Name == "zh-TW";

    private static string Shown(string name) => UIStrings.ResourceManager.GetString(name, UIStrings.Culture)!;

    // Text that is saved (preset names) or compared with saved text: English under zh-TW, as upstream saved it there.
    public static string Saved(string name) =>
        UIStrings.ResourceManager.GetString(name, Tw ? CultureInfo.InvariantCulture : UIStrings.Culture)!;

    // A label that is also an ImGui ID: upstream's text, or under zh-TW the translation with the English as its ID.
    public static string Label(string name, string? suffix = null)
    {
        var text = suffix is null ? Shown(name) : $"{Shown(name)} {suffix}";
        return Tw ? $"{text}###{Saved(name)}" : text;
    }

    public static string HookName(HookType value) => value switch
    {
        HookType.None => Loc.T("None"),
        HookType.Normal => Loc.T("Normal"),
        HookType.Precision => Loc.T("Precision"),
        HookType.Powerful => Loc.T("Powerful"),
        HookType.Double => Loc.T("Double"),
        HookType.Triple => Loc.T("Triple"),
        HookType.Stellar => Loc.T("Stellar"),
        HookType.Unknown => Loc.T("Unknown"),
        _ => value.ToString(),
    };

    public static string BiteName(BiteType value) => value switch
    {
        BiteType.Unknown => Loc.T("Unknown"),
        BiteType.Weak => Loc.T("Weak"),
        BiteType.Strong => Loc.T("Strong"),
        BiteType.Legendary => Loc.T("Legendary"),
        BiteType.None => Loc.T("None"),
        _ => value.ToString(),
    };

    // Translate selected preset labels under zh-TW. Automatically generated names are command arguments.
    public static string PresetName(string? presetName)
    {
        if (presetName is null)
            return string.Empty;
        if (!Tw)
            return presetName;
        if (presetName == Service.GlobalPresetName)
            return UIStrings.GlobalPreset;
        if (presetName == "Old Preset")
            return Loc.T("Old Preset");
        if (presetName.StartsWith("[Old Version] ", StringComparison.Ordinal))
            return Loc.F("[Old Version] {0}", PresetName(presetName["[Old Version] ".Length..]));
        if (presetName.StartsWith("anon_", StringComparison.Ordinal))
            return Loc.F("anon_{0}", PresetName(presetName["anon_".Length..]));
        if (presetName.StartsWith("Copy_", StringComparison.Ordinal))
            return Loc.F("Copy_{0}", PresetName(presetName["Copy_".Length..]));
        return presetName;
    }
}
