// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>Maps the public appearance values to the values Windows uses.</summary>
internal static class UnsafeReflection
{
    /// <summary>Maps a backdrop type to the Windows material.</summary>
    /// <param name="backgroundType">The backdrop type.</param>
    /// <returns>The material.</returns>
    internal static Dwmapi.SystemBackdrop Cast(WindowBackdropType backgroundType) =>
        backgroundType switch
        {
            WindowBackdropType.Auto => Dwmapi.SystemBackdrop.DWMSBT_AUTO,
            WindowBackdropType.Mica => Dwmapi.SystemBackdrop.DWMSBT_MAINWINDOW,
            WindowBackdropType.Acrylic => Dwmapi.SystemBackdrop.DWMSBT_TRANSIENTWINDOW,
            WindowBackdropType.Tabbed => Dwmapi.SystemBackdrop.DWMSBT_TABBEDWINDOW,
            _ => Dwmapi.SystemBackdrop.DWMSBT_NONE,
        };

    /// <summary>Maps a corner preference to the Windows value.</summary>
    /// <param name="cornerPreference">The corner preference.</param>
    /// <returns>The Windows value.</returns>
    internal static Dwmapi.CornerPreference Cast(WindowCornerPreference cornerPreference) =>
        cornerPreference switch
        {
            WindowCornerPreference.Round => Dwmapi.CornerPreference.ROUND,
            WindowCornerPreference.RoundSmall => Dwmapi.CornerPreference.ROUNDSMALL,
            WindowCornerPreference.DoNotRound => Dwmapi.CornerPreference.DONOTROUND,
            _ => Dwmapi.CornerPreference.DEFAULT,
        };

    /// <summary>Maps a progress state to the taskbar flag.</summary>
    /// <param name="taskBarProgressState">The progress state.</param>
    /// <returns>The taskbar flag.</returns>
    internal static ShObjIdl.ProgressFlag Cast(TaskBarProgressState taskBarProgressState) =>
        taskBarProgressState switch
        {
            TaskBarProgressState.Indeterminate => ShObjIdl.ProgressFlag.TBPF_INDETERMINATE,
            TaskBarProgressState.Error => ShObjIdl.ProgressFlag.TBPF_ERROR,
            TaskBarProgressState.Paused => ShObjIdl.ProgressFlag.TBPF_PAUSED,
            TaskBarProgressState.Normal => ShObjIdl.ProgressFlag.TBPF_NORMAL,
            _ => ShObjIdl.ProgressFlag.TBPF_NOPROGRESS,
        };
}
