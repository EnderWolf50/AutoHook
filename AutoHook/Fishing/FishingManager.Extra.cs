namespace AutoHook.Fishing;

public partial class FishingManager
{
    public ExtraConfig GetExtraCfg()
    {
        return Presets.SelectedPreset?.ExtraCfg.Enabled ?? false
            ? Presets.SelectedPreset.ExtraCfg
            : Presets.DefaultPreset.ExtraCfg;
    }

    private void CheckExtraActions(ExtraConfig extraCfg)
    {
        CheckIntuition(extraCfg);
        CheckSpectral(extraCfg);
        CheckAnglersArt(extraCfg);
        CheckSwimbait(extraCfg);
    }

    private void CheckSpectral(ExtraConfig extraCfg)
    {
        if (_spectralCurrentStatus == SpectralCurrentStatus.NotActive)
        {
            if (!PlayerRes.IsInActiveSpectralCurrent())
                return;

            _spectralCurrentStatus = SpectralCurrentStatus.Active;

            if (!extraCfg.Enabled)
                return;

            // Check if the preset was already swapped
            if (extraCfg.SwapPresetSpectralCurrentGain && !_lastStep.HasFlag(FishingSteps.PresetSwapped))
            {
                var preset =
                    Presets.CustomPresets.FirstOrDefault(preset =>
                        preset.PresetName == extraCfg.PresetToSwapSpectralCurrentGain);

                _lastStep |= FishingSteps.PresetSwapped; // one try
                if (preset != null)
                {
                    Service.Save();
                    Presets.SelectedPreset = preset;
                    Service.PrintChat(
                        Loc.F("[Extra] Spectral Current Active: Swapping preset to {0}", extraCfg.PresetToSwapSpectralCurrentGain));
                    Service.Save();
                }
                else
                    Service.PrintChat(Loc.F("Preset {0} not found.", extraCfg.PresetToSwapSpectralCurrentGain));
            }

            // Check if the bait was already swapped
            if (extraCfg.SwapBaitSpectralCurrentGain && !_lastStep.HasFlag(FishingSteps.BaitSwapped))
            {
                var result = Service.BaitManager.ChangeBait(extraCfg.BaitToSwapSpectralCurrentGain);

                _lastStep |= FishingSteps.BaitSwapped; // one try
                if (result == BaitManager.ChangeBaitReturn.Success)
                {
                    Service.PrintChat(
                        Loc.F("[Extra] Spectral Current Active: Swapping bait to {0}", extraCfg.BaitToSwapSpectralCurrentGain.Name));
                    Service.Save();
                }
            }
        }

        if (_spectralCurrentStatus == SpectralCurrentStatus.Active)
        {
            if (PlayerRes.IsInActiveSpectralCurrent())
                return;

            _spectralCurrentStatus = SpectralCurrentStatus.NotActive;

            // Check if the preset was already swapped
            if (!extraCfg.Enabled)
                return;

            if (extraCfg.SwapPresetSpectralCurrentLost && !_lastStep.HasFlag(FishingSteps.PresetSwapped))
            {
                var preset =
                    Presets.CustomPresets.FirstOrDefault(preset =>
                        preset.PresetName == extraCfg.PresetToSwapSpectralCurrentLost);

                _lastStep |= FishingSteps.PresetSwapped; // one try

                if (preset != null)
                {
                    Service.Save();
                    Presets.SelectedPreset = preset;
                    Service.PrintChat(
                        Loc.F("[Extra] Spectral Current Ended: Swapping preset to {0}", extraCfg.PresetToSwapIntuitionLost));
                    Service.Save();
                }
                else
                    Service.PrintChat(Loc.F("Preset {0} not found.", extraCfg.SwapPresetSpectralCurrentLost));
            }

            // Check if the bait was already swapped
            if (extraCfg.SwapBaitSpectralCurrentLost && !_lastStep.HasFlag(FishingSteps.BaitSwapped))
            {
                var result = Service.BaitManager.ChangeBait(extraCfg.BaitToSwapSpectralCurrentLost);

                _lastStep |= FishingSteps.BaitSwapped; // one try

                if (result == BaitManager.ChangeBaitReturn.Success)
                {
                    Service.PrintChat(
                        Loc.F("[Extra] Spectral Current Ended: Swapping bait to {0}", extraCfg.BaitToSwapSpectralCurrentLost.Name));
                    Service.Save();
                }
            }
        }
    }

