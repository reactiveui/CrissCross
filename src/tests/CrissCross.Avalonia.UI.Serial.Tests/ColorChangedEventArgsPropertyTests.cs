// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="ColorChangedEventArgs"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorChangedEventArgsPropertyTests
{
    /// <summary>Checks the data holds both colors and its source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_AreKept()
    {
        var source = new object();
        Gen.Select(Gen.UInt, Gen.UInt, Drawn.Of).Sample(
            (before, after) =>
            {
                var routed = global::Avalonia.Controls.Button.ClickEvent;
                var changed = new ColorChangedEventArgs(routed, source, Color.FromUInt32(before), Color.FromUInt32(after));
                return changed.OldColor.ToUInt32() == before && changed.NewColor.ToUInt32() == after
                    && ReferenceEquals(changed.Source, source) && changed.RoutedEvent == routed;
            },
            threads: 1);

        await Assert.That(source).IsNotNull();
    }
}
