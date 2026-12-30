// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using Avalonia.Platform;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the appearance tests share.</summary>
internal static class AppearancePropertyFixtures
{
    /// <summary>The number of kinds of operation.</summary>
    internal const int Kinds = 7;

    /// <summary>The most operations in one run.</summary>
    internal const int Operations = 12;

    /// <summary>What one step does.</summary>
    internal enum Operation
    {
        /// <summary>Applies a theme.</summary>
        Apply = 0,

        /// <summary>Applies a theme and an accent.</summary>
        ApplyWithAccent = 1,

        /// <summary>Sets a theme through the service.</summary>
        SetTheme = 2,

        /// <summary>Sets the accent.</summary>
        Accent = 3,

        /// <summary>Sets the accent through the service.</summary>
        ServiceAccent = 4,

        /// <summary>Sets the accent from a brush.</summary>
        BrushAccent = 5,

        /// <summary>Asks for the accent of the system.</summary>
        SystemAccent = 6,
    }

    /// <summary>Reports a theme and checks what the library makes of it.</summary>
    /// <param name="isDark">Whether the platform reports the dark variant.</param>
    /// <param name="isHighContrast">Whether the platform prefers high contrast.</param>
    /// <returns><see langword="true"/> when each reading agrees.</returns>
    internal static bool IsClassified(bool isDark, bool isHighContrast)
    {
        SystemThemeManager.OnColorValuesChanged(
            null,
            new()
            {
                ThemeVariant = isDark ? PlatformThemeVariant.Dark : PlatformThemeVariant.Light,
                ContrastPreference = isHighContrast ? ColorContrastPreference.High : ColorContrastPreference.NoPreference,
            });
        var system = SystemThemeManager.GetSystemTheme();
        var light = isHighContrast ? SystemTheme.HCWhite : SystemTheme.Light;
        var dark = isHighContrast ? SystemTheme.HCBlack : SystemTheme.Dark;
        var native = isDark ? dark : light;
        var standard = isDark ? ApplicationTheme.Dark : ApplicationTheme.Light;
        var expected = isHighContrast ? ApplicationTheme.HighContrast : standard;
        ThemeService service = new();
        var isApplied = Every.Ran(ApplicationThemeManager.ApplySystemTheme);
        return Every.One(
            isApplied,
            system == native,
            SystemThemeManager.IsDark() == (isDark && !isHighContrast),
            SystemThemeManager.IsLight() == (!isDark && !isHighContrast),
            SystemThemeManager.IsHighContrast() == isHighContrast,
            service.GetNativeSystemTheme() == system,
            service.GetSystemTheme() == expected,
            ApplicationThemeManager.GetAppTheme() == expected,
            ApplicationThemeManager.IsAppMatchesSystem());
    }

    /// <summary>Runs operations on the manager, the service and the model.</summary>
    /// <param name="steps">The operations.</param>
    /// <returns><see langword="true"/> when they always agree.</returns>
    internal static bool Follows(Drawn<int, ApplicationTheme, uint>[] steps)
    {
        ApplicationThemeManager.Apply(ApplicationTheme.Light, Colors.CornflowerBlue);
        var model = Drawn.Of(ApplicationTheme.Light, Colors.CornflowerBlue);
        using ThemeListener listener = new();
        List<Drawn<ApplicationTheme, Color>> expected = [];
        ThemeService service = new();
        foreach (var (kind, theme, value) in steps)
        {
            if (!Apply(service, kind, theme, Color.FromUInt32(value), ref model, expected) || !Agrees(service, model) || !listener.Heard.SequenceEqual(expected))
            {
                return false;
            }
        }

        return Agrees(service, model);
    }