    private void CheckIntuition(ExtraConfig extraCfg)
    {
        if (IntuitionStatus == IntuitionStatus.NotActive)
        {
            if (!PlayerRes.HasStatus(IDs.Status.FishersIntuition))
                return;

            IntuitionStatus = IntuitionStatus.Active; // only one try

            if (!extraCfg.Enabled)
                return;
            ExtraCfgGainedIntuition(extraCfg);
        }

        if (IntuitionStatus == IntuitionStatus.Active)
        {
            if (PlayerRes.HasStatus(IDs.Status.FishersIntuition))
                return;

            IntuitionStatus = IntuitionStatus.NotActive; // only one try

            if (!extraCfg.Enabled)
                return;

            ExtraCfgLostIntuition(extraCfg);
        }
    }

    private void ExtraCfgGainedIntuition(ExtraConfig extraCfg)
    {
        // Check if the preset was already swapped
        if (extraCfg.SwapPresetIntuitionGain && !_lastStep.HasFlag(FishingSteps.PresetSwapped))
        {
            var preset = Presets.CustomPresets.FirstOrDefault(preset =>
                preset.PresetName == extraCfg.PresetToSwapIntuitionGain);

            _lastStep |= FishingSteps.PresetSwapped;
            if (preset != null)
            {
                Service.Save();
                Presets.SelectedPreset = preset;
                Service.PrintChat(
                    Loc.F("[Extra] Intuition Active - Swapping preset to {0}", extraCfg.PresetToSwapIntuitionGain));
                Service.Save();
            }
            else
                Service.PrintChat(
                    Loc.F("[Extra] Intuition Active - Preset {0} not found.", extraCfg.PresetToSwapIntuitionGain));
        }

        // Check if the bait was already swapped
        if (extraCfg.SwapBaitIntuitionGain && !_lastStep.HasFlag(FishingSteps.BaitSwapped))
        {
            var result = Service.BaitManager.ChangeBait(extraCfg.BaitToSwapIntuitionGain);

            _lastStep |= FishingSteps.BaitSwapped; // one try per catch

            if (result == BaitManager.ChangeBaitReturn.Success)
            {
                Service.PrintChat(
                    Loc.F("[Extra] Intuition Active - Swapping bait to {0}", extraCfg.BaitToSwapIntuitionGain.Name));
                Service.Save();
            }
        }
    }

    private void ExtraCfgLostIntuition(ExtraConfig extraCfg)
    {
        // Check if the preset was already swapped
        if (extraCfg.SwapPresetIntuitionLost && !_lastStep.HasFlag(FishingSteps.PresetSwapped))
        {
            var preset =
                Presets.CustomPresets.FirstOrDefault(preset =>
                    preset.PresetName == extraCfg.PresetToSwapIntuitionLost);

            _lastStep |= FishingSteps.PresetSwapped;

            if (preset != null)
            {
                Service.Save();
                // one try per catch
                Presets.SelectedPreset = preset;
                Service.PrintChat(Loc.F("[Extra] Intuition Lost - Swapping preset to {0}", extraCfg.PresetToSwapIntuitionLost));
                Service.Save();
            }
            else
                Service.PrintChat(Loc.F("[Extra] Intuition Lost - Preset {0} not found.", extraCfg.PresetToSwapIntuitionLost));
        }

        // Check if the bait was already swapped
        if (extraCfg.SwapBaitIntuitionLost && !_lastStep.HasFlag(FishingSteps.BaitSwapped))
        {
            var result = Service.BaitManager.ChangeBait(extraCfg.BaitToSwapIntuitionLost);

            // one try per catch
            _lastStep |= FishingSteps.BaitSwapped;
            if (result == BaitManager.ChangeBaitReturn.Success)
            {
                Service.PrintChat(
                    Loc.F("[Extra] Intuition Lost - Swapping bait to {0}", extraCfg.BaitToSwapIntuitionLost.Name));
                Service.Save();
            }
        }

        if (extraCfg.QuitOnIntuitionLost)
        {
            _lastStep = FishingSteps.Quitting;
        }

        if (extraCfg.StopOnIntuitionLost)
        {
            _lastStep = FishingSteps.None;
        }
    }

