// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using Grid = CrissCross.WinUI.UI.Controls.Grid;
using IViewFor = ReactiveUI.Binding.IViewFor;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherPropertyTests
{
    /// <summary>Verifies a chosen theme is applied, remembered and reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeSwitcher_AppliesTheChoice()
    {
        Gen.Select(Gen.Enum<ThemeChoice>(), Gen.OneOf(Gen.Const(ApplicationTheme.Light), Gen.Const(ApplicationTheme.Dark)), Gen.Bool, Drawn.Of).Sample(
            static (choice, system, asText) =>
            {
                var service = new Themes(system);
                var command = new RecordingCommand(true);
                var switcher = new ThemeSwitcher { ThemeService = service, ThemeChangedCommand = command, SupportsHighContrast = true };
                switcher.ApplyThemeCommand.Execute(asText ? choice.ToString() : choice);
                var expected = choice switch
                {
                    ThemeChoice.System => system,
                    ThemeChoice.Dark => ApplicationTheme.Dark,
                    ThemeChoice.HighContrast => ApplicationTheme.HighContrast,
                    _ => ApplicationTheme.Light,
                };
                var state = switcher.CreateState();
                return switcher.SelectedChoice == choice && service.Applied == expected
                    && state.SelectedChoice == choice && switcher.CurrentState!.SelectedChoice == choice
                    && command.Sent.Count == 1 && switcher.ApplyThemeCommand.CanExecute(null);
            },
            iter: 30,
            threads: 1);
        var unknown = new ThemeSwitcher { ThemeService = new Themes(ApplicationTheme.Dark) };
        unknown.ApplyChoice("not a theme");
        await Assert.That(unknown.SelectedChoice == ThemeChoice.System).IsTrue();
    }

    /// <summary>A theme service that records the applied theme.</summary>
    /// <param name="system">The system theme.</param>
    private sealed class Themes(ApplicationTheme system) : IThemeService
    {
        /// <summary>Gets the last theme applied.</summary>
        internal ApplicationTheme Applied { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ApplicationTheme GetTheme() => Applied;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ApplicationTheme GetSystemTheme() => system;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SystemTheme GetNativeSystemTheme() => SystemTheme.Unknown;

        /// <inheritdoc/>
        public bool SetTheme(ApplicationTheme applicationTheme)
        {
            Applied = applicationTheme;
            return true;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SetSystemAccent() => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SetAccent(Color accentColor) => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SetAccent(SolidColorBrush accentSolidBrush) => false;
    }
}
