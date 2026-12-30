// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using ContextMenu = CrissCross.Reactive.Avalonia.UI.Controls.ContextMenu;
using Flyout = CrissCross.Reactive.Avalonia.UI.Controls.Flyout;
using MenuItem = CrissCross.Reactive.Avalonia.UI.Controls.MenuItem;
using ToolTip = CrissCross.Reactive.Avalonia.UI.Controls.ToolTip;
using Window = CrissCross.Reactive.Avalonia.UI.Controls.Window;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using ContextMenu = CrissCross.Avalonia.UI.Controls.ContextMenu;
using Flyout = CrissCross.Avalonia.UI.Controls.Flyout;
using MenuItem = CrissCross.Avalonia.UI.Controls.MenuItem;
using ToolTip = CrissCross.Avalonia.UI.Controls.ToolTip;
using Window = CrissCross.Avalonia.UI.Controls.Window;
#endif
using static CrissCross.Avalonia.UI.Tests.SmallSurfacePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>AutoSuggestBoxTextChangedEventArgs</c>.</summary>
public sealed partial class AutoSuggestBoxTextChangedEventArgsPropertyTests
{
    /// <summary>Checks the enums carried by events and settings hold each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EventAndPickerValues_AreKept()
    {
        Gen.Select(Gen.Enum<AutoSuggestionBoxTextChangeReason>(), Gen.Enum<PickerType>(), Drawn.Of).Sample(
            static (reason, picker) =>
            {
                var changed = RoutedEvent.Register<global::Avalonia.Controls.Control, AutoSuggestBoxTextChangedEventArgs>($"Changed{reason}{picker}", RoutingStrategies.Bubble);
                var args = new AutoSuggestBoxTextChangedEventArgs(changed, new()) { Reason = reason };
                return args.Reason == reason && Enum.IsDefined(picker);
            },
            threads: 1);

        await Assert.That(Enum.GetValues<PickerType>()).Count().IsEqualTo(new[] { PickerType.HSV, PickerType.HSL }.Length);
    }
}