    private void CheckAnglersArt(ExtraConfig extraCfg)
    {
        if (!PlayerRes.HasAnglersArtStacks(extraCfg.AnglerStackQtd))
            return;

        if (extraCfg.SwapPresetAnglersArt && !_lastStep.HasFlag(FishingSteps.PresetSwapped))
        {
            var preset =
                Presets.CustomPresets.FirstOrDefault(preset =>
                    preset.PresetName == extraCfg.PresetToSwapAnglersArt);

            _lastStep |= FishingSteps.PresetSwapped;

            if (preset != null)
            {
                Service.Save();
                Presets.SelectedPreset = preset;
                Service.PrintChat(
                    Loc.F("[Extra] Angler's Stack - Swapping preset to {0}", extraCfg.PresetToSwapAnglersArt));
                Service.Save();
            }
            else
                Service.PrintChat(Loc.F("[Extra] Anglers Stack - Preset {0} not found.", extraCfg.PresetToSwapAnglersArt));
        }

        if (extraCfg.SwapBaitAnglersArt && !_lastStep.HasFlag(FishingSteps.BaitSwapped))
        {
            var result = Service.BaitManager.ChangeBait(extraCfg.BaitToSwapAnglersArt);
            _lastStep |= FishingSteps.BaitSwapped;
            if (result == BaitManager.ChangeBaitReturn.Success)
            {
                Service.PrintChat(
                    Loc.F("[Extra] Angler's Stack - Swapping bait to {0}", extraCfg.BaitToSwapAnglersArt.Name));
                Service.Save();
            }
        }
    }

    private int _lastSwimbaitCount = -1;

    private void CheckSwimbait(ExtraConfig extraCfg)
    {
        if (!extraCfg.Enabled)
            return;

        var currentSwimbaitCount = Service.BaitManager.GetSwimbaitCount();

        // Only check on state change
        if (_lastSwimbaitCount == currentSwimbaitCount)
            return;

        // Check if swimbait filled (0 -> 3 or any increase to 3)
        if (currentSwimbaitCount >= 3 && _lastSwimbaitCount < 3 && extraCfg.SwimbaitFillsAction != SwimbaitAction.None)
        {
            if (extraCfg.SwimbaitFillsAction == SwimbaitAction.SwapPreset && !_lastStep.HasFlag(FishingSteps.PresetSwapped))
            {
                var preset = Presets.CustomPresets.FirstOrDefault(preset =>
                    preset.PresetName == extraCfg.PresetToSwapSwimbaitFills);

                _lastStep |= FishingSteps.PresetSwapped;

                if (preset != null)
                {
                    Service.Save();
                    Presets.SelectedPreset = preset;
                    Service.PrintChat(Loc.F("[Extra] Swimbait Filled: Swapping preset to {0}", extraCfg.PresetToSwapSwimbaitFills));
                    Service.Save();
                }
                else
                    Service.PrintChat(Loc.F("[Extra] Swimbait Filled: Preset {0} not found.", extraCfg.PresetToSwapSwimbaitFills));
            }
            else if (extraCfg.SwimbaitFillsAction == SwimbaitAction.Stop)
            {
                _lastStep = FishingSteps.None;
                Service.PrintChat(Loc.T("[Extra] Swimbait Filled: Stopping fishing"));
            }
        }

        // Check if swimbait ran out (any count -> 0)
        if (currentSwimbaitCount == 0 && _lastSwimbaitCount > 0 && extraCfg.SwimbaitRunsOutAction != SwimbaitAction.None)
        {
            if (extraCfg.SwimbaitRunsOutAction == SwimbaitAction.SwapPreset && !_lastStep.HasFlag(FishingSteps.PresetSwapped))
            {
                var preset = Presets.CustomPresets.FirstOrDefault(preset =>
                    preset.PresetName == extraCfg.PresetToSwapSwimbaitRunsOut);

                _lastStep |= FishingSteps.PresetSwapped;

                if (preset != null)
                {
                    Service.Save();
                    Presets.SelectedPreset = preset;
                    Service.PrintChat(Loc.F("[Extra] Swimbait Ran Out: Swapping preset to {0}", extraCfg.PresetToSwapSwimbaitRunsOut));
                    Service.Save();
                }
                else
                    Service.PrintChat(Loc.F("[Extra] Swimbait Ran Out: Preset {0} not found.", extraCfg.PresetToSwapSwimbaitRunsOut));
            }
            else if (extraCfg.SwimbaitRunsOutAction == SwimbaitAction.Stop)
            {
                _lastStep = FishingSteps.None;
                Service.PrintChat(Loc.T("[Extra] Swimbait Ran Out: Stopping fishing"));
            }
        }

        _lastSwimbaitCount = currentSwimbaitCount;
    }
}
