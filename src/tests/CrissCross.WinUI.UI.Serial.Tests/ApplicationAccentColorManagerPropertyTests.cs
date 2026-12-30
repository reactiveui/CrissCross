// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using ApplicationAccentColorManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationAccentColorManager;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationAccentColorManager = CrissCross.WinUI.UI.Appearance.ApplicationAccentColorManager;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationAccentColorManager</c>.</summary>
public sealed class ApplicationAccentColorManagerPropertyTests
{
    /// <summary>The accents that were applied are the accents that are read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_KeepsTheAccentsItIsGiven() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(UiValues.AnyColor, UiValues.AnyColor, UiValues.AnyColor, UiValues.AnyColor, Drawn.Of),
            static (_, input) =>
            {
                var (system, primary, secondary, tertiary) = input;
                ApplicationAccentColorManager.Apply(system, primary, secondary, tertiary);
                var kept = ApplicationAccentColorManager.SystemAccent == system
                    && ApplicationAccentColorManager.PrimaryAccent == primary
                    && ApplicationAccentColorManager.SecondaryAccent == secondary
                    && ApplicationAccentColorManager.TertiaryAccent == tertiary;
                ApplicationAccentColorManager.ApplySystemAccent();
                return kept;
            })).IsTrue();
}
