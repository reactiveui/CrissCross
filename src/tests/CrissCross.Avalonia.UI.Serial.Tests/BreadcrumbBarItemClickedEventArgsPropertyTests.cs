// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.ValueTypesPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BreadcrumbBarItemClickedEventArgs</c>.</summary>
public sealed class BreadcrumbBarItemClickedEventArgsPropertyTests
{
    /// <summary>Checks each event's data holds what it was made with.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EventData_HoldsWhatItWasMadeWith()
    {
        Gen.Select(Gen.String, Gen.Int, Gen.Bool, Drawn.Of).Sample(
            static (item, number, flag) =>
            {
                var source = new Border();
                var clicked = new BreadcrumbBarItemClickedEventArgs(Button.ClickEvent, source, item, number);
                return ReferenceEquals(clicked.Item, item)
                    && clicked.Index == number
                    && clicked.Source == source
                    && HoldsTheme(number, flag);
            },
            threads: 1);

        await Task.CompletedTask;
    }
}