    /// <summary>Runs one operation.</summary>
    /// <param name="service">The service.</param>
    /// <param name="kind">The operation.</param>
    /// <param name="theme">The theme it uses.</param>
    /// <param name="color">The colour it uses.</param>
    /// <param name="model">The model.</param>
    /// <param name="expected">The changes the model expects to be told of.</param>
    /// <returns><see langword="true"/> when the answer agrees.</returns>
    internal static bool Apply(
        ThemeService service,
        int kind,
        ApplicationTheme theme,
        Color color,
        ref Drawn<ApplicationTheme, Color> model,
        List<Drawn<ApplicationTheme, Color>> expected)
    {
        var isKnown = theme != ApplicationTheme.Unknown;
        var changes = isKnown && theme != model.First;
        switch ((Operation)kind)
        {
            case Operation.Apply:
                {
                    ApplicationThemeManager.Apply(theme);
                    model = model with { First = isKnown ? theme : model.First };
                    Tell(expected, isKnown, model);
                    return true;
                }

            case Operation.ApplyWithAccent:
                {
                    ApplicationThemeManager.Apply(theme, color);
                    model = isKnown ? new(theme, color) : model;
                    Tell(expected, isKnown, model);
                    return true;
                }

            case Operation.SetTheme:
                {
                    var changed = service.SetTheme(theme);
                    model = model with { First = changes ? theme : model.First };
                    Tell(expected, changes, model);
                    return changed == changes;
                }

            case Operation.Accent:
                {
                    ApplicationThemeManager.SetAccentColor(color);
                    model = model with { Second = color };
                    Tell(expected, true, model);
                    return true;
                }

            case Operation.ServiceAccent:
                {
                    var changed = service.SetAccent(color);
                    model = model with { Second = color };
                    Tell(expected, true, model);
                    return changed;
                }

            case Operation.BrushAccent:
                {
                    var changed = service.SetAccent(new SolidColorBrush(color));
                    model = model with { Second = color };
                    Tell(expected, true, model);
                    return changed;
                }

            default:
                return service.SetSystemAccent() is false;
        }
    }

    /// <summary>Records a change the model expects to be told of.</summary>
    /// <param name="expected">The changes.</param>
    /// <param name="happens">Whether there is one.</param>
    /// <param name="model">The model.</param>
    internal static void Tell(List<Drawn<ApplicationTheme, Color>> expected, bool happens, Drawn<ApplicationTheme, Color> model)
    {
        if (!happens)
        {
            return;
        }

        expected.Add(model);
    }

    /// <summary>Compares the manager and the service with the model.</summary>
    /// <param name="service">The service.</param>
    /// <param name="model">The model.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Agrees(ThemeService service, Drawn<ApplicationTheme, Color> model) => Every.One(
        ApplicationThemeManager.GetAppTheme() == model.First,
        service.GetTheme() == model.First,
        ApplicationThemeManager.AccentColor == model.Second,
        ApplicationThemeManager.IsDark() == (model.First == ApplicationTheme.Dark),
        ApplicationThemeManager.IsLight() == (model.First == ApplicationTheme.Light),
        ApplicationThemeManager.IsHighContrast == (model.First == ApplicationTheme.HighContrast));

    /// <summary>Records every change the theme manager announces while it lives.</summary>
    [System.Diagnostics.DebuggerDisplay("ThemeListener: {Heard.Count}")]
    internal sealed class ThemeListener : IDisposable
    {
        /// <summary>Initializes a new instance of the <see cref="ThemeListener"/> class.</summary>
        public ThemeListener() => ApplicationThemeManager.Changed += Hear;

        /// <summary>Gets the changes heard.</summary>
        internal List<Drawn<ApplicationTheme, Color>> Heard { get; } = [];

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Dispose() => ApplicationThemeManager.Changed -= Hear;

        /// <summary>Records one change.</summary>
        /// <param name="sender">The manager.</param>
        /// <param name="e">The change.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private void Hear(object? sender, ThemeChangedEventArgs e) => Heard.Add(Drawn.Of(e.CurrentTheme, e.AccentColor));
    }
}
