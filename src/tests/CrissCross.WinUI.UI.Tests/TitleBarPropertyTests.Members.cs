// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using ApplicationThemeManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationThemeManager;
using ThemeChangedEventArgs = CrissCross.Reactive.WinUI.UI.Appearance.ThemeChangedEventArgs;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;
using TitleBarButtonType = CrissCross.Reactive.WinUI.UI.Controls.TitleBarButtonType;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using ApplicationThemeManager = CrissCross.WinUI.UI.Appearance.ApplicationThemeManager;
using ThemeChangedEventArgs = CrissCross.WinUI.UI.Appearance.ThemeChangedEventArgs;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;
using TitleBarButtonType = CrissCross.WinUI.UI.Controls.TitleBarButtonType;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TitleBar</c>.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>A theme change sets the theme of the bar, and the window actions stay as they were replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnThemeChangedAndMinimizeActionOverrideAndMaximizeActionOverride_KeepWhatTheyAreGiven() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeBar(),
            Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Bool, Drawn.Of),
            static (bar, input) =>
            {
                var (theme, replaced) = input;
                Action<TitleBar, Window> action = static (_, _) => { };
                bar.Change(new(theme, default));
                bar.MinimizeActionOverride = replaced ? action : null;
                bar.MaximizeActionOverride = replaced ? action : null;
                return bar.ApplicationTheme == theme
                    && ReferenceEquals(bar.MinimizeActionOverride, replaced ? action : null)
                    && ReferenceEquals(bar.MaximizeActionOverride, replaced ? action : null);
            })).IsTrue();

    /// <summary>Loading a bar again takes the theme of the application again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnLoaded_TakesTheThemeOfTheApplication() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeBar(),
            Gen.Enum<ApplicationTheme>(),
            static (_, theme) =>
            {
                // Outside a window the bar takes the theme and stops before it touches the title area.
                var bar = new ProbeBar();
                bar.Change(new(theme, default));
                bar.Load();
                return bar.ApplicationTheme == ApplicationThemeManager.GetAppTheme();
            })).IsTrue();

    /// <summary>Each command of a template button raises the event of that button once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseClickedAndHelpClickedAndMaximizeClickedAndMinimizeClicked_AreRaisedOncePerCommand() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TitleBar(),
            Gen.Enum<TitleBarButtonType>().Array[0, 6],
            static (_, pressed) =>
            {
                var bar = new TitleBar();
                List<TitleBarButtonType> raised = [];
                bar.CloseClicked += (_, _) => raised.Add(TitleBarButtonType.Close);
                bar.HelpClicked += (_, _) => raised.Add(TitleBarButtonType.Help);
                bar.MaximizeClicked += (_, _) => raised.Add(TitleBarButtonType.Maximize);
                bar.MinimizeClicked += (_, _) => raised.Add(TitleBarButtonType.Minimize);
                var command = (System.Windows.Input.ICommand)bar.TemplateButtonCommand;
                List<TitleBarButtonType> expected = [];
                foreach (var button in pressed)
                {
                    command.Execute(button);
                    if (button != TitleBarButtonType.Unknown)
                    {
                        expected.Add(button == TitleBarButtonType.Restore ? TitleBarButtonType.Maximize : button);
                    }
                }

                return raised.ToArray().AsSpan().SequenceEqual(expected.ToArray());
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeBar : TitleBar
    {
        /// <summary>Reports a theme change.</summary>
        /// <param name="args">The new theme.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Change(ThemeChangedEventArgs args) => OnThemeChanged(this, args);

        /// <summary>Reports that the bar was loaded.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Load() => OnLoaded(new());
    }
}
