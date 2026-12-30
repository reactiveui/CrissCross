// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.FluentNavigationWindow;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.FluentNavigationWindow;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the reports of changed window settings of <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>Each new value of a window setting is reported once, with the value before it, and the same value is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowCornerPreferenceAndWindowBackdropTypeAndOnCornerPreferenceChangedAndOnBackdropTypeChangedAndOnExtendsContentIntoTitleBarChanged_ReportEachChange() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ChangeProbe(),
            Gen.Select(
                Gen.Enum<WindowCornerPreference>(),
                Gen.Enum<WindowBackdropType>(),
                Gen.Bool,
                static (corners, backdrop, extends) => new WindowChoice(corners, backdrop, extends)).Array[1, 8],
            static (window, choices) =>
            {
                foreach (var choice in choices)
                {
                    window.Reports.Clear();
                    List<string> expected = [];
                    if (window.WindowCornerPreference != choice.Corners)
                    {
                        expected.Add($"corners {window.WindowCornerPreference} {choice.Corners}");
                    }

                    window.WindowCornerPreference = choice.Corners;
                    if (window.WindowBackdropType != choice.Backdrop)
                    {
                        expected.Add($"backdrop {window.WindowBackdropType} {choice.Backdrop}");
                    }

                    window.WindowBackdropType = choice.Backdrop;
                    if (window.ExtendsContentIntoTitleBar != choice.Extends)
                    {
                        expected.Add($"extends {window.ExtendsContentIntoTitleBar} {choice.Extends}");
                    }

                    window.ExtendsContentIntoTitleBar = choice.Extends;
                    if (!window.Reports.SequenceEqual(expected)
                        || window.WindowCornerPreference != choice.Corners
                        || window.WindowBackdropType != choice.Backdrop
                        || window.ExtendsContentIntoTitleBar != choice.Extends)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>The window settings of one step.</summary>
    /// <param name="Corners">The corners.</param>
    /// <param name="Backdrop">The backdrop.</param>
    /// <param name="Extends">Whether the content extends into the title bar.</param>
    private readonly record struct WindowChoice(WindowCornerPreference Corners, WindowBackdropType Backdrop, bool Extends);

    /// <summary>Records the reports.</summary>
    private sealed class ChangeProbe : Subject
    {
        /// <summary>Gets the reports.</summary>
        internal List<string> Reports { get; } = [];

        /// <inheritdoc/>
        protected override void OnCornerPreferenceChanged(WindowCornerPreference oldValue, WindowCornerPreference newValue)
        {
            Reports.Add($"corners {oldValue} {newValue}");
            base.OnCornerPreferenceChanged(oldValue, newValue);
        }

        /// <inheritdoc/>
        protected override void OnBackdropTypeChanged(WindowBackdropType oldValue, WindowBackdropType newValue)
        {
            Reports.Add($"backdrop {oldValue} {newValue}");
            base.OnBackdropTypeChanged(oldValue, newValue);
        }

        /// <inheritdoc/>
        protected override void OnExtendsContentIntoTitleBarChanged(bool oldValue, bool newValue)
        {
            Reports.Add($"extends {oldValue} {newValue}");
            base.OnExtendsContentIntoTitleBarChanged(oldValue, newValue);
        }
    }
}
