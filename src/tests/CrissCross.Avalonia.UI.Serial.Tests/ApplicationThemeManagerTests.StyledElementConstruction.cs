// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCrossExpander = CrissCross.Reactive.Avalonia.UI.Controls.Expander;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCrossExpander = CrissCross.Avalonia.UI.Controls.Expander;
#endif
using static CrissCross.Avalonia.UI.Tests.StyledElementConstructionFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>Verifies lightweight controls can be constructed without a visual host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ConstructibleControls_WhenCreated_ExposeNativeAvaloniaControlBase()
    {
        Control[] controls =
        [
            new AppBar(),
            new Arc(),
            new Badge(),
            new BezelButton(),
            new Card(),
            new CardAction(),
            new CardColor(),
            new CardControl(),
            new CardExpander(),
            new Chip(),
            new ChipGroup(),
            new EmptyState(),
            new CrissCrossExpander(),
            new FilterBar(),
        ];

        await Assert.That(controls.Length).IsEqualTo(ControlCount);
        foreach (var control in controls)
        {
            await Assert.That(control).IsNotNull();
        }
    }

    /// <summary>Verifies every public control and window can be constructed without a visual host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Cultures]
    public async Task PublicParameterlessStyledElements_WhenConstructed_ProduceStyledElements()
    {
        var constructed = 0;
        ControlFactory[] factories = [.. AvaloniaControlFactories.All(), .. AvaloniaControlFactories.Windows()];
        foreach (var factory in factories)
        {
            await Assert.That(factory.Create().GetType().Name).IsEqualTo(factory.Name);
            constructed++;
        }

        await Assert.That(constructed).IsGreaterThan(ControlCount);
    }
}
