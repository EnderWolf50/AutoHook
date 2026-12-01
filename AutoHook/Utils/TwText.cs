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

    // A stored preset name as drawn: the built-in global preset's English name shows translated under zh-TW only.
    public static string PresetName(string? presetName) =>
        Tw && presetName == Service.GlobalPresetName ? UIStrings.GlobalPreset : presetName ?? string.Empty;
}
